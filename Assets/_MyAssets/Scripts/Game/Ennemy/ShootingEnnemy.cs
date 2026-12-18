using System;
using System.Collections;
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

    private const string IsDead = "IsDead";


   

    /// <summary>
    /// Déclenché quand un laser du joueur détruit un ennemi, avec ses points.
    /// </summary>
    public static event Action<int> Killed;


    [Header("Données")]
    [Tooltip("Caractéristiques de ce type d'ennemi")]
    [SerializeField] private ProjectileData _data;
    
    [Header("Déplacement")]
    [Tooltip("Vitesse de déplacement de base, en unités par seconde")]
    [SerializeField] private float _speed = 3f;
    [Tooltip("Distance de détection des obstacles devant l'ennemi")]
    [SerializeField] private float _obstacleCheckDistance = 1.1f;
    [Tooltip("Rayon utilisé pour tester la présence d'un obstacle")]
    [SerializeField] private float _obstacleRadius = 0.35f;
    [Tooltip("Couches physiques considérées comme des obstacles")]
    [SerializeField] private LayerMask _obstacleMask;

    [Header("Dégats")]
    [Tooltip("Dégâts infligés par chaque projectile tiré")]
    [SerializeField] private float _damage = 4f;
    [Tooltip("Délai de base entre deux attaques, en secondes")]
    [SerializeField] private float _attackTime = 2f;
    [Tooltip("Points de vie initiaux de l'ennemi")]
    [SerializeField] private int _life = 2;
    [Tooltip("Points accordés lorsque l'ennemi est éliminé")]
    [SerializeField] private int _points = 100;
    [Tooltip("Distance maximale à laquelle l'ennemi s'arrête pour tirer")]
    [SerializeField] private float _attackRange = 6f;

    [Header("Particules")]
    [Tooltip("Particules jouées pendant le déplacement")]
    [SerializeField] private ParticleSystem _walkingParticle;
    [Tooltip("Effet de particules déclenché à la mort de l'ennemi")]
    [SerializeField] private GameObject _enemyDeathParticle;
    [Tooltip("Variations d'éclaboussures générées au sol à la mort")]
    [SerializeField] private GameObject[] _bloodSplash;
    [Tooltip("Conteneur parent pour les effets au sol")]
    [SerializeField] private Transform _bloodContainer;

    [Header("Tir")]
    [Tooltip("Point de départ des lasers ennemis")]
    [SerializeField] private Transform _firePoint;



    [Header("Animation")]
    [Tooltip("Animator de l'ennemi pour les mouvements")]
    [SerializeField] private Animator _movementAnimator;
    [Tooltip("Animator de l'ennemi pour les attaques")]
    [SerializeField] private Animator _attackAnimator;
    [Tooltip("SpriteRenderer de l'ennemi")]
    [SerializeField] private SpriteRenderer _bowSpriteRenderer;
    [Tooltip("Animation de la mort de l'ennemi")]
    [SerializeField] private GameObject _enemyDeathAnim;

    [Header("Sons")]
    [Tooltip("Son joué lors de la mort de l'ennemi")]
    [SerializeField] private AudioClip _deathSound;



    private Transform _reacheTarget;
    private Ennemy _ennemy;
    private Rigidbody2D _rb;
    private string _lastDirection = "MovingSouth";
    private bool _isNearPlayer = false;
    private bool _isMoving;
    private bool _isDead;
    private float _nextFireTime;
    private Coroutine _attackCoroutine;
    private Vector2 _moveDir;
    private Collider2D _collider;
    private AudioSource _audioSource;
    private float _currentSpeed;
    private float _difficultyMultiplier;
    private float _abilityMultiplier;
    private float _attackMultiplier;
    private float _currentAttackTime;
    private EnemySpeedManager _enemySpeedManager;

    private void Awake()
    {
        _rb = GetComponentInChildren<Rigidbody2D>();
        _audioSource = GetComponent<AudioSource>();
        _collider = GetComponent<Collider2D>();
        _enemySpeedManager = FindAnyObjectByType<EnemySpeedManager>();


        GameObject bloodObj = GameObject.Find("BloodContainer");
        if (bloodObj != null)
        {
            _bloodContainer = bloodObj.transform;
        }

        _ennemy = GetComponentInChildren<Ennemy>();
        RecalculatedSpeed();
    }

    private void Start()
    {
        // Récupère la cible joueur via le GameManager si aucune cible n'a été assignée
        if (_reacheTarget == null)
        {
            GameManager gameManager = FindAnyObjectByType<GameManager>();
            if (gameManager != null && gameManager.PlayerTransform != null)
            {
                _reacheTarget = gameManager.PlayerTransform;
            }
        }
    }

    // gestion des dernière direction 
    private void Update()
    {
        // Priorité aux déplacements transversaux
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
        // Arrête de bouger s'il n'y a aucun target
        if (_reacheTarget == null)
        {
            _rb.linearVelocity = Vector2.zero;
            _ennemy.UpdateMovementAnimator(Vector2.zero, isMoving: false, _movementAnimator, _walkingParticle, _lastDirection, MovingWest, MovingEast, MovingSouth, MovingNorth, _isMoving);
            return;
        }

        // Avance vers la cible en évitant les obstacles jusqu'à entrer dans la portée de tir
        Vector2 toPlayer = ((Vector2)_reacheTarget.position - _rb.position).normalized;
        _moveDir = _ennemy.GetAvoidanceDirection(toPlayer, _rb, _obstacleRadius, _obstacleCheckDistance, _obstacleMask);
        _rb.linearVelocity = _moveDir * _currentSpeed;

        _ennemy.UpdateMovementAnimator(_moveDir, isMoving: _rb.linearVelocity.sqrMagnitude > 0.001f, _movementAnimator, _walkingParticle, _lastDirection, MovingWest, MovingEast, MovingSouth, MovingNorth, _isMoving);

        //Attaque de l'ennemi si le joueur est à proximité
        float distanceToPlayer = Vector2.Distance(_rb.position, _reacheTarget.position);

        if (distanceToPlayer <= _attackRange) // Le joueur est à proximité
        {
            _rb.linearVelocity = Vector2.zero;
            _ennemy.UpdateMovementAnimator(Vector2.zero, isMoving: false, _movementAnimator, _walkingParticle, _lastDirection, MovingWest, MovingEast, MovingSouth, MovingNorth, _isMoving);

            if (!_isNearPlayer)
            {
                // L'ennemi est proche du joueur et commence à attaquer
                _isNearPlayer = true;
                _rb.linearVelocity = Vector2.zero;
                _ennemy.UpdateMovementAnimator(Vector2.zero, isMoving: false, _movementAnimator, _walkingParticle, _lastDirection, MovingWest, MovingEast, MovingSouth, MovingNorth, _isMoving);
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
                StopCoroutine(_attackCoroutine); // On arrête la coroutine si l'ennemi est en dehors du rayon
                _attackCoroutine = null;
            }

        }

    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Player>(out _))
        {
            _isNearPlayer = false; // Si l'ennemi sort du collider on change la valeur du bool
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

            // Vérifie si le joueur est toujours à proximité avant d'attaquer
            if (!_isNearPlayer)
            {
                break;
            }

            _nextFireTime = Time.time + _attackTime;

            // Déclenche l'événement d'attaque avec les dégâts infligés
            AttackAnimation();

            yield return new WaitForSeconds(0.5f); // Attendre un court instant pour que l'animation se déclenche avant de tirer

            // Déclenche l'événement d'attaque avec les dégâts infligés
            ThrownObject thrownObject = Instantiate(_data.Projectile, _firePoint.position, Quaternion.identity);
            thrownObject.SetReacheObject(_reacheTarget);
            thrownObject.SetDamage(_damage);
            thrownObject.AddSpeed(_currentSpeed);
            StartCoroutine(LifetimeProjectile(thrownObject));

            yield return new WaitForSeconds(_currentAttackTime);
        }

        _attackCoroutine = null;
    }

    // Coroutine qui ajoute le délai de vie du projectile et qui le après 
    private IEnumerator LifetimeProjectile(ThrownObject thrownObject)
    {
        yield return new WaitForSeconds(3.5f);
        if (thrownObject != null)
        {
            thrownObject.DestroyObject();
        }
    }

    /// <summary>
    /// Méthode pour infliger des dégâts à l'ennemi. Si la vie de l'ennemi tombe à zéro ou en dessous, il déclenche la coroutine HandleDeath pour gérer la mort de l'ennemi.
    /// </summary>
    /// <param name="damage"></param>
    public void TakeDamage(int damage)
    {
        if (_isDead == true)
        {
            return;
        }

        _life -= damage;

        if (_life <= 0)
        {
            _isDead = true;
            StartCoroutine(HandleDeath());
        }
    }

    /// <summary>
    /// Méthode pour définir la cible de l'ennemi. Cette méthode est utilisée pour assigner le joueur ou un autre objet comme cible de l'ennemi.
    /// </summary>
    /// <param name="target">La cible à assigner à l'ennemi.</param>
    public void SetTarget(Transform target)
    {
        _reacheTarget = target;
    }

    // Mort de l'ennemi
    private IEnumerator HandleDeath()
    {
        if (_attackCoroutine != null)
        {
            StopCoroutine(_attackCoroutine);
            _attackCoroutine = null;
        }

        yield return new WaitForSeconds(0.4f);

        int number = UnityEngine.Random.Range(0, _bloodSplash.Length);
        float randomRotation = UnityEngine.Random.Range(0f, 360f);
        Quaternion rotation = Quaternion.Euler(0f, 0f, randomRotation);
        Instantiate(_enemyDeathParticle, transform.position, Quaternion.identity);
        Instantiate(_bloodSplash[number], transform.position, rotation, _bloodContainer);
        Instantiate(_enemyDeathAnim, transform.position, Quaternion.identity, _bloodContainer);

        // Animation et son de mort
        _movementAnimator.SetBool(IsDead, true);
        _audioSource.PlayOneShot(_deathSound);

        _rb.constraints = RigidbodyConstraints2D.FreezeAll;
        _collider.enabled = false;
        yield return new WaitForSeconds(1.2f);
        Destroy(gameObject);
        Killed?.Invoke(_points);
    }

    // Ajuste l'ordre d'affichage de l'arc selon l'orientation verticale
    private void AttackAnimation()
    {
        if (_attackAnimator == null) 
            return;

        // Dernière direction West = attacking West
        if (_lastDirection == MovingWest)
        {
            _attackAnimator.SetTrigger(AttackingWest);

            if (_bowSpriteRenderer != null) 
                _bowSpriteRenderer.sortingOrder = 5;
        }

        // Dernière direction West = attacking West
        else if (_lastDirection == MovingEast)
        {
            _attackAnimator.SetTrigger(AttackingEast);

            if (_bowSpriteRenderer != null)
                _bowSpriteRenderer.sortingOrder = 5;
        }

        // Dernière direction nord ou sud
        else if (_lastDirection == MovingSouth || _lastDirection == MovingNorth)
        {
            // Si c'est un squelette
            if (_bowSpriteRenderer != null) 
            { 
                if (_lastDirection == MovingNorth)
                    _bowSpriteRenderer.sortingOrder = 3; // S'il attaque vers le nord on baisse le sorting layer pour que l'arc soir en dessous du squelette
                if (_lastDirection == MovingSouth)
                    _bowSpriteRenderer.sortingOrder = 5;
 
                // Selon la dernière valeur de x on décide vers quelle direction l'animation de l'arc se fait
                if (_moveDir.x < 0)
                {
                    _attackAnimator.SetTrigger(AttackingEast);
                }
            
                else if (_moveDir.x > 0)
                {
                    _attackAnimator.SetTrigger(AttackingWest);
                }
            }

            // Tout autre ennmi qu'un squelette
            if (_lastDirection == MovingSouth)
            {
                _attackAnimator.SetTrigger(AttackingSouth);
            }
            else if (_lastDirection == MovingNorth)
            {
                _attackAnimator.SetTrigger(AttackingNorth);
            }
        }

    }

    // Calcul de la vitesse de l'ennemi
    private void RecalculatedSpeed()
    {
        _difficultyMultiplier = _enemySpeedManager.DifficultyMultiplier;
        _abilityMultiplier = _enemySpeedManager.AbilityMultiplier;
        _attackMultiplier = _enemySpeedManager.AttackMultiplier;

        // Recalculer le temps d'attaque actuel en fonction du temps d'attaque de base et du multiplicateur de difficulté
        _currentAttackTime = _attackTime * _attackMultiplier;

        // Recalculer la vitesse actuelle en fonction de la vitesse de base, du multiplicateur de difficulté et du multiplicateur d'aptitude
        _currentSpeed = _speed * _difficultyMultiplier * _abilityMultiplier;

    }
}