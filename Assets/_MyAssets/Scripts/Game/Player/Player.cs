using UnityEngine;
using System;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;

public class Player : MonoBehaviour
{
    // les constante de animator à ajouter

    [Header("Mouvement du joueur")]
    [Tooltip("Vitesse de déplacement du joueur")]
    [SerializeField] private float _moveSpeed = 5f;

    [Header("Attaques")]
    [Tooltip("Vitesse d'attaque du joueur")]
    [SerializeField] private float _attackSpeed = 1f;

    [Header("Vie")]
    [Tooltip("Points de vie du joueur")]
    [SerializeField] private float _maxLives = 3f;
    [Tooltip("Animation de la mort du joueur")]
    [SerializeField] private Animator _deathAnimation;

    private Rigidbody2D _rb;
    private GameInput _gameInput;

    private SpriteRenderer _spriteRenderer;
    private Vector2 _moveInput;
    private Vector2 _minPosition;
    private Vector2 _maxPosition;
    private bool _isAttackingHeld;
    private float _nextAttackTime;
    private int _lives;


    //Events

    /// <summary>
    /// Les vies du joueur ont changé. Le paramètre int représente le nombre de vies restantes.
    /// </summary>
    public static event Action<int> LivesChanged;

    /// <summary>
    /// Le joueur est mort. Cet événement est déclenché lorsque le joueur n'a plus de vies restantes.
    /// </summary>
    public static event Action PlayerDied;



    private void Awake()
    {
        _rb = GetComponentInChildren<Rigidbody2D>();
        _gameInput = FindAnyObjectByType<GameInput>();
        _deathAnimation = GetComponentInChildren<Animator>();
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }
    private void Start()
    {

        LivesChanged?.Invoke(_lives);
    }

    private void Update()
    {
        _moveInput = _gameInput.GetVectorNormalized();

        if (_isAttackingHeld && Time.time >= _nextAttackTime) {
            // Methode d'attaque
        }

    }

    private void FixedUpdate(){
        Vector2 step = _moveInput * (_moveSpeed * Time.fixedDeltaTime);
        Vector2 target = _rb.position + step;

        target.x = Mathf.Clamp(target.x, _minPosition.x, _maxPosition.x);
        target.y = Mathf.Clamp(target.y, _minPosition.y, _maxPosition.y);

        _rb.MovePosition(target);
    }


    private void ComputeLimits()
    {
        Camera mainCamera = Camera.main;
        Vector2 bottomLeft = mainCamera.ViewportToWorldPoint(Vector2.zero);
        Vector2 topRight = mainCamera.ViewportToWorldPoint(Vector2.one);

        _minPosition = bottomLeft;
        _maxPosition = topRight;
    }
}
