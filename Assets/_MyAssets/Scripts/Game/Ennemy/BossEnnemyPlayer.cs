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

    private const string SpecialAttackNorth = "SpecialAttackNorth";
    private const string SpecialAttackSouth = "SpecialAttackSouth";
    private const string SpecialAttackEast = "SpecialAttackEast";
    private const string SpecialAttackWest = "SpecialAttackWest";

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
    [SerializeField] private float _attackCooldown = 0.8f;
    [SerializeField] private float _attackRange = 1.5f;
    [SerializeField] private int _life = 10;
    [SerializeField] private int _points = 250;
    [SerializeField] private EnemyData _enemyData;

    [Header("Attaque spéciale")]
    [SerializeField] private float _specialAttackDamage = 10f;
    [SerializeField] private float _specialAttackRange = 6f;
    [SerializeField] private float _specialAttackCooldown = 5f;
    [SerializeField] private float _specialAttackDuration = 2f;
    [SerializeField] GameObject _specialAttackPrefab;
    [SerializeField] private Transform _firePoint;

    [Header("Son")]
    [SerializeField] private AudioClip _deathSound;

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
    private AudioSource _audioSource;
    private Vector2 _moveDir;
    private string _lastDirection = "MovingSouth";

    private bool _isAttacking = false;
    private bool _isDead = false;
    private bool _isMoving;

    private float _nextSpecialAttackTime;
    private float _nextAttackTime;

    private Coroutine _currentAttackCoroutine;

    private void Awake()
    {
        _rb = GetComponentInChildren<Rigidbody2D>();
        _animator = GetComponentInChildren<Animator>();
        _collider = GetComponentInChildren<Collider2D>();
        _ennemy = GetComponentInChildren<Ennemy>();
        _audioSource = GetComponentInChildren<AudioSource>();

        Player player = FindAnyObjectByType<Player>();
        if (player != null)
        {
            _targetPlayer = player.gameObject;
        }
    }

    private void Update()
    {
        if (_isDead) return;

        if (_moveDir.x < -0.1f)
            
        {
            _lastDirection = MovingWest;
        }
        else if (_moveDir.x > 0.1f)
        {
            _lastDirection = MovingEast;
        }
        else if (_moveDir.y < -0.1f)
        {
            _lastDirection = MovingSouth;
        }
        else if (_moveDir.y > 0.1f)
        {
            _lastDirection = MovingNorth;
        }
    }

    private void FixedUpdate()
    {
        if (_isDead || _rb == null) return;

        GameObject currentTarget = GetCurrentTarget();

        if (currentTarget == null)
        {
            _moveDir = Vector2.zero;
            _rb.linearVelocity = Vector2.zero;
            UpdateAnimator(Vector2.zero, isMoving: false);
            Debug.LogError("Aucune cible n'été trouver : GetCurrentTarget()");
            return;
        }

        if (_isAttacking)
        {
            _rb.linearVelocity = Vector2.zero;
            UpdateAnimator(Vector2.zero, isMoving: false);
            return;
        }

        float distanceToTarget = Vector2.Distance(_rb.position, currentTarget.transform.position);
        Debug.Log("distanceToTarget: " + distanceToTarget + " | AttaqueRange : " + _attackRange +" | NextAttack : " + _nextAttackTime + " | Time : " + Time.time);


        if (distanceToTarget <= _specialAttackRange && distanceToTarget > _attackRange && Time.time >= _nextSpecialAttackTime)
        {
            _currentAttackCoroutine = StartCoroutine(PerformSpecialAttack(currentTarget.transform));
            return;
        }

        if (distanceToTarget <= _attackRange && Time.time >= _nextAttackTime)
        {
            _currentAttackCoroutine = StartCoroutine(PerformAttack());
            return;
        }
        Vector2 DesiredDir = ((Vector2)currentTarget.transform.position - _rb.position).normalized;
        _moveDir = _ennemy.GetAvoidanceDirection(DesiredDir, _rb, _obstacleRadius, _obstacleCheckDistance, _obstacleMask);
        _rb.linearVelocity = _moveDir * _speed;
        UpdateAnimator(_moveDir, isMoving: _rb.linearVelocity.sqrMagnitude > 0.001f);
    }

    private GameObject GetCurrentTarget()
    {
        if (_targetPlayer != null && _targetPlayer.activeInHierarchy)
        {
            return _targetPlayer;
        }
        else if (_targetTower != null && _targetTower.activeInHierarchy)
        {
            return _targetTower;
        }
        return null;
    }

    private IEnumerator PerformSpecialAttack(Transform targetTransform)
    {
        _isAttacking = true;
        _nextSpecialAttackTime = Time.time + _specialAttackCooldown;
        _rb.linearVelocity = Vector2.zero;
        UpdateAnimator(Vector2.zero, isMoving: false);

        SetSpecialAttackBools(true);

        if (_specialAttackPrefab != null)
        {
            float radius = 1.8f;

            
            Vector3[] offsets = new Vector3[4];
            offsets[0] = new Vector3(0f, radius, 0f);
            offsets[1] = new Vector3(0f, -radius, 0f);
            offsets[2] = new Vector3(radius, 0f, 0f);
            offsets[3] = new Vector3(-radius, 0f, 0f);

           
            float[] anglesZ = new float[4];
            anglesZ[0] = 0f;
            anglesZ[1] = 180f;
            anglesZ[2] = -90f;
            anglesZ[3] = 90f;

            int i = 0;
            while (i < offsets.Length)
            {
                Vector3 spawnPos = transform.position + offsets[i];
                Quaternion spikeRotation = Quaternion.Euler(0f, 0f, anglesZ[i]);

                GameObject spike = Instantiate(_specialAttackPrefab, spawnPos, spikeRotation);

                SpecialAttackHitbox hitbox = spike.GetComponentInChildren<SpecialAttackHitbox>();
                if (hitbox != null)
                {
                    hitbox.SetDamage(_specialAttackDamage);
                }

                Destroy(spike, _specialAttackDuration);
                i++;
            }
        }

        yield return new WaitForSeconds(0.5f);
        SetSpecialAttackBools(false);
        _isAttacking = false;
        _currentAttackCoroutine = null;
    }

    private IEnumerator PerformAttack()
    {
        _isAttacking = true;
        _nextAttackTime = Time.time + _attackCooldown;
        _rb.linearVelocity = Vector2.zero;
        UpdateAnimator(Vector2.zero, isMoving: false);

        SetNormalAttackBools(true);
        EnnemyIsAttacking?.Invoke(_damage);
        yield return new WaitForSeconds(0.5f); // Attendre un court délai avant de permettre une nouvelle attaque
        SetNormalAttackBools(false);
        _isAttacking = false;
        _currentAttackCoroutine = null;
    }

    private void UpdateAnimator(Vector2 dir, bool isMoving)
    {
        if (_ennemy != null)
        {
            _ennemy.UpdateMovementAnimator(dir, isMoving, _animator, _walkingParticle, _lastDirection, MovingWest, MovingEast, MovingSouth, MovingNorth, _isMoving);
        }
    }


    public void TakeDamage(int damage)
    {
        if (_isDead) return;

        _life -= damage;

        if (_life <= 0)
        {
            _isDead = true;
            StartCoroutine(HandleDeath());
        }
    }

    public void SetTarget(Transform target)
    {
        _targetPlayer = target.gameObject;
    }

    private IEnumerator LifetimeProjectile(ThrownObject thrownObject)
    {
        yield return new WaitForSeconds(3.5f);
        if (thrownObject != null)
        {
            thrownObject.DestroyObject();
        }
    }

    private IEnumerator HandleDeath()
    {
        StopAllCoroutines();
        _isAttacking = false;

        yield return new WaitForSeconds(0.4f);

        int number = UnityEngine.Random.Range(0, _bloodSplash.Length);
        float randomRotation = UnityEngine.Random.Range(0f, 360f);
        Quaternion rotation = Quaternion.Euler(0f, 0f, randomRotation);
        Instantiate(_enemyDeathParticle, transform.position, Quaternion.identity);
        Instantiate(_bloodSplash[number], transform.position, rotation, _bloodContainer);
        Instantiate(_enemyDeathAnim, transform.position, Quaternion.identity, _bloodContainer);

        // Animation et son de mort
        _animator.SetBool(IsDead, true);
        _audioSource.PlayOneShot(_deathSound);

        _rb.constraints = RigidbodyConstraints2D.FreezeAll;
        _collider.enabled = false;
        yield return new WaitForSeconds(1.2f);
        Destroy(gameObject);
        Killed?.Invoke(_points);
    }

    private void SetNormalAttackBools(bool value)
    {
        if (_animator == null) return;
        _animator.SetBool(AttackingNorth, value && _lastDirection == MovingNorth);
        _animator.SetBool(AttackingSouth, value && _lastDirection == MovingSouth);
        _animator.SetBool(AttackingEast, value && _lastDirection == MovingEast);
        _animator.SetBool(AttackingWest, value && _lastDirection == MovingWest);
    }


    private void SetSpecialAttackBools(bool value)
    {
        if (_animator == null) return;
        _animator.SetBool(SpecialAttackNorth, value && _lastDirection == MovingNorth);
        _animator.SetBool(SpecialAttackSouth, value && _lastDirection == MovingSouth);
        _animator.SetBool(SpecialAttackEast, value && _lastDirection == MovingEast);
        _animator.SetBool(SpecialAttackWest, value && _lastDirection == MovingWest);
    }
}