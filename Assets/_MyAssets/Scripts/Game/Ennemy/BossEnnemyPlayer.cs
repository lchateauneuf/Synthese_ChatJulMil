using System;
using UnityEngine;
using System.Collections;

public class BossEnnemyPlayer : MonoBehaviour
{
    private const string MovingWest = "MovingWest";
    private const string MovingEast = "MovingEast";
    private const string MovingSouth = "MovingSouth";
    private const string MovingNorth = "MovingNorth";

    private const string AttackingWest = "AttackWest";
    private const string AttackingEast = "AttackEast";
    private const string AttackingSouth = "AttackSouth";
    private const string AttackingNorth = "AttackNorth";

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

    [Header("Statistiques")]
    [Tooltip("Dégâts infligés par l'attaque normale")]
    [SerializeField] private int _damage = 5;
    [Tooltip("Délai minimum entre deux attaques normales, en secondes")]
    [SerializeField] private float _attackCooldown = 0.8f;
    [Tooltip("Distance maximale pour déclencher l'attaque normale")]
    [SerializeField] private float _attackRange = 1.5f;
    [Tooltip("Points de vie initiaux du boss")]
    [SerializeField] private int _life = 10;
    [Tooltip("Points accordés à la mort du boss")]
    [SerializeField] private int _points = 250;
    [Tooltip("Données de configuration de l'ennemi")]
    [SerializeField] private EnemyData _enemyData;

    [Header("Attaque spéciale")]
    [Tooltip("Dégâts infligés par le projectile de l'attaque spéciale")]
    [SerializeField] private float _specialAttackDamage = 10f;
    [Tooltip("Distance maximale pour déclencher l'attaque spéciale")]
    [SerializeField] private float _specialAttackRange = 6f;
    [Tooltip("Délai minimum entre deux attaques spéciales, en secondes")]
    [SerializeField] private float _specialAttackCooldown = 5f;
    [Tooltip("Durée de l'attaque spéciale, en secondes")]
    [SerializeField] private float _specialAttackDuration = 2f;
    [Tooltip("Vitesse ajoutée au projectile de l'attaque spéciale")]
    [SerializeField] private float _currentSpeed = 1f;
    [Tooltip("Prefab associé à l'attaque spéciale")]
    [SerializeField] GameObject _specialAttackPrefab;
    [Tooltip("Point d'apparition du projectile")]
    [SerializeField] private Transform _firePoint;

    [Header("Data")]
    [Tooltip("Données du projectile tiré lors de l'attaque spéciale")]
    [SerializeField] private ProjectileData _projectilData;

    [Header("Son")]
    [Tooltip("Son joué lors de la mort du boss")]
    [SerializeField] private AudioClip _deathSound;

    [Header("Effets visuels")]
    [Tooltip("Particules jouées pendant le déplacement")]
    [SerializeField] private ParticleSystem _walkingParticle;
    [Tooltip("Effet de particules déclenché à la mort du boss")]
    [SerializeField] private GameObject _enemyDeathParticle;
    [Tooltip("Variations d'éclaboussures générées au sol à la mort")]
    [SerializeField] private GameObject[] _bloodSplash;
    [Tooltip("Conteneur parent pour les effets au sol")]
    [SerializeField] private Transform _bloodContainer;
    [Tooltip("Animation de mort instanciée à la destruction")]
    [SerializeField] private GameObject _enemyDeathAnim;
    [Tooltip("Couleur appliquée brièvement lorsque l'ennemi subit des dégâts")]
    [SerializeField] private Color _damageColor = Color.red;
    [Tooltip("Durée du clignotement de dégâts, en secondes")]
    [SerializeField] private float _damageTime = 0.1f;


    [Header("Évitement d'obstacles")]
    [Tooltip("Distance de détection des obstacles devant le boss")]
    [SerializeField] private float _obstacleCheckDistance = 1.1f;
    [Tooltip("Rayon utilisé pour tester la présence d'un obstacle")]
    [SerializeField] private float _obstacleRadius = 0.35f;
    [Tooltip("Couches physiques considérées comme des obstacles")]
    [SerializeField] private LayerMask _obstacleMask;

    private GameObject _targetPlayer;
    private Ennemy _ennemy;
    private Rigidbody2D _rb;
    private Animator _animator;
    private Collider2D _collider;
    private AudioSource _audioSource;
    private Vector2 _moveDir;
    private Color _baseColor;
    private SpriteRenderer _spriteRenderer;

    private string _lastDirection = "MovingSouth";

    private bool _isAttacking = false;
    private bool _isDead = false;
    private bool _isNearPlayer = false;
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
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        // Récupère automatiquement le joueur dans la scène s'il est présent
        Player player = FindAnyObjectByType<Player>();
        if (player != null)
        {
            _targetPlayer = player.gameObject;
        }

        _baseColor = _spriteRenderer.color;
    }

    private void Update()
    {
        if (_isDead) return;

        // Met à jour la direction cardinale mémorisée selon le vecteur de déplacement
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
            return;
        }

        if (_isAttacking)
        {
            _rb.linearVelocity = Vector2.zero;
            UpdateAnimator(Vector2.zero, isMoving: false);
            return;
        }

        float distanceToTarget = Vector2.Distance(_rb.position, currentTarget.transform.position);

        // Privilégie l'attaque spéciale à moyenne distance lorsque le cooldown est prêt
        if (distanceToTarget <= _specialAttackRange && distanceToTarget > _attackRange && Time.time >= _nextSpecialAttackTime)
        {
            if (_currentAttackCoroutine == null)
            {
                _isNearPlayer = true;
                if (!_isNearPlayer)
                {
                    _rb.linearVelocity = Vector2.zero;
                    _ennemy.UpdateMovementAnimator(Vector2.zero, isMoving: false, _animator, _walkingParticle, _lastDirection, MovingWest, MovingEast, MovingSouth, MovingNorth, _isMoving);
                }
                _currentAttackCoroutine = StartCoroutine(PerformSpecialAttack(currentTarget.transform));
            }
            _isNearPlayer = false;
            return;
        }

        if (distanceToTarget <= _attackRange && Time.time >= _nextAttackTime)
        {
            if (_currentAttackCoroutine == null)
            {
                _currentAttackCoroutine = StartCoroutine(PerformAttack());
            }
            return;
        }
        Vector2 DesiredDir = ((Vector2)currentTarget.transform.position - _rb.position).normalized;
        _moveDir = _ennemy.GetAvoidanceDirection(DesiredDir, _rb, _obstacleRadius, _obstacleCheckDistance, _obstacleMask);
        _rb.linearVelocity = _moveDir * _speed;
        UpdateAnimator(_moveDir, isMoving: _rb.linearVelocity.sqrMagnitude > 0.001f);
    }

    private GameObject GetCurrentTarget()
    {
        // Priorise le joueur actif avant de se rabattre sur la tour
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

        Quaternion spikeRotation = Quaternion.identity;

        if (targetTransform != null)
        {
            Vector2 direction = (targetTransform.position - _firePoint.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg; // Calculer l'angle en degrés
            spikeRotation = Quaternion.Euler(0f, 0f, angle);
        }

        ThrownObject thrownObject = Instantiate(_projectilData.Projectile, _firePoint.position, Quaternion.identity);
        thrownObject.SetReacheObject(_targetPlayer.transform);
        thrownObject.SetDamage(_specialAttackDamage);
        thrownObject.AddSpeed(_currentSpeed);
        StartCoroutine(LifetimeProjectile(thrownObject));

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

    /// <summary>
    /// Réduit les points de vie du boss et déclenche sa séquence de mort si sa vie tombe à zéro.
    /// </summary>
    /// <param name="damage">Quantité de dégâts reçus.</param>
    public void TakeDamage(int damage)
    {
        if (_isDead) return;

        _life -= damage;
        StartCoroutine(DamageEffect());

        if (_life <= 0)
        {
            _isDead = true;
            StartCoroutine(HandleDeath());
        }
    }

    /// <summary>
    /// Définit manuellement le transform de la cible joueur à suivre.
    /// </summary>
    /// <param name="target">Transform de la cible à assigner.</param>
    public void SetTarget(Transform target)
    {
        _targetPlayer = target.gameObject;
    }


    private IEnumerator HandleDeath()
    {
        // Fige le Rigidbody immédiatement pour éviter toute dérive physique pendant la mort
        if (_rb != null)
        {
            _rb.constraints = RigidbodyConstraints2D.FreezeAll;
            _rb.linearVelocity = Vector2.zero;
        }

        if (_currentAttackCoroutine != null)
        {
            StopCoroutine(_currentAttackCoroutine);
            _currentAttackCoroutine = null;
        }

        yield return new WaitForSeconds(0.4f);

        int number = UnityEngine.Random.Range(0, _bloodSplash.Length);
        float randomRotation = UnityEngine.Random.Range(0f, 360f);
        Quaternion rotation = Quaternion.Euler(0f, 0f, randomRotation);
        Instantiate(_enemyDeathParticle, transform.position, Quaternion.identity);
        Instantiate(_bloodSplash[number], transform.position, rotation, _bloodContainer);
        Instantiate(_enemyDeathAnim, transform.position, Quaternion.identity, _bloodContainer);

        // Animation et son de mort
        _animator.SetBool(IsDead, true);
        //_audioSource.PlayOneShot(_deathSound);

        _rb.constraints = RigidbodyConstraints2D.FreezeAll;
        _collider.enabled = false;
        yield return new WaitForSeconds(1.2f);
        Debug.Log("L'objet est détruit");
        Destroy(gameObject);
        Killed?.Invoke(_points);
    }

    private IEnumerator LifetimeProjectile(ThrownObject thrownObject)
    {
        yield return new WaitForSeconds(3.5f);
        if (thrownObject != null)
        {
            thrownObject.DestroyObject();
        }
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

    private IEnumerator DamageEffect()
    {
        yield return new WaitForSeconds(0.2f);

        _spriteRenderer.color = _damageColor;

        yield return new WaitForSeconds(_damageTime);

        _spriteRenderer.color = _baseColor;
    }
}