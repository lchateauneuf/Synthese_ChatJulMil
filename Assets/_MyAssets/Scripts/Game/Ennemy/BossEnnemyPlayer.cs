using System;
using UnityEngine;

public class BossEnnemyPlayer : MonoBehaviour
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
    public static event System.Action<float> EnnemyIsAttacking;





    [Header("Déplacement")]
    [Tooltip("Vitesse de descente, en unités par seconde")]
    [SerializeField] private float _speed = 3f;

    [Header("Objectif à atteindre")]
    [SerializeField] private GameObject _reacheObject;

    [Header("Statisiques")]
    [SerializeField] private int _damage = 5;
    [SerializeField] private float _attackTime = 0.5f;
    [SerializeField] private int _life = 10;
    [SerializeField] private int _points = 250;
    [SerializeField] private EnemyData _enemyData;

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

    private bool _isAttacking = false;
    private bool _isTouchingPlayer = false;
    private Vector2 _moveInput;
    private bool _isMoving;


    private void Awake()
    {
        _rb = GetComponentInChildren<Rigidbody2D>();
        _animator = GetComponentInChildren<Animator>();
        _collider = GetComponentInChildren<Collider2D>();

    }

    private void FixedUpdate()
    {
        
    }

}
