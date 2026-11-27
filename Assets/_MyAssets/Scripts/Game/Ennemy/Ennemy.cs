using System;
using System.Collections;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Ennemy : MonoBehaviour
{
    private const string MovingWest = "MovingWest";
    private const string MovingEast = "MovingEast";
    private const string MovingSouth = "MovingSouth";
    private const string MovingNorth = "MovingNorth";

    private Rigidbody2D _rb;
    private Animator _animator;

    [Header("Déplacement")]
    [Tooltip("Vitesse de déplacement, en unités par seconde")]
    [SerializeField] private float _speed = 3f;
    [Tooltip("Objet que l'ennemi doit atteindre")]
    [SerializeField] private GameObject _reacheObject;

    [Header("Dégâts")]
    [SerializeField] private int _damage = 1;
    [SerializeField] private float _attackTime = 2f;
    [SerializeField] private int _life = 2;
    

    private bool _asReachedObject = false;
    private bool _isAttacking = false;
   

    /// <summary>
    /// Déclenché quand un laser du joueur détruit un ennemi, avec ses points.
    /// </summary>
    public static event Action Killed;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponentInChildren<Animator>();
    }

    private void FixedUpdate()
    {
        if (_asReachedObject == true)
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

        Vector2 objectPosition = _reacheObject.transform.position;
        Vector2 direction = (objectPosition - _rb.position).normalized;

        _rb.linearVelocity = direction * _speed;
        UpdateMovementAnimator(direction, isMoving: _rb.linearVelocity.sqrMagnitude > 0.001f);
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
                west = true;
            else if (moveDir.x > 0.1f)
                east = true;
            else if (moveDir.y < -0.1f)
                south = true;
            else if (moveDir.y > 0.1f)
                north = true;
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
            _asReachedObject = true;
            _isAttacking = true;
            _rb.linearVelocity = Vector2.zero;
            UpdateMovementAnimator(Vector2.zero, isMoving: false);
            StartCoroutine(AttackObjectSpeed(tower));
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (_reacheObject != null && collision.gameObject == _reacheObject)
        {
            _asReachedObject = false;
        }
    }

    private IEnumerator AttackObjectSpeed(TowerManager tower)
    {
        while (_asReachedObject == true && tower != null)
        {
            tower.TakeDamage(_damage);
            yield return new WaitForSeconds(_attackTime);
        }

        _isAttacking = false;
    }

    public void TakeDamage(int damage)
    {
        _life =- damage;

        Debug.Log($"vous avez fait {damage} dégats");

        if(_life <= 0)
        {
            Destroy(gameObject);
            Killed?.Invoke();
        }
    }
}