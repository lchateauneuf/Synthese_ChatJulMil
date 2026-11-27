using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;
using Unity.Mathematics;

public class EnnemyPlayer : MonoBehaviour
{
    /// <summary>
    /// Événement déclenché lorsque l'ennemi attaque le joueur. Le paramètre float représente les dégâts infligés par l'ennemi.
    /// </summary>
    public static event System.Action<float> EnnemyIsAttacking;

    [SerializeField] private float _speed = 3f;
    [SerializeField] private float _damage = 1f;
    [SerializeField] private float _repathInterval = 0.15f;

    private GameObject _player;
    private Rigidbody2D _rb;
    private NavMeshAgent _agent;
    private float _repathTimer;

    private void Start()
    {
        Player playerComp = FindAnyObjectByType<Player>();
        if (playerComp != null)
        {
            _player = playerComp.gameObject;
        }

        if (_rb != null)
        {
            _agent.nextPosition = _rb.position;
        }

    }

    private void Awake()
    {
        _rb = GetComponentInChildren<Rigidbody2D>();
        _agent = GetComponent<NavMeshAgent>();

        _agent.updateUpAxis = false;
        _agent.updateRotation = false;
        _agent.updatePosition = false;
        _agent.speed = _speed;
    }

    private void FixedUpdate()
    {
        if (_player == null || _rb == null || !_agent.isOnNavMesh)
        {
            return;
        }

        _repathTimer -= Time.fixedDeltaTime;
        if(_repathTimer <= 0f)
        {
            _repathTimer = _repathInterval;
            _agent.SetDestination(_player.transform.position);
        }

        _agent.nextPosition = _rb.position;

        Vector2 desiredVelocity = _agent.desiredVelocity;
        if (desiredVelocity.sqrMagnitude > 0.001f)
        {
            _rb.linearVelocity = desiredVelocity.normalized * _speed;
        }
        else
        {
            _rb.linearVelocity = Vector2.zero;
        }

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject == _player)
        {
            EnnemyIsAttacking?.Invoke(_damage);
        }


    }
}
