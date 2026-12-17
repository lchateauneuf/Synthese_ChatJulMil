using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEditor.Toolbars;
using UnityEngine;

public class EnnemyPlayer : MonoBehaviour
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
    public static event Action<float> EnnemyIsAttacking;
    


    [Header("Déplacement")]
    [Tooltip("Vitesse de descente, en unités par seconde")]
    [SerializeField] private float _speed = 3f;



    [Header("Statisiques")]
    [Tooltip("Dégâts infligés au joueur à chaque attaque")]
    [SerializeField] private int _damage = 1;
    [Tooltip("Délai de base entre deux attaques, en secondes")]
    [SerializeField] private float _attackTime = 1.5f;
    [Tooltip("Points de vie initiaux de l'ennemi")]
    [SerializeField] private int _life = 2;
    [Tooltip("Points accordés lorsque l'ennemi est éliminé")]
    [SerializeField] private int _points = 100;
    [Tooltip("Données de configuration associées à l'ennemi")]
    [SerializeField]private EnemyData _enemyData;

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


    [Header("Son")]
    [Tooltip("Son joué lors de la mort de l'ennemi")]
    [SerializeField] private AudioClip _deathSound;

    private Transform _reacheTarget;
    private Ennemy _ennemy;
    private Rigidbody2D _rb;
    private Animator _animator;
    private Collider2D _collider;
    private string _lastDirection = "MovingSouth";
    private bool _isAttacking = false;
    private bool _isTouchingPlayer = false;
    private bool _isMoving;
    private AudioSource _audioSource;
    private float _currentSpeed;
    private float _difficultyMultiplier;
    private float _abilityMultiplier;
    private float _attackMultiplier;
    private float _currentAttackTime;
    private EnemySpeedManager _enemySpeedManager;
    private bool _isDead;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponentInChildren<Animator>();
        _collider = GetComponent<Collider2D>();
        _audioSource = GetComponent<AudioSource>();
        _enemySpeedManager = FindAnyObjectByType<EnemySpeedManager>();


        // Cible le joueur par défaut s'il est présent dans la scène
        Player player = FindAnyObjectByType<Player>();
        if (player != null)
        {
            _reacheTarget = player.transform;
        }

        _bloodContainer = GameObject.Find("BloodContainer").transform;
        _ennemy = GetComponentInChildren<Ennemy>();

        RecalculatedSpeed();
    }

    private void FixedUpdate()
    {
        
        if (_isTouchingPlayer == true)
        {
            _rb.linearVelocity = Vector2.zero;
            _ennemy.UpdateMovementAnimator(Vector2.zero, isMoving: _rb.linearVelocity.sqrMagnitude > 0.001f, _animator, _walkingParticle, _lastDirection, MovingWest, MovingEast, MovingSouth, MovingNorth, _isMoving);
            return;
        }

        if (_reacheTarget == null)
        {
            _ennemy.UpdateMovementAnimator(Vector2.zero, isMoving: _rb.linearVelocity.sqrMagnitude > 0.001f, _animator, _walkingParticle, _lastDirection, MovingWest, MovingEast, MovingSouth, MovingNorth, _isMoving);
            return;
        }

        // Calcule la direction vers la cible en évitant les obstacles détectés
        Vector2 toPlayer = ((Vector2)_reacheTarget.position - _rb.position).normalized;
        Vector2 moveDir = _ennemy.GetAvoidanceDirection(toPlayer, _rb, _obstacleRadius, _obstacleCheckDistance, _obstacleMask);

        _rb.linearVelocity = moveDir * _currentSpeed;
        _ennemy.UpdateMovementAnimator(moveDir, isMoving: _rb.linearVelocity.sqrMagnitude > 0.001f,_animator, _walkingParticle, _lastDirection, MovingWest, MovingEast, MovingSouth, MovingNorth, _isMoving);
    }





    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Player>(out Player player) && _isAttacking == false)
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

            // Immobilise l'ennemi le temps de la boucle d'attaque au contact
            _isAttacking = true;
            _rb.linearVelocity = Vector2.zero;
            _isTouchingPlayer = true;
            _ennemy.UpdateMovementAnimator(Vector2.zero, isMoving :false, _animator, _walkingParticle, _lastDirection, MovingWest, MovingEast, MovingSouth, MovingNorth, _isMoving);
            StartCoroutine(AttackObjectSpeed(player));

        }


    }


    private void OnTriggerExit2D(Collider2D collision)
    {

        if (collision.TryGetComponent<Player>(out Player player) && _isAttacking == true)
        {
            _isTouchingPlayer = false;
            _isAttacking = false;

            _animator.SetBool(AttackingWest, false);
            _animator.SetBool(AttackingEast, false);
            _animator.SetBool(AttackingSouth, false);
            _animator.SetBool(AttackingNorth, false);
        }
    }

    private IEnumerator AttackObjectSpeed(Player player)
    {
        while (_isTouchingPlayer == true)
        {
            yield return new WaitForSeconds(_currentAttackTime);

            Debug.Log($"Ennemi attaque le joueur ! Dégâts : {_damage}");
            EnnemyIsAttacking?.Invoke(_damage);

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

        Debug.Log($"Ennemi touché ! Dégâts : {damage} | Vie restante : {_life}");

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

        //Aimation et son de mort
        _animator.SetBool(IsDead, true);
        _audioSource.PlayOneShot(_deathSound);

        _rb.constraints = RigidbodyConstraints2D.FreezeAll;
        _collider.enabled = false;
        yield return new WaitForSeconds(1.2f);
        Destroy(gameObject);
        Killed?.Invoke(_points);
    }

    /// <summary>
    /// Méthode pour définir la cible de l'ennemi. Cette méthode est utilisée pour assigner le joueur ou un autre objet comme cible de l'ennemi.
    /// </summary>
    /// <param name="target">La cible à assigner à l'ennemi.</param>
    public void SetTarget(Transform target)
    {
        _reacheTarget = target;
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


