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

    private const string IsDead = "IsDead";

    //[SerializeField] private bool _isInvincibleNextWave = false;

    [Header("Mouvement du joueur")]
    [Tooltip("Vitesse de déplacement du joueur")]
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _healthPoints = 10f;

    [Header("Attaques")]
    [Tooltip("Vitesse d'attaque du joueur")]
    [SerializeField] private float _attackDelay = 1f;
    [SerializeField] private int _damage = 1;

    

    [Header("Effets visuels")]
    [Tooltip("Système de particules pour l'effet de marche du joueur")]
    [SerializeField] private ParticleSystem _walkingParticle;
    [Tooltip("Animation du bouclier d'invincibilité")]
    [SerializeField] private GameObject _invincibilityShield;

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
    private bool _isDead;
    private bool _isInvincible = false;
    private bool _isInvincibleNextWave = false;
    private GameObject _activeShieldInstance;

    /// <summary>
    /// Déclenché lorsque le joueur meurt, avec une référence au joueur.
    /// </summary>
    public event Action<Player> PlayerDiedAction;

    // Abonnement aux événements
    private void OnEnable()
    {
        EnnemyPlayer.EnnemyIsAttacking += HandleDamage;
        BossEnnemyPlayer.EnnemyIsAttacking += HandleDamage;
        _gameInput.AttackPressed += HandleAttackPressed;
        _gameInput.AttackReleased += HandleAttackReleased;
        AbilityManager.AbilityChange += HandleAbilityChange;
    }

    private void OnDisable()
    {
        EnnemyPlayer.EnnemyIsAttacking -= HandleDamage;
        BossEnnemyPlayer.EnnemyIsAttacking -= HandleDamage;
        _gameInput.AttackPressed -= HandleAttackPressed;
        _gameInput.AttackReleased -= HandleAttackReleased;
        AbilityManager.AbilityChange -= HandleAbilityChange;
    }

    // Désabonnement aux événements
    


    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _gameInput = FindAnyObjectByType<GameInput>();
        _animator = GetComponentInChildren<Animator>();

        //_deathAnimation = GetComponentInChildren<Animator>();
        //_spriteRenderer = GetComponentInChildren<SpriteRenderer>();

    }

 


    private void Update()
    {
        if (_isDead)
        {
            return;
        }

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

    private void FixedUpdate()
    {
       if(_isDead == true)
        {
            
            return;
        }
                
        Vector2 step = _moveInput * (_moveSpeed * Time.fixedDeltaTime);
        Vector2 target = _rb.position + step;


        _rb.MovePosition(target);

    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"OnTriggerEnter2D touché par : {other.name}");

        if (other.TryGetComponent<ThrownObject>(out ThrownObject thrownObject))
        {
            Destroy(thrownObject.gameObject);
            HandleDamage(thrownObject.Damage);
        }
    }

    /// <summary>
    /// Méthode pour gérer les dégâts subis par le joueur. Si le joueur reçoit des dégâts, ses points de vie sont réduits en conséquence.
    /// </summary>
    /// <param name="damage">Le montant de dégâts à infliger au joueur.</param>
    public void HandleDamage(float damage)
    {
        if(_isDead == true)
        {
            return;
        }

        if (_isInvincible)
        {
            return;
        }
        
        if (damage > 0)
        {
            _healthPoints -= damage;
            Debug.Log("la vie du joueur est descendue");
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
        if (_isDead)
        {
            return;
        }

        _isDead = true;
        Debug.Log("Le joueur est mort");
        
        _moveSpeed = 0f; // Réduit la vitesse de mouvement du joueur à zéro
        _moveInput = Vector2.zero;

        _walkingParticle.Stop();
        _animator.SetBool(IsDead, true);

        PlayerDiedAction?.Invoke(this);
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

        if (collision.TryGetComponent<ShootingEnnemy>(out ShootingEnnemy shootingEnnemy))
        {

            Vector2 enemyPosition = shootingEnnemy.transform.position;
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
                shootingEnnemy.TakeDamage(_damage);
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
            case AbilityType.PlayerHealth:
                {
                    _healthPoints += p_ability.Value;
                    break;
                }
            case AbilityType.PlayerInvincible:
                {
                    SetInvincibleNextWave(true);
                    break;
                }
        }
            
    }

    /// <summary>
    /// Méthode publique pour définir l'état d'invincibilité du joueur pour la prochaine vague. Cette méthode est utilisée pour rendre le joueur invincible ou vulnérable lors de la prochaine vague d'ennemis.
    /// </summary>
    /// <param name="p_isInvincible">Indique si le joueur doit être invincible lors de la prochaine vague.</param>
    public void SetInvincibleNextWave(bool p_isInvincible)
    {
        _isInvincibleNextWave = p_isInvincible;
    }

    /// <summary>
    /// Méthode publique appelée lorsqu'une nouvelle vague d'ennemis commence. Elle vérifie si le joueur doit être invincible pour cette vague et applique l'état d'invincibilité en conséquence.
    /// </summary>
    public void OnWaveStarted()
    {
        if (_isInvincibleNextWave)
        {
            _isInvincible = true; // Rendre le joueur invincible pour cette vague
            _isInvincibleNextWave = false; // Réinitialiser l'état d'invincibilité pour la prochaine vague

            // Instancier le bouclier d'invincibilité si nécessaire
            if (_activeShieldInstance == null && _invincibilityShield != null)
            {
                _activeShieldInstance = Instantiate(_invincibilityShield, transform.position, Quaternion.identity, transform);
                _activeShieldInstance.transform.localPosition = Vector3.zero;
            }


        }
    }

    /// <summary>
    /// Méthode publique appelée lorsqu'une vague d'ennemis se termine. Elle réinitialise l'état d'invincibilité du joueur après la fin de la vague.
    /// </summary>
    public void OnWaveEnded()
    {
        _isInvincible = false; // Réinitialiser l'état d'invincibilité après la fin de la vague

        // Détruire le bouclier d'invincibilité si nécessaire
        if (_activeShieldInstance != null)
        {
            Destroy(_activeShieldInstance);
            _activeShieldInstance = null;
        }

    }

    /// <summary>
    /// Méthode publique pour appliquer une capacité au joueur. Cette méthode est appelée lorsqu'une capacité est activée et elle déclenche la gestion des changements de capacité.
    /// </summary>
    /// <param name="p_ability">La capacité à appliquer au joueur.</param>
    public void ApplyAbility(AbilityData p_ability)
    {
        HandleAbilityChange(p_ability);
    }


}
