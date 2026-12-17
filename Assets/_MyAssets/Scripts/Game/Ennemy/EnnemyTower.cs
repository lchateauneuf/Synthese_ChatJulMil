using System;
using System.Collections;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class EnnemyTower : MonoBehaviour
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


    [Header("Déplacement")]
    [Tooltip("Vitesse de descente, en unités par seconde")]
    [SerializeField] private float _speed = 3f;



    [Header("Dégats")]
    [Tooltip("Dégâts infligés à la tour à chaque attaque")]
    [SerializeField] private int _damage = 1;
    [Tooltip("Délai de base entre deux attaques, en secondes")]
    [SerializeField] private float _attackTime = 2f;
    [Tooltip("Points de vie initiaux de l'ennemi")]
    [SerializeField] private int _life = 2;
    [Tooltip("Points accordés lorsque l'ennemi est éliminé")]
    [SerializeField] private int _points = 100;

    [Header("Effets visuels")]
    [Tooltip("Particules jouées pendant le déplacement")]
    [SerializeField] private ParticleSystem _walkingParticle;
    [Tooltip("Effet de particules déclenché à la mort de l'ennemi")]
    [SerializeField] private GameObject _enemyDeathParticle;
    [Tooltip("Variations d'éclaboussures générées au sol à la mort")]
    [SerializeField] private GameObject[] _bloodSplash;
    [Tooltip("Conteneur parent pour les effets au sol")]
    [SerializeField] private UnityEngine.Transform _bloodContainer;
    [Tooltip("Animation de mort instanciée à la destruction")]
    [SerializeField] private GameObject _enemyDeathAnim;

    [Header("Évitement d'obstacles")]
    [Tooltip("Distance de détection des obstacles devant l'ennemi")]
    [SerializeField] private float _obstacleCheckDistance = 1.1f;
    [Tooltip("Rayon utilisé pour tester la présence d'un obstacle")]
    [SerializeField] private float _obstacleRadius = 0.35f;
    [Tooltip("Couches physiques considérées comme des obstacles")]
    [SerializeField] private LayerMask _obstacleMask;


    [Header("Données")]
    [Tooltip("Données de configuration associées à l'ennemi")]
    [SerializeField] private EnemyData _enemyData;

    [Header("Cible")]
    [Tooltip("Objet de la tour ciblée par l'ennemi")]
    [SerializeField] private GameObject _target;

    [Header("Sons")]
    [Tooltip("Son joué lors de la mort de l'ennemi")]
    [SerializeField] private AudioClip _deathSound;

    

    private Ennemy _ennemy;
    private Rigidbody2D _rb;
    private Animator _animator;
    private Collider2D _collider;
    private string _lastDirection = "MovingSouth";
    private bool _asReachedTarget = false;
    private bool _isAttacking = false;
    private bool _isTouchingPlayer = false;
    private Vector2 _moveInput;
    private bool _isMoving;
    private AudioSource _audioSource;
    private float _currentSpeed;
    private float _difficultyMultiplier;
    private float _abilityMultiplier;
    private float _attackMultiplier;
    private float _currentAttackTime;
    private EnemySpeedManager _enemySpeedManager;
    private bool _isDead;


    /// <summary>
    /// Déclenché quand un laser du joueur détruit un ennemi, avec ses points.
    /// </summary>
    public static event Action<int> Killed;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponentInChildren<Animator>();
        _collider = GetComponent<Collider2D>();
        _audioSource = GetComponent<AudioSource>();

        _bloodContainer = GameObject.Find("BloodContainer").transform;
        _enemySpeedManager = FindAnyObjectByType<EnemySpeedManager>();


        _ennemy = GetComponentInChildren<Ennemy>();

        RecalculatedSpeed();

    }

    private void FixedUpdate()
    {
        if (_asReachedTarget == true)
        {
            _rb.linearVelocity = Vector2.zero;
            _ennemy.UpdateMovementAnimator(Vector2.zero, isMoving: _rb.linearVelocity.sqrMagnitude > 0.001f, _animator, _walkingParticle, _lastDirection, MovingWest, MovingEast, MovingSouth, MovingNorth, _isMoving);
            return;
        }

        if (_isTouchingPlayer == true)
        {
            _rb.linearVelocity = Vector2.zero;
            _ennemy.UpdateMovementAnimator(Vector2.zero, isMoving: _rb.linearVelocity.sqrMagnitude > 0.001f, _animator, _walkingParticle, _lastDirection, MovingWest, MovingEast, MovingSouth, MovingNorth, _isMoving);
            return;
        }

        if (_target == null)
        {
            _ennemy.UpdateMovementAnimator(Vector2.zero, isMoving: _rb.linearVelocity.sqrMagnitude > 0.001f, _animator, _walkingParticle, _lastDirection, MovingWest, MovingEast, MovingSouth, MovingNorth, _isMoving);
            return;
        }

        // Calcule la direction vers la tour en contournant les obstacles
        Vector2 toTower = ((Vector2)_target.transform.position - _rb.position).normalized;
        Vector2 moveDir = _ennemy.GetAvoidanceDirection(toTower, _rb, _obstacleRadius, _obstacleCheckDistance, _obstacleMask);

        _rb.linearVelocity = moveDir * _currentSpeed;
        _ennemy.UpdateMovementAnimator(moveDir, isMoving: _rb.linearVelocity.sqrMagnitude > 0.001f,_animator, _walkingParticle,_lastDirection, MovingWest, MovingEast, MovingSouth, MovingNorth, _isMoving);

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<TowerManager>(out TowerManager tower) && _isAttacking == false)
        {
            if (_lastDirection == MovingWest)
            {
                _animator.SetBool(AttackingWest, true);
            }
            else if (_lastDirection == MovingEast)
            {
                _animator.SetBool(AttackingEast, true);
            }
            else if (_lastDirection == MovingSouth)
            {
                _animator.SetBool(AttackingSouth, true);
            }
            else if (_lastDirection == MovingNorth)
            {
                _animator.SetBool(AttackingNorth, true);
            }

            // Arrête l'ennemi sur la tour et lance la boucle d'attaque
            _asReachedTarget = true;
            _isAttacking = true;
            _rb.linearVelocity = Vector2.zero;
            _ennemy.UpdateMovementAnimator(Vector2.zero, isMoving: _rb.linearVelocity.sqrMagnitude > 0.001f, _animator, _walkingParticle, _lastDirection, MovingWest, MovingEast, MovingSouth, MovingNorth, _isMoving);
            StartCoroutine(AttackObjectSpeed(tower));

        }
        else if (collision.TryGetComponent<Player>(out _))
        {
            _isTouchingPlayer = true;
            _rb.linearVelocity = Vector2.zero;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject == _target)
        {
            _asReachedTarget = false;
        }
        else if (collision.TryGetComponent<Player>(out _))
        {
            _isTouchingPlayer = false;
        }
        else if (collision.TryGetComponent<TowerManager>(out TowerManager tower) && _isAttacking == true)
        {
            StopCoroutine(AttackObjectSpeed(tower));
        }
    }


    private IEnumerator AttackObjectSpeed(TowerManager tower)
    {
        while(_asReachedTarget == true)
        {
            tower.TakeDamage(_damage);
           
            yield return new WaitForSeconds(_currentAttackTime);
        }
        
        _isAttacking = false;
    }

    /// <summary>
    /// Applique des dégâts à l'ennemi et déclenche sa mort si ses points de vie atteignent zéro.
    /// </summary>
    /// <param name="damage">Quantité de dégâts reçus.</param>
    public void TakeDamage(int damage)
    {
        if(_isDead == true)
        {
            return;
        }
        
        _life -= damage;

        Debug.Log($"vous avez fait {damage} dégats");

        if (_life <= 0)
        {
            _isDead = true;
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





