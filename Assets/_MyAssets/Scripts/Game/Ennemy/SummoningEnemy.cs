using System;
using System.Collections;
using UnityEngine;

public class SummoningEnemy : MonoBehaviour
{
   
    private const string MovingWest = "MovingWest";
    private const string MovingEast = "MovingEast";
    private const string MovingSouth = "MovingSouth";
    private const string MovingNorth = "MovingNorth";
    private const string IsAttacking = "IsAttacking";

    private const string IsDead = "IsDead";
    private string _lastDirection = "MovingSouth";

    //----------------------------------------------------------------------------------------------------------------------------------------------------------------

    [Header("Déplacement")]
    [Tooltip("Vitesse de descente, en unités par seconde")]
    [SerializeField] private float _speed = 3f;

    //-------------------------------------------------------------------------------------------------------------------------------------------------------------------

    [Header("Dégats")]
    [Tooltip("Points de vie initiaux de l'ennemi")]
    [SerializeField] private int _life = 2;
    [Tooltip("Points accordés lorsque l'ennemi est éliminé")]
    [SerializeField] private int _points = 100;
    [Tooltip("Couleur appliquée brièvement lorsque l'ennemi subit des dégâts")]
    [SerializeField] private Color _damageColor = Color.red;
    [Tooltip("Durée du clignotement de dégâts, en secondes")]
    [SerializeField] private float _damageTime = 0.1f;

    //----------------------------------------------------------------------------------------------------------------------------------------------------------------

    [Header("Effet")]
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

    //----------------------------------------------------------------------------------------------------------------------------------------------------------------
    [Header("Évitement d'obstacles")]
    [Tooltip("Distance de détection des obstacles devant l'ennemi")]
    [SerializeField] private float _obstacleCheckDistance = 1.1f;
    [Tooltip("Rayon utilisé pour tester la présence d'un obstacle")]
    [SerializeField] private float _obstacleRadius = 0.35f;
    [Tooltip("Couches physiques considérées comme des obstacles")]
    [SerializeField] private LayerMask _obstacleMask;

    //----------------------------------------------------------------------------------------------------------------------------------------------------------------

    [Header("apparition")]
    [Tooltip("ennemy se faisant instantié")]
    [SerializeField] private GameObject _summonedEnemyPrefab;
    [Tooltip("nombre d'ennemi instantié")]
    [SerializeField] private int _numberEnemySummoned = 2;
    [Tooltip("nombre d'ennemi instantié suplémentaire")]
    [SerializeField] private int _numberEnemyIncreaseSummoned = 1;
    [Tooltip("Temps entre chaque apparition")]
    [SerializeField] private float _summonTime = 3f;
    [Tooltip("zone ou les ennemi peuve apparaitre")]
    [SerializeField] private float _summonZone = 1.5f;
    [SerializeField] private Transform _enemyContainer;
    [Tooltip("temps arrête pour invoquer")]
    [SerializeField] private float _summonDuration = 1f;

    //----------------------------------------------------------------------------------------------------------------------------------------------------------------

    [Header("Données")]
    [Tooltip("Données de configuration associées à l'ennemi")]
    [SerializeField] private EnemyData _enemyData;

    //----------------------------------------------------------------------------------------------------------------------------------------------------------------

    [Header("Cible")]
    [Tooltip("Objet cible vers lequel l'ennemi se dirige")]
    [SerializeField] private GameObject _target;

    //----------------------------------------------------------------------------------------------------------------------------------------------------------------

    [Header("Sons")]
    [Tooltip("Son joué lors de la mort de l'ennemi")]
    [SerializeField] private AudioClip _deathSound;
    [Tooltip("Son joué lors de l'attaque de l'ennemi")]
    [SerializeField] private AudioClip _attackSound;

    //----------------------------------------------------------------------------------------------------------------------------------------------------------------

    private Ennemy _ennemy;
    private EnemySpeedManager _enemySpeedManager;

