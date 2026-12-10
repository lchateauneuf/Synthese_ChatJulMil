using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]

public class ShootingEnnemy : MonoBehaviour
{
    private const string MovingWest = "MovingWest";
    private const string MovingEast = "MovingEast";
    private const string MovingSouth = "MovingSouth";
    private const string MovingNorth = "MovingNorth";

    private const string AttackingWest = "AttackingWest";
    private const string AttackingEast = "AttackingEast";
    private const string AttackingSouth = "AttackingSouth";
    private const string AttackingNorth = "AttackingNorth";

    /// <summary>
    /// Événement déclenché lorsque l'ennemi attaque le joueur. Le paramètre float représente les dégâts infligés par l'ennemi.
    /// </summary>
    public static event Action<float> EnnemyIsAttacking;

    /// <summary>
    /// Déclenché quand un laser du joueur détruit un ennemi, avec ses points.
    /// </summary>
    public static event Action<int> Killed;


    [Header("Données")]
    [Tooltip("Caractéristiques de ce type d'ennemi")]
    [SerializeField] private ProjectileData _data;
    
    [Header("Déplacement")]
    [SerializeField] private float _speed = 3f;
    [SerializeField] private float _obstacleCheckDistance = 1.1f;
    [SerializeField] private float _obstacleRadius = 0.35f;
    [SerializeField] private LayerMask _obstacleMask;

    [Header("Dégats")]
    [SerializeField] private float _damage = 1f;
    [SerializeField] private float _attackTime = 2f;
    [SerializeField] private int _life = 2;
    [SerializeField] private int _points = 100;
    [SerializeField] private float _attackRange = 6f;

    [Header("Particules")]
    [SerializeField] private ParticleSystem _walkingParticle;
    [SerializeField] private GameObject _enemyDeathParticle;
    [SerializeField] private GameObject[] _bloodSplash;
    [SerializeField] private Transform _bloodContainer;

    [Header("Tir")]
    [Tooltip("Point de départ des lasers ennemis")]
    [SerializeField] private Transform _firePoint;

    [Header("Script de l'ennemi")]
    [SerializeField] private Ennemy _ennemy;

    [Header("Cible")]
    [SerializeField] private Transform _target;


    private Rigidbody2D _rb;
    private Animator _animator;
    private string _lastDirection = "MovingSouth";
    private bool _isNearPlayer = false;
    private bool _isMoving;
    private float _nextFireTime;
    private Coroutine _attackCoroutine;


    private void Awake()
    {
        _rb = GetComponentInChildren<Rigidbody2D>();
        if (_rb == null)
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        _animator = GetComponentInChildren<Animator>();

        GameObject bloodObj = GameObject.Find("BloodContainer");
        if (bloodObj != null)
        {
            _bloodContainer = bloodObj.transform;
        }
    }



    private void FixedUpdate()
    {

        if (_target == null)
        {
            _rb.linearVelocity = Vector2.zero;
            _ennemy.UpdateMovementAnimator(Vector2.zero, isMoving: false, _animator, _walkingParticle, _lastDirection, MovingWest, MovingEast, MovingSouth, MovingNorth, _isMoving);
            return;
        }

        Vector2 toPlayer = ((Vector2)_target.position - _rb.position).normalized;
        Vector2 moveDir = _ennemy.GetAvoidanceDirection(toPlayer, _rb, _obstacleRadius, _obstacleCheckDistance, _obstacleMask);
        _rb.linearVelocity = moveDir * _speed;

        _ennemy.UpdateMovementAnimator(moveDir, isMoving: _rb.linearVelocity.sqrMagnitude > 0.001f, _animator, _walkingParticle, _lastDirection, MovingWest, MovingEast, MovingSouth, MovingNorth, _isMoving);

        //Attaque de l'ennemi si le joueur est à proximité
        float distanceToPlayer = Vector2.Distance(_rb.position, _target.position);

        if (distanceToPlayer <= _attackRange)
        {
            _rb.linearVelocity = Vector2.zero;
            _ennemy.UpdateMovementAnimator(Vector2.zero, isMoving: false, _animator, _walkingParticle, _lastDirection, MovingWest, MovingEast, MovingSouth, MovingNorth, _isMoving);

            if (!_isNearPlayer)
            {
                // Animation
                if (_lastDirection == MovingWest) 
                    _animator.SetBool(AttackingWest, true);
                else if (_lastDirection == MovingEast) 
                    _animator.SetBool(AttackingEast, true);
                else if (_lastDirection == MovingSouth) 
                    _animator.SetBool(AttackingSouth, true);
                else if (_lastDirection == MovingNorth) 
                    _animator.SetBool(AttackingNorth, true);

                // L'ennemi est proche du joueur et commence à attaquer
                _isNearPlayer = true;
                _rb.linearVelocity = Vector2.zero;
                _ennemy.UpdateMovementAnimator(Vector2.zero, isMoving: false, _animator, _walkingParticle, _lastDirection, MovingWest, MovingEast, MovingSouth, MovingNorth, _isMoving);
                if (_attackCoroutine == null)
                {
                    _attackCoroutine = StartCoroutine(AttackPlayerSpeed());
                }


            }
            return;
        }

        if (_isNearPlayer)
        {
            _isNearPlayer = false;

            if (_attackCoroutine != null)
            {
                StopCoroutine(_attackCoroutine);
                _attackCoroutine = null;
            }

            _animator.SetBool(AttackingWest, false);
            _animator.SetBool(AttackingEast, false);
            _animator.SetBool(AttackingSouth, false);
            _animator.SetBool(AttackingNorth, false);
        }

    }





    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Player>(out _))
        {
            _isNearPlayer = false;
        }
    }

    private IEnumerator AttackPlayerSpeed()
    {
        while (_isNearPlayer == true)
        {
            // Attend le cooldown si on vient de re-rentrer trop tôt
            float remainingCooldown = _nextFireTime - Time.time;
            if (remainingCooldown > 0f)
            {
                yield return new WaitForSeconds(remainingCooldown);
            }

            if (!_isNearPlayer)
            {
                break;
            }

            _nextFireTime = Time.time + _attackTime;

            ThrownObject thrownObject = Instantiate(_data.Projectile, _firePoint.position, Quaternion.identity);
            thrownObject.SetReacheObject(_target);
            thrownObject.SetDamage(_damage);
            thrownObject.AddSpeed(_speed);

            yield return new WaitForSeconds(_attackTime);
        }

        _attackCoroutine = null;
    }



    public void TakeDamage(int damage)
    {
        _life -= damage;

        Debug.Log($"vous avez fait {damage} dégats");

        if (_life <= 0)
        {
            StartCoroutine(HandleDeath());
        }
    }

    private IEnumerator HandleDeath()
    {
        yield return new WaitForSeconds(0.4f);

        int number = UnityEngine.Random.Range(0, _bloodSplash.Length);
        float randomRotation = UnityEngine.Random.Range(0f, 360f);
        Quaternion rotation = Quaternion.Euler(0f, 0f, randomRotation);
        Instantiate(_enemyDeathParticle, transform.position, Quaternion.identity);
        Instantiate(_bloodSplash[number], transform.position, rotation, _bloodContainer);
        Killed?.Invoke(_points);
        Destroy(gameObject);
        
    }
}