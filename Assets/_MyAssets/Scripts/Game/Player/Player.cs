using UnityEngine;
using System;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using System.Collections;

public class Player : MonoBehaviour
{
    // les constante de animator à ajouter
    private const string MovingWest = "MovingWest";
    private const string MovingEast = "MovingEast";
    private const string MovingSouth = "MovingSouth";
    private const string MovingNorth = "MovingNorth";

    private const string AttackingWest = "AttackingWest";
    private const string AttackingEast = "AttackingEast";
    private const string AttackingSouth = "AttackingSouth";
    private const string AttackingNorth = "AttackingNorth";

    private const string PlayerSpawning = "PlayerSpawning";

    [Header("Mouvement du joueur")]
    [Tooltip("Vitesse de déplacement du joueur")]
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _healthPoints = 10f;

    [Header("Attaques")]
    [Tooltip("Vitesse d'attaque du joueur")]
    [SerializeField] private float _attackDelay = 1f;
    [SerializeField] private int _damage = 1;

    [SerializeField] private ParticleSystem _walkingParticle;
    

    //[Header("Vie")]
    //[Tooltip("Points de vie du joueur")]
    //[SerializeField] private float _maxLives = 3f;
    //[Tooltip("Animation de la mort du joueur")]
    //[SerializeField] private Animator _deathAnimation;

    private Rigidbody2D _rb;
    private GameInput _gameInput;
    private Animator _animator;


    //private SpriteRenderer _spriteRenderer;
    private Vector2 _moveInput;

    private float _nextAttackTime;
    private bool _isAttackHeld;
    private Vector2 _lastMoveDirection = Vector2.down;
    private bool _ennemyIsInFront;
    private bool _isMoving;
    private string _lastDirection = "MovingSouth";
    private bool _isSpawning = false;
    private float _spawningDuration = 0.5f;





    //Events

    /// <summary>
    /// Les vies du joueur ont changé. Le paramètre int représente le nombre de vies restantes.
    /// </summary>
    //public static event Action<int> LivesChanged;

    /// <summary>
    /// Le joueur est mort. Cet événement est déclenché lorsque le joueur n'a plus de vies restantes.
    /// </summary>
    //public static event Action PlayerDied;


    // Abonnement aux événements
    private void OnEnable()
    {
        EnnemyPlayer.EnnemyIsAttacking += HandleDamage;
        _gameInput.AttackPressed += HandleAttackPressed;
        _gameInput.AttackReleased += HandleAttackReleased;
    }

    private void OnDisable()
    {
        EnnemyPlayer.EnnemyIsAttacking -= HandleDamage;
        _gameInput.AttackPressed -= HandleAttackPressed;
        _gameInput.AttackReleased -= HandleAttackReleased;
    }

    // Désabonnement aux événements
    


    private void Awake()
    {
        
        _rb = GetComponentInChildren<Rigidbody2D>();
        _gameInput = FindAnyObjectByType<GameInput>();
        _animator = GetComponentInChildren<Animator>();

        //_deathAnimation = GetComponentInChildren<Animator>();
        //_spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        _isSpawning = true;
        _animator.SetBool(PlayerSpawning, true);
        StartCoroutine(AnimationSpawn());
    }


    private void Update()
    {
        _moveInput = _gameInput.GetVectorNormalized();

        


        

        bool west = false;
        bool east = false;
        bool south = false;
        bool north = false;

        if (_moveInput.x < -0.1f)
        {
            west = true;
            _lastMoveDirection = Vector2.left;
            _lastDirection = MovingWest;
            
        }  
        else if (_moveInput.x > 0.1f)
        {
            east = true;
            _lastMoveDirection = Vector2.right;
            _lastDirection = MovingEast;

        }
        else if (_moveInput.y < -0.1f)
        {
            south = true;
            _lastMoveDirection = Vector2.down;
            _lastDirection = MovingSouth;

        }
        else if (_moveInput.y > 0.1f)
        {
            north = true;
            _lastMoveDirection = Vector2.up;
            _lastDirection = MovingNorth;

        }

        _isMoving = _moveInput.x != 0 || _moveInput.y != 0;

        if (_isMoving && !_walkingParticle.isPlaying)
        {
            _walkingParticle.Play();
        }
        else if (!_isMoving && _walkingParticle.isPlaying)
        {
            _walkingParticle.Stop();
        }


        _animator.SetBool(MovingWest, west);
        _animator.SetBool(MovingEast, east);
        _animator.SetBool(MovingSouth, south);
        _animator.SetBool(MovingNorth, north);

    }

    private void FixedUpdate(){
        Vector2 step = _moveInput * (_moveSpeed * Time.fixedDeltaTime);
        Vector2 target = _rb.position + step;


        _rb.MovePosition(target);
    }

    public void HandleDamage(float damage)
    {
        if (damage > 0)
        {
            _healthPoints -= damage;
        }
    }

    private void HandleAttackPressed()
    {
        _isAttackHeld = true;
    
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

    }


    private void HandleAttackReleased()
    {
        Debug.Log("Realeased");
        _isAttackHeld = false;
        _animator.SetBool(AttackingWest, false);
        _animator.SetBool(AttackingEast, false);
        _animator.SetBool(AttackingSouth, false);
        _animator.SetBool(AttackingNorth, false);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (_isAttackHeld == false || Time.time < _nextAttackTime)
        {
            return;
        }


        if (collision.TryGetComponent<EnnemyTower>(out EnnemyTower ennemy))
        {

            Vector2 enemyPosition = ennemy.transform.position;
            Vector2 playerPostion = transform.position;

            _ennemyIsInFront = false;

           if(_lastMoveDirection == Vector2.up)
            {
                _ennemyIsInFront = enemyPosition.y > playerPostion.y;
            }
          else if (_lastMoveDirection == Vector2.down)
            {
                _ennemyIsInFront = enemyPosition.y < playerPostion.y;
            }
          else if (_lastMoveDirection == Vector2.left)
            {
                _ennemyIsInFront = enemyPosition.x < playerPostion.x;
            }
          else if (_lastMoveDirection == Vector2.right)
            {
                _ennemyIsInFront = enemyPosition.x > playerPostion.x;
            }
           
           if(_ennemyIsInFront == true)
            {
                ennemy.TakeDamage(_damage);
                _nextAttackTime = Time.time + _attackDelay;
            }
        }
    }

    private IEnumerator AnimationSpawn()
    {

        yield return new WaitForSeconds(_spawningDuration);

        _animator.SetBool(PlayerSpawning, false);

    }
}
