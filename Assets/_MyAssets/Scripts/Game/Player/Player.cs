using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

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


    [Header("Attaques")]
    [Tooltip("Vitesse d'attaque du joueur")]
    [SerializeField] private float _attackDelay = 1f;
    [Tooltip("Nombre de dégats que le joueur fait")]
    [SerializeField] private int _damage = 1;


    [Header("Vie du joueur")]
    [Tooltip("Mettre le slider de la barre de vie du joueur")]
    [SerializeField] private Slider _healtBar;
    [Tooltip("Nombre de points de vie du joueur")]
    [SerializeField] private float _healthPoints = 10f;


    [Header("Effets visuels")]
    [Tooltip("Systèrme de particules pour l'effet de marche du joueur")]
    [SerializeField] private ParticleSystem _walkingParticle;
    [Tooltip("Animation du bouclier d'invincibilité")]
    [SerializeField] private GameObject _invincibilityShield;
    [Tooltip("La couleur que le joueur aura quand il va se faire toucher")]
    [SerializeField] private Color _damageColor = Color.red;
    [Tooltip("Le nombre de temps que le joueur aura la couleur quand il sera toucher")]
    [SerializeField] private float _damageTime = 0.1f;

    [Header("Termine la partie")]
    [Tooltip("mps avant la fin de la partie si le joueur ne bouge pas")]
    [SerializeField] private float _idleTimer;
    

    private Rigidbody2D _rb;
    private GameInput _gameInput;
    private Animator _animator;
    private Color _baseColor;
    private GameObject _activeShieldInstance;
    private SpriteRenderer _spriteRenderer;
    private TowerManager _towerManager;

    private Vector2 _moveInput;
    private Vector2 _lastMoveDirection = Vector2.down;

    private float _time;
    private float _nextAttackTime;
    private string _lastDirection = "MovingSouth";

    private bool _isAttackHeld;
    private bool _ennemyIsInFront;
    private bool _isMoving;
    private bool _isDead;
    private bool _isInvincible = false;
    private bool _isInvincibleNextWave = false;
    private bool _cantMove;

    /// <summary>
    /// Déclenché lorsque le joueur meurt, avec une r�f�rence au joueur.
    /// </summary>
    public event Action<Player> PlayerDiedAction;

    // Abonnement aux événements
    private void OnEnable()
    {
        EnnemyPlayer.EnnemyIsAttacking += HandleDamage;
        BossEnnemyPlayer.EnnemyIsAttacking += HandleDamage;
        ThrownObject.EnnemyIsAttacking += HandleDamage;
        _gameInput.AttackPressed += HandleAttackPressed;
        _gameInput.AttackReleased += HandleAttackReleased;
        AbilityManager.AbilityChange += HandleAbilityChange;
    }

    private void OnDisable()
    {
        EnnemyPlayer.EnnemyIsAttacking -= HandleDamage;
        BossEnnemyPlayer.EnnemyIsAttacking -= HandleDamage;
        ThrownObject.EnnemyIsAttacking -= HandleDamage;
        _gameInput.AttackPressed -= HandleAttackPressed;
        _gameInput.AttackReleased -= HandleAttackReleased;
        AbilityManager.AbilityChange -= HandleAbilityChange;
    }

    // Désabonnement aux événements



    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _gameInput = FindAnyObjectByType<GameInput>();
        _towerManager = FindAnyObjectByType<TowerManager>();
        _animator = GetComponentInChildren<Animator>();

        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        // Initialise la barre de vie et mémorise la couleur d'origine du sprite
        _healtBar.maxValue = _healthPoints;
        _healtBar.value = _healthPoints;
        _baseColor = _spriteRenderer.color;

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

        // Détermine la direction dominante à partir du vecteur d'entrée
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

        //Mets a jour l'animator
        _animator.SetBool(MovingWest, west);
        _animator.SetBool(MovingEast, east);
        _animator.SetBool(MovingSouth, south);
        _animator.SetBool(MovingNorth, north);

        if (_isAttackHeld)
        {
            UpdateAttackDirection();
        }

        CheckPlayerActivity();
    }

    private void FixedUpdate()
    {
        if (_isDead == true)
        {

            return;
        }

        if (_cantMove == true)
        {
            _rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 step = _moveInput * (_moveSpeed * Time.fixedDeltaTime);
        Vector2 target = _rb.position + step;


        _rb.MovePosition(target);

    }

    /// <summary>
    /// Méthode pour g�rer les dégats subis par le joueur. Si le joueur re�oit des dégats, ses points de vie sont r�duits en cons�quence.
    /// </summary>
    /// <param name="damage">Le montant de d�g�ts � infliger au joueur.</param>
    public void HandleDamage(float damage)
    {
        if (_isDead == true)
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
            _healtBar.value = _healthPoints;
            StartCoroutine(DamageEffect());
        }

        if (_healthPoints <= 0)
        {
            PlayerDied();
        }
    }

    private void HandleAttackPressed()
    {
        //Regarde si l'attaque est appuyé pour laisser le doigt appuyer sur la touche d'attaque
        _isAttackHeld = true;

        UpdateAttackDirection();

    }

    private void UpdateAttackDirection()
    {
        // Active uniquement le booléen d'attaque correspondant à la dernière direction
        if (_lastDirection == MovingWest)
        {
            _animator.SetBool(AttackingWest, true);
            _animator.SetBool(AttackingEast, false);
            _animator.SetBool(AttackingSouth, false);
            _animator.SetBool(AttackingNorth, false);
        }
        else if (_lastDirection == MovingEast)
        {
            _animator.SetBool(AttackingWest, false);
            _animator.SetBool(AttackingEast, true);
            _animator.SetBool(AttackingSouth, false);
            _animator.SetBool(AttackingNorth, false);
        }
        else if (_lastDirection == MovingSouth)
        {
            _animator.SetBool(AttackingWest, false);
            _animator.SetBool(AttackingEast, false);
            _animator.SetBool(AttackingSouth, true);
            _animator.SetBool(AttackingNorth, false);
        }
        else if (_lastDirection == MovingNorth)
        {
            _animator.SetBool(AttackingWest, false);
            _animator.SetBool(AttackingEast, false);
            _animator.SetBool(AttackingSouth, false);
            _animator.SetBool(AttackingNorth, true);
        }
    }

    //méthode qui invoke un événement quand le player meurt
    private void PlayerDied()
    {
        if (_isDead)
        {
            return;
        }
        _isDead = true;

        // Coupe tout déplacement restant dès que la mort est déclenchée
        _moveSpeed = 0f; // Réduit la vitesse de mouvement du joueur � z�ro
        _moveInput = Vector2.zero;

        _walkingParticle.Stop();
        _animator.SetBool(IsDead, true);

        PlayerDiedAction?.Invoke(this);
    }

    //quand l'attaque est relacher
    private void HandleAttackReleased()
    {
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

        // Vérifie si l'ennemi se trouve devant le joueur selon sa dernière direction
        if (collision.TryGetComponent<EnnemyPlayer>(out EnnemyPlayer ennemyPlayer))
        {

            Vector2 enemyPosition = ennemyPlayer.transform.position;
            Vector2 playerPostion = transform.position;

            _ennemyIsInFront = false;

            //verifie si l'ennemie se trouve devant le joueur lorsqu'il attaque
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
                ennemyPlayer.TakeDamage(_damage);
                _nextAttackTime = Time.time + _attackDelay;
            }
        }

        //verifie si l'ennemie se trouve devant le joueur lorsqu'il attaque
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

        //verifie si l'ennemie se trouve devant le joueur lorsqu'il attaque
        if (collision.TryGetComponent<SummoningEnemy>(out SummoningEnemy summoningEnnemy))
        {

            Vector2 enemyPosition = summoningEnnemy.transform.position;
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
                summoningEnnemy.TakeDamage(_damage);
                _nextAttackTime = Time.time + _attackDelay;
            }
        }

        //verifie si l'ennemie se trouve devant le joueur lorsqu'il attaque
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

        //verifie si l'ennemie se trouve devant le joueur lorsqu'il attaque
        if (collision.TryGetComponent<BossEnnemyPlayer>(out BossEnnemyPlayer bossEnnemyPlayer))
        {
            Vector2 enemyPosition = bossEnnemyPlayer.transform.position;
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
                bossEnnemyPlayer.TakeDamage(_damage);
                _nextAttackTime = Time.time + _attackDelay;
            }
        }
    }

    //méthode qui gere le changement des abilitées
    private void HandleAbilityChange(AbilityData p_ability)
    {
        switch (p_ability.Type)
        {
            //la vitesse du joueur
            case AbilityType.PlayerSpeed:
                {
                    _moveSpeed *= 1 + p_ability.Value;
                    break;
                }
            // les dégats du joueur
            case AbilityType.PlayerDamage:
                {
                    _damage += (int)p_ability.Value;
                    break;
                }
            //la vie du joueur
            case AbilityType.PlayerHealth:
                {
                    _healthPoints += p_ability.Value;
                    break;
                }
            //l'invincibilité du joueur
            case AbilityType.PlayerInvincible:
                {
                    SetInvincibleNextWave(true);
                    break;
                }
        }

    }

    /// <summary>
    /// Méthode publique pour d�finir l'�tat d'invincibilité du joueur pour la prochaine vague. Cette m�thode est utilis�e pour rendre le joueur invincible ou vuln�rable lors de la prochaine vague d'ennemis.
    /// </summary>
    /// <param name="p_isInvincible">Indique si le joueur doit etre invincible lors de la prochaine vague.</param>
    public void SetInvincibleNextWave(bool p_isInvincible)
    {
        _isInvincibleNextWave = p_isInvincible;
    }

    /// <summary>
    /// Méthode publique appele lorsqu'une nouvelle vague d'ennemis commence. Elle vérifie si le joueur doit être invincible pour cette vague et applique l'état d'invincibilité en conséquence.
    /// </summary>
    public void OnWaveStarted()
    {
        if (_isInvincibleNextWave)
        {
            _isInvincible = true; // Rendre le joueur invincible pour cette vague
            _isInvincibleNextWave = false; // Réinitialiser l'etat d'invincibilité pour la prochaine vague

            // Instancier le bouclier d'invincibilit� si n�cessaire
            if (_activeShieldInstance == null && _invincibilityShield != null)
            {
                _activeShieldInstance = Instantiate(_invincibilityShield, transform.position, Quaternion.identity, transform);
                _activeShieldInstance.transform.localPosition = Vector3.zero;
            }


        }
    }

    /// <summary>
    /// Méthode publique appelée lorsqu'une vague d'ennemis se termine. Elle réinitialise l'état d'invincibilité du joueur apris la fin de la vague.
    /// </summary>
    public void OnWaveEnded()
    {
        _isInvincible = false; // Réinitialiser l'état d'invincibilité après la fin de la vague

        // Détruire le bouclier d'invincibilit� si n�cessaire
        if (_activeShieldInstance != null)
        {
            Destroy(_activeShieldInstance);
            _activeShieldInstance = null;
        }

    }

    /// <summary>
    /// Méthode publique pour appliquer une capacité au joueur. Cette m�thode est appelée lorsqu'une capacité est activée et elle déclenche la gestion des changements de capacité.
    /// </summary>
    /// <param name="p_ability">La capacité à appliquer au joueur.</param>
    public void ApplyAbility(AbilityData p_ability)
    {
        HandleAbilityChange(p_ability);
    }

    private IEnumerator DamageEffect()
    {
        _spriteRenderer.color = _damageColor;

        yield return new WaitForSeconds(_damageTime);

        _spriteRenderer.color = _baseColor;
    }

    /// <summary>
    /// méthode qui arrete les mouvement du joueurs
    /// </summary>
    public void StopPlayerMovement()
    {
        _cantMove = true;
        _rb.linearVelocity = Vector2.zero;
    }


    /// <summary>
    ///  méthode qui commence les mouvement du joueur
    /// </summary>
    public void StartPlayerMovement()
    {
        _cantMove = false;
    }

    private void CheckPlayerActivity()
    {
        if (_isDead || _cantMove)
        {
            return;
        }

        if (_moveInput == Vector2.zero)
        {
            _time += Time.deltaTime;

            if (_time >= _idleTimer)
            {
                
                _towerManager.DestroyTower();
            }
        }
        else
        {
            _time = 0f;
        }
    }
}
