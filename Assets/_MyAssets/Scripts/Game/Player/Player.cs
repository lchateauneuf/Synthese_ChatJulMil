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

    [Header("Mouvement du joueur")]
    [Tooltip("Vitesse de déplacement du joueur")]
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _healthPoints = 10f;

    //[Header("Attaques")]
    //[Tooltip("Vitesse d'attaque du joueur")]
    //[SerializeField] private float _attackSpeed = 1f;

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
    }

    // Désabonnement aux événements
    private void OnDisable()
    {
        EnnemyPlayer.EnnemyIsAttacking -= HandleDamage;
    }


    private void Awake()
    {
        _rb = GetComponentInChildren<Rigidbody2D>();
        _gameInput = FindAnyObjectByType<GameInput>();
        _animator = GetComponentInChildren<Animator>();

        //_deathAnimation = GetComponentInChildren<Animator>();
        //_spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }


    private void Update()
    {
        _moveInput = _gameInput.GetVectorNormalized();

        bool west = false;
        bool east = false;
        bool south = false;
        bool north = false;

        if (_moveInput.x < -0.1f)
            west = true;
        else if (_moveInput.x > 0.1f)
            east = true;
        else if (_moveInput.y < -0.1f)
            south = true;
        else if (_moveInput.y > 0.1f)
            north = true;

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
    
}
