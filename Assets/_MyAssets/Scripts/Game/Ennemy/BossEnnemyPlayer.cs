using System;
using UnityEngine;
using System.Collections;

public class BossEnnemyPlayer : MonoBehaviour
{
    private const string MovingWest = "MovingWest";
    private const string MovingEast = "MovingEast";
    private const string MovingSouth = "MovingSouth";
    private const string MovingNorth = "MovingNorth";

    private const string AttackingWest = "AttackingWest";
    private const string AttackingEast = "AttackingEast";
    private const string AttackingSouth = "AttackingSouth";
    private const string AttackingNorth = "AttackingNorth";

    private const string IsDead = "IsDead";




    /// <summary>
    /// Déclenché quand un laser du joueur détruit un ennemi, avec ses points.
    /// </summary>
    public static event Action<int> Killed;

    /// <summary>
    /// Événement déclenché lorsque l'ennemi attaque le joueur. Le paramètre float représente les dégâts infligés par l'ennemi.
    /// </summary>
    public static event System.Action<float> EnnemyIsAttacking;





    [Header("Déplacement")]
    [Tooltip("Vitesse de descente, en unités par seconde")]
    [SerializeField] private float _speed = 3f;

    [Header("Cibles")]
    [SerializeField] private GameObject _targetTower;

    [Header("Statisiques")]
    [SerializeField] private int _damage = 5;
    [SerializeField] private float _attackTime = 0.5f;
    [SerializeField] private int _life = 10;
    [SerializeField] private int _points = 250;
    [SerializeField] private EnemyData _enemyData;

    [Header("Attaque spéciale")]
    [SerializeField] private float _specialAttackDamage = 10f;
    [SerializeField] private float _specialAttackRange = 6f;
    [SerializeField] private float _specialAttackCooldown = 5f;
    [SerializeField] private float _nextSpecialAttackTime = 0f;

    [SerializeField] private ParticleSystem _walkingParticle;
    [SerializeField] private GameObject _enemyDeathParticle;
    [SerializeField] private GameObject[] _bloodSplash;
    [SerializeField] private UnityEngine.Transform _bloodContainer;
    [SerializeField] private GameObject _enemyDeathAnim;



    [SerializeField] private float _obstacleCheckDistance = 1.1f;
    [SerializeField] private float _obstacleRadius = 0.35f;
    [SerializeField] private LayerMask _obstacleMask;

    private GameObject _targetPlayer;
    private Ennemy _ennemy;
    private Rigidbody2D _rb;
    private Animator _animator;
    private Collider2D _collider;
    private string _lastDirection = "MovingSouth";

    private bool _isNearPlayer = false;
    private bool _isAttacking = false;
    private bool _isTouchingPlayer = false;
    private bool _isMoving;

    private Coroutine _attackCoroutine;

    private void Awake()
    {
        _rb = GetComponentInChildren<Rigidbody2D>();
        _animator = GetComponentInChildren<Animator>();
        _collider = GetComponentInChildren<Collider2D>();
        _ennemy = GetComponentInChildren<Ennemy>();

        _targetPlayer = FindAnyObjectByType<Player>().gameObject;
    }

    private void FixedUpdate()
    {
        Vector2 toPlayer = (_targetPlayer.transform.position - transform.position).normalized;
        Vector2 moveDir = _ennemy.GetAvoidanceDirection(toPlayer, _rb, _obstacleRadius, _obstacleCheckDistance, _obstacleMask);

        if (_targetPlayer == null)
        {
            Vector2 toTower = (_targetTower.transform.position - transform.position).normalized;
            moveDir = _ennemy.GetAvoidanceDirection(toTower, _rb, _obstacleRadius, _obstacleCheckDistance, _obstacleMask);
        }

        _rb.linearVelocity = moveDir * _speed;
        _ennemy.UpdateMovementAnimator(moveDir, isMoving: _rb.linearVelocity.sqrMagnitude > 0.001f, _animator, _walkingParticle, _lastDirection, MovingWest, MovingEast, MovingSouth, MovingNorth, _isMoving);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        

    }

    private void SpecialAttack()
    {

        float distanceToPlayer = Vector2.Distance(transform.position, _targetPlayer.transform.position);

        if (_specialAttackRange <= distanceToPlayer)
        {
            _rb.linearVelocity = Vector2.zero;
            _ennemy.UpdateMovementAnimator(Vector2.zero, isMoving: false, _animator, _walkingParticle, _lastDirection, MovingWest,
                MovingEast, MovingSouth, MovingNorth, _isMoving);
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
                    _attackCoroutine = StartCoroutine(AttackPlayer());
                }

            }

        }


    }

    private IEnumerator AttackPlayer()
    {
        while (_isNearPlayer == true)
        {
            float remainingCooldown = Time.deltaTime;
            if (remainingCooldown > 0f) 
            { 
                yield return new WaitForSeconds(_specialAttackCooldown);
                if (!_isNearPlayer || _targetPlayer == null) break;
            }

            //Animation
            //Attaque speciale
            _nextSpecialAttackTime = Time.time + _specialAttackCooldown;
            EnnemyIsAttacking?.Invoke(_specialAttackDamage);


        }
        yield return new WaitForSeconds(_specialAttackCooldown);
    }
}