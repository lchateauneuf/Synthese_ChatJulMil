using UnityEngine;
using System;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;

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

    [Header("Mouvement du joueur")]
    [Tooltip("Vitesse de déplacement du joueur")]
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _healthPoints = 10f;

    [Header("Attaques")]
    [Tooltip("Vitesse d'attaque du joueur")]
    [SerializeField] private float _attackDelay = 1f;
    [SerializeField] private int _damage = 1;

    [Header("Reanimation")]
    [Tooltip("Temps de réanimation du joueur")]
    [SerializeField] private float _reviveTime = 3f;

    [Header("Effets visuels")]
    [SerializeField] private ParticleSystem _walkingParticle;
   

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

    private float _baseMovementSpeed;
    private float _baseLifes;
    private float _baseReviveTime;


    // Abonnement aux événements
    private void OnEnable()
    {
        EnnemyPlayer.EnnemyIsAttacking += HandleDamage;
        _gameInput.AttackPressed += HandleAttackPressed;
        _gameInput.AttackReleased += HandleAttackReleased;
        AbilityManager.AbilityChange += HandleAbilityChange;
    }

    private void OnDisable()
    {
        EnnemyPlayer.EnnemyIsAttacking -= HandleDamage;
        _gameInput.AttackPressed -= HandleAttackPressed;
        _gameInput.AttackReleased -= HandleAttackReleased;
        AbilityManager.AbilityChange -= HandleAbilityChange;
    }

    // Désabonnement aux événements
    


    private void Awake()
    {
        _rb = GetComponentInChildren<Rigidbody2D>();
        _gameInput = FindAnyObjectByType<GameInput>();
        _animator = GetComponentInChildren<Animator>();

        //_deathAnimation = GetComponentInChildren<Animator>();
        //_spriteRenderer = GetComponentInChildren<SpriteRenderer>();

    }

    private void Start()
    {
        _baseReviveTime = _reviveTime;
        _baseMovementSpeed = _moveSpeed;
        _baseLifes = _healthPoints;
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

        if (_healthPoints <= 0)
        {
            PlayerDied();
        }
    }

    /// <summary>
    /// Méthode pour gérer les dégâts subis par le joueur. Si le joueur reçoit des dégâts, ses points de vie sont réduits en conséquence.
    /// </summary>
    /// <param name="damage">Le montant de dégâts à infliger au joueur.</param>
    public void HandleDamage(float damage)
    {
        if (damage > 0)
        {
            _healthPoints -= damage;
            Debug.Log("la vie du jouer est descendu");
        }
        
        if (_healthPoints <= 0)
        {
            PlayerDied();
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

    private void PlayerDied()
    {
        Debug.Log("Le joueur est mort");
        
        _moveSpeed = 0f; // Réduit la vitesse de mouvement du joueur à zéro

        // Death animation
        if (_reviveTime > 0f)
        {
            _reviveTime -= Time.fixedDeltaTime;
        }
        else
        {
            _healthPoints = _baseLifes; // Réinitialise les points de vie du joueur
            _moveSpeed = _baseMovementSpeed; // Restaure la vitesse de mouvement du joueur
            _baseReviveTime = _reviveTime; // Réinitialise le temps de réanimation de base
            _rb.position = new Vector2(0, -2); // Réinitialise la position du joueur à l'origine (0,-2)
        }
    }

    private void HandleAttackReleased()
    {
        Debug.Log("Released");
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


        if (collision.TryGetComponent<EnnemyPlayer>(out EnnemyPlayer ennemyPlayer))
        {

            Vector2 enemyPosition = ennemyPlayer.transform.position;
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
                ennemyPlayer.TakeDamage(_damage);
                _nextAttackTime = Time.time + _attackDelay;
            }
        }

        if (collision.TryGetComponent<EnnemyTower>(out EnnemyTower ennemy))
        {

            Vector2 enemyPosition = ennemy.transform.position;
            Vector2 playerPostion = transform.position;

            _ennemyIsInFront = false;

            if (_lastMoveDirection == Vector2.up)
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

            if (_ennemyIsInFront == true)
            {
                ennemy.TakeDamage(_damage);
                _nextAttackTime = Time.time + _attackDelay;
            }
        }
    }

    private void HandleAbilityChange(AbilityData p_ability)
    {
        switch(p_ability.Type)
        {
            case AbilityType.PlayerSpeed:
                {
                    _moveSpeed *= 1 + p_ability.Value; 
                    break;
                }
            case AbilityType.PlayerDamage:
                {
                    _damage += (int)p_ability.Value;
                    break;
                }
        }
            
    }

    //private void TakeDamage(int p_damage)
    //{
    //    _healthPoints -= p_damage;

    //    Debug.Log($"vous avez perdu {p_damage} vie");

    //    if (_healthPoints <= 0)
    //    {
    //        PlayerDied();
    //    }
    //}
}