    //----------------------------------------------------------------------------------------------------------------------------------------------------------------

    private Rigidbody2D _rb;
    private Animator _animator;
    private Collider2D _collider;
    private AudioSource _audioSource;
    private Color _baseColor;
    private SpriteRenderer _spriteRenderer;

    //----------------------------------------------------------------------------------------------------------------------------------------------------------------

    private bool _asReachedTarget = false;
    private bool _isTouchingPlayer = false;
    private bool _isMoving;
    private bool _isDead = false;
    private bool _isSummoning = false;

    //----------------------------------------------------------------------------------------------------------------------------------------------------------------

    private float _currentSpeed;
    private float _difficultyMultiplier;
    private float _abilityMultiplier;
    private float _nextSummonTime;
    private int _currentNumberEnnemy;
    //----------------------------------------------------------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Déclenché quand le joueur détruit un ennemi, avec ses points.
    /// </summary>
    public static event Action<int> Killed;
    /// <summary>
    /// déclencé quand un ennemy est instantié
    /// </summary>
    public static event Action<int> EnemySummoned;

    private void Awake()
    {
        //référence au différent component nécessaire
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponentInChildren<Animator>();
        _collider = GetComponent<Collider2D>();
        _audioSource = GetComponent<AudioSource>();
        _bloodContainer = GameObject.Find("BloodContainer").transform;
        _enemySpeedManager = FindAnyObjectByType<EnemySpeedManager>();
        _ennemy = GetComponentInChildren<Ennemy>();
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        // définie la vitesse de l'ennemi
        RecalculatedSpeed();

        //définition de variable
        _nextSummonTime = Time.time + _summonTime;
        _currentNumberEnnemy = _numberEnemySummoned;
        _baseColor = _spriteRenderer.color;
    }

    private void Update()
    {
        if(_isDead == true || _isSummoning == true)
        {
            return;
        }

        // Lance une invocation dès que le délai configuré est atteint
        if (Time.time >= _nextSummonTime)
        {
            StartCoroutine(SummonEnnemy());
            _nextSummonTime = Time.time + _summonTime;
        }
    }

    private void FixedUpdate()
    {
        // remet la vitesse a 0 et update l'animation en fonction des booléen

        if (_isDead == true || _isSummoning == true)
        {
            _rb.linearVelocity = Vector2.zero;
            return;
        }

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

        // Avance vers la cible en évitant les obstacles sur le chemin
        Vector2 toTower = ((Vector2)_target.transform.position - _rb.position).normalized;
        Vector2 moveDir = _ennemy.GetAvoidanceDirection(toTower, _rb, _obstacleRadius, _obstacleCheckDistance, _obstacleMask);

        //déplace l'ennemi
        _rb.linearVelocity = moveDir * _currentSpeed;
        _ennemy.UpdateMovementAnimator(moveDir, isMoving: _rb.linearVelocity.sqrMagnitude > 0.001f, _animator, _walkingParticle, _lastDirection, MovingWest, MovingEast, MovingSouth, MovingNorth, _isMoving);

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        // regarde si l'ennemi entre en colision avec le joueur ou la tour et l'arrête
        if (collision.TryGetComponent<TowerManager>(out TowerManager tower))
        {
            _asReachedTarget = true;
            _rb.linearVelocity = Vector2.zero;
        }
        else if (collision.TryGetComponent<Player>(out _))
        {
            _isTouchingPlayer = true;
            _rb.linearVelocity = Vector2.zero;
        }
    }

    // regarde si l'ennemi qui le colider de la tour ou du player et redéfini les boléen a false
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
    }

    /// <summary>
    /// Applique des dégâts à l'ennemi, déclenche l'effet visuel et lance sa mort si sa vie atteint zéro.
    /// </summary>
    /// <param name="damage">Quantité de dégâts reçus.</param>
    public void TakeDamage(int damage)
    {
        _life -= damage; // réduit la vie de l'ennemi

        StartCoroutine(DamageEffect()); // applique un effet de dégat

        if (_isDead == true)        // s'il est mort on retourne
        {
            return;
        }
        if (_life <= 0) // si l'ennemi n'a plus de vie lance la coroutine de mort
        {
            _isDead = true;
            StartCoroutine(HandleDeath());
        }
    }


    private IEnumerator HandleDeath()   
    {
        yield return new WaitForSeconds(0.4f);

        int number = UnityEngine.Random.Range(0, _bloodSplash.Length);  //donne un echifre aléatoire entre 1 et la longueure de la liste
        float randomRotation = UnityEngine.Random.Range(0f, 360f);      // donne une rotation aléatoire
        Quaternion rotation = Quaternion.Euler(0f, 0f, randomRotation);     // le transforme en angle
        
        //instantiation des effets de mort
        Instantiate(_enemyDeathParticle, transform.position, Quaternion.identity);  
        Instantiate(_bloodSplash[number], transform.position, rotation, _bloodContainer);
        Instantiate(_enemyDeathAnim, transform.position, Quaternion.identity, _bloodContainer);

        // Animation et son de mort
        _animator.SetBool(IsDead, true);
        _audioSource.PlayOneShot(_deathSound);

        // désactive le mouvement et le collider
        _rb.constraints = RigidbodyConstraints2D.FreezeAll;
        _collider.enabled = false;

        // détruit l'objet et le défini comme mort
        yield return new WaitForSeconds(1.5f);
        Destroy(gameObject);
        Killed?.Invoke(_points);
    }

    // permet de changer la vitesse en fonction des changement de difficulté
    private void RecalculatedSpeed()
    {
        _difficultyMultiplier = _enemySpeedManager.DifficultyMultiplier;
        _abilityMultiplier = _enemySpeedManager.AbilityMultiplier;
        

        // Recalculer la vitesse actuelle en fonction de la vitesse de base, du multiplicateur de difficulté et du multiplicateur d'aptitude
        _currentSpeed = _speed * _difficultyMultiplier * _abilityMultiplier;

    }

    // coroutine faisant aparitre les ennemi autour du boss
    private IEnumerator SummonEnnemy()
    {
        _isSummoning = true;
        
        // arret du mouvement et jou l'animation d'attaque
        _rb.linearVelocity = Vector2.zero;
        _animator.SetBool(IsAttacking, true);
        yield return new WaitForSeconds(1f);

        // Jouer le son d'attaque et instancier l'ennemi invoqué
        _audioSource.PlayOneShot(_attackSound);

        for (int i = 0; i < _currentNumberEnnemy; i++)
        {
            // calcule une position aléatoire ou instanté les ennemi
            float Xposition = UnityEngine.Random.Range(-_summonZone, _summonZone);
            float Yposition = UnityEngine.Random.Range(-_summonZone, _summonZone);

            // définie la position exact
            Vector2 position = new Vector2(gameObject.transform.position.x + Xposition, gameObject.transform.position.y + Yposition);

            

            // Instancier l'ennemi invoqué à la position calculée
            Instantiate(_summonedEnemyPrefab, position, Quaternion.identity, _enemyContainer);

            // dit qu'un ennemy a été ajouter à la scène
            EnemySummoned?.Invoke(1);
        }

        // Augmente le nombre d'ennemis pour la prochaine invocation
        _currentNumberEnnemy += _numberEnemyIncreaseSummoned;

        yield return new WaitForSeconds(_summonDuration);

        // arret de l'animation d'attaque
        _animator.SetBool(IsAttacking, false);
        _isSummoning = false;
        
    }

    // joue un effet d'attaque sur le boss
    private IEnumerator DamageEffect()
    {
        yield return new WaitForSeconds(0.2f);

        _spriteRenderer.color = _damageColor;

        yield return new WaitForSeconds(_damageTime);

        _spriteRenderer.color = _baseColor;
    }
}

