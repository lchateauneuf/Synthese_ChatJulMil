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
    [Tooltip("objet que l'ennemy doit atteindre")]
    [SerializeField] private GameObject _reacheObject;


    [Header("Dégats")]
    [SerializeField] private int _damage = 1;
    [SerializeField] private float _attackTime = 2f;
    [SerializeField] private int _life = 2;
    [SerializeField] private int _points = 100;

    [SerializeField] private ParticleSystem _walkingParticle;
    [SerializeField] private GameObject _enemyDeathParticle;
    [SerializeField] private GameObject[] _bloodSplash;
    [SerializeField] private UnityEngine.Transform _bloodContainer;
    [SerializeField] private GameObject _enemyDeathAnim;

    [SerializeField] private float _obstacleCheckDistance = 1.1f;
    [SerializeField] private float _obstacleRadius = 0.35f;
    [SerializeField] private LayerMask _obstacleMask;

    private Rigidbody2D _rb;
    private Animator _animator;
    private Collider2D _collider;
    private string _lastDirection = "MovingSouth";
    private bool _asReachedObject = false;
    private bool _isAttacking = false;
    private bool _isTouchingPlayer = false;
    private Vector2 _moveInput;
    private bool _isMoving;



    /// <summary>
    /// Déclenché quand un laser du joueur détruit un ennemi, avec ses points.
    /// </summary>
    public static event Action<int> Killed;

    private void OnEnable()
    {
        AbilityManager.AbilityChange += HandleAbilityChange;
        EnemyWaveManager.DifficultyChanged += HandleDifficultyChange;
    }

    private void OnDisable()
    {
        AbilityManager.AbilityChange -= HandleAbilityChange;
        EnemyWaveManager.DifficultyChanged -= HandleDifficultyChange;
    }

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponentInChildren<Animator>();
        _collider = GetComponent<Collider2D>();

        _bloodContainer = GameObject.Find("BloodContainer").transform;

    }

    private void FixedUpdate()
    {
        if (_asReachedObject == true)
        {
            _rb.linearVelocity = Vector2.zero;
            UpdateMovementAnimator(Vector2.zero, isMoving: false);
            return;
        }

        if (_isTouchingPlayer == true)
        {
            _rb.linearVelocity = Vector2.zero;
            UpdateMovementAnimator(Vector2.zero, isMoving: false);
            return;
        }

        if (_reacheObject == null)
        {
            UpdateMovementAnimator(Vector2.zero, isMoving: false);
            return;
        }


        Vector2 toTower = ((Vector2)_reacheObject.transform.position - _rb.position).normalized;
        Vector2 moveDir = GetAvoidanceDirection(toTower);

        _rb.linearVelocity = moveDir * _speed;
        UpdateMovementAnimator(moveDir, isMoving: _rb.linearVelocity.sqrMagnitude > 0.001f);

    }

    private Vector2 GetAvoidanceDirection(Vector2 p_desiredDir)
    {
        RaycastHit2D hit = Physics2D.CircleCast(_rb.position, _obstacleRadius, p_desiredDir, _obstacleCheckDistance, _obstacleMask);
        if (hit.collider == null)
        {
            return p_desiredDir;
        }

        if (hit.collider != null)
        {
            Debug.Log("Obstacle détecté : " + hit.collider.name);
        }
        else
        {
            Debug.Log("Aucun obstacle détecté");
        }


        float[] angles = { 35f, -35f, 70f, -70f, 105f, -105f };
        foreach (float angle in angles)
        {
            Vector2 candidate = Quaternion.Euler(0, 0, angle) * p_desiredDir;
            RaycastHit2D check = Physics2D.CircleCast(_rb.position, _obstacleRadius, candidate, _obstacleCheckDistance, _obstacleMask);
            if (check.collider == null)
            {
                return candidate.normalized;
            }
        }

        return p_desiredDir;
    }
    private void UpdateMovementAnimator(Vector2 moveDir, bool isMoving)
    {
        if (_animator == null) return;

        bool west = false;
        bool east = false;
        bool south = false;
        bool north = false;

        if (isMoving)
        {
            if (moveDir.x < -0.1f)
            {
                west = true;
                _lastDirection = MovingWest;
            }
            else if (moveDir.x > 0.1f)
            {
                east = true;
                _lastDirection = MovingEast;
            }
            else if (moveDir.y < -0.1f)
            {
                south = true;
                _lastDirection = MovingSouth;
            }
            else if (moveDir.y > 0.1f)
            {
                north = true;
                _lastDirection = MovingNorth;
            }
        }

        _isMoving = moveDir.x != 0 || moveDir.y != 0;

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
            _asReachedObject = true;
            _isAttacking = true;
            _rb.linearVelocity = Vector2.zero;
            UpdateMovementAnimator(Vector2.zero, isMoving: false);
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
        if (collision.gameObject == _reacheObject)
        {
            _asReachedObject = false;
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
        while(_asReachedObject == true)
        {
            tower.TakeDamage(_damage);
           
            yield return new WaitForSeconds(_attackTime);
        }
        
        _isAttacking = false;
    }


    public void TakeDamage(int damage)
    {
        _life -= damage;

        Debug.Log($"vous avez fait {damage} dégats");

        if (_life <= 0)
        {  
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
        _animator.SetBool(IsDead, true);
        _rb.constraints = RigidbodyConstraints2D.FreezeAll;
        _collider.enabled = false;
        yield return new WaitForSeconds(1.2f);
        Destroy(gameObject);
        Killed?.Invoke(_points);
    }








    private void HandleAbilityChange(AbilityData p_ability)
    {
        switch (p_ability.Type)
        {
            case AbilityType.EnemySpeed:
                {
                    _speed *= 1 - p_ability.Value;
                    break;
                }
        }

    }

    private void HandleDifficultyChange(float p_augmentationPourcentage)
    {
       _speed += p_augmentationPourcentage;
       _attackTime += p_augmentationPourcentage;
    }
}





