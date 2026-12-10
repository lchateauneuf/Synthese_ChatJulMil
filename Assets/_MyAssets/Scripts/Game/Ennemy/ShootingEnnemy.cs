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

    private Transform _player;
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

    private void Start()
    {
        Player playerComp = FindAnyObjectByType<Player>();
        if (playerComp != null)
        {
            _player = playerComp.transform;
        }
    }

    private void FixedUpdate()
    {

        if (_player == null)
        {
            _rb.linearVelocity = Vector2.zero;
            UpdateMovementAnimator(Vector2.zero, isMoving: false);
            return;
        }

        Vector2 toPlayer = ((Vector2)_player.position - _rb.position).normalized;
        Vector2 moveDir = GetAvoidanceDirection(toPlayer);
        _rb.linearVelocity = moveDir * _speed;

        UpdateMovementAnimator(moveDir, isMoving: _rb.linearVelocity.sqrMagnitude > 0.001f);

        //Attaque de l'ennemi si le joueur est à proximité
        float distanceToPlayer = Vector2.Distance(_rb.position, _player.position);

        if (distanceToPlayer <= _attackRange)
        {
            _rb.linearVelocity = Vector2.zero;
            UpdateMovementAnimator(Vector2.zero, isMoving: false);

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
                UpdateMovementAnimator(Vector2.zero, isMoving: false);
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


    private Vector2 GetAvoidanceDirection(Vector2 p_desiredDir)
    {
        RaycastHit2D hit = Physics2D.CircleCast(_rb.position, _obstacleRadius, p_desiredDir, _obstacleCheckDistance, _obstacleMask);
        if (hit.collider == null)
        {
            return p_desiredDir;
        }

        float[] angles = { 35f, -35f, 70f, -70f, 105f, -105f };
        foreach (float angle in angles)
        {
            Vector2 candidate = Quaternion.Euler(0, 0, angle) * p_desiredDir;
            RaycastHit2D check = Physics2D.CircleCast(_rb.position, _obstacleRadius, candidate, _obstacleCheckDistance, _obstacleMask);
            if (check.collider == null)
            {
                return candidate.normalized;
            }
        }

        return p_desiredDir;
    }

    private void UpdateMovementAnimator(Vector2 moveDir, bool isMoving)
    {
        if (_animator == null) return;

        bool west = false;
        bool east = false;
        bool south = false;
        bool north = false;

        if (isMoving)
        {
            if (moveDir.x < -0.1f)
            {
                west = true;
                _lastDirection = MovingWest;
            }
            else if (moveDir.x > 0.1f)
            {
                east = true;
                _lastDirection = MovingEast;
            }
            else if (moveDir.y < -0.1f)
            {
                south = true;
                _lastDirection = MovingSouth;
            }
            else if (moveDir.y > 0.1f)
            {
                north = true;
                _lastDirection = MovingNorth;
            }
        }

        _isMoving = moveDir.x != 0 || moveDir.y != 0;

        if (_walkingParticle != null)
        {
            if (_isMoving && !_walkingParticle.isPlaying)
            {
                _walkingParticle.Play();
            }
            else if (!_isMoving && _walkingParticle.isPlaying)
            {
                _walkingParticle.Stop();
            }
        }

        _animator.SetBool(MovingWest, west);
        _animator.SetBool(MovingEast, east);
        _animator.SetBool(MovingSouth, south);
        _animator.SetBool(MovingNorth, north);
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
            thrownObject.SetReacheObject(_player);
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