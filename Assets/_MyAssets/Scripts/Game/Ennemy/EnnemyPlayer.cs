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
    [SerializeField] private float _obstacleCheckDistance = 1.1f;
    [SerializeField] private float _obstacleRadius = 0.35f;
    [SerializeField] private LayerMask _obstacleMask;

    private Transform _player;
    private Rigidbody2D _rb;


    private void Start()
    {
        _rb = GetComponentInChildren<Rigidbody2D>();

        Player playercomp = FindAnyObjectByType<Player>();
        if (playercomp != null)
        {
            _player = playercomp.transform;
        }
    }

    private void FixedUpdate()
    {
       if (_player == null) 
       {
           _rb.linearVelocity = Vector2.zero;
           return;
       }

       Vector2 toPlayer = ((Vector2)_player.position - _rb.position).normalized;
        Vector2 moveDir = GetAvoidanceDirection(toPlayer);
        _rb.linearVelocity = moveDir * _speed;
    }

    private Vector2 GetAvoidanceDirection(Vector2 p_desiredDir)
    {
        RaycastHit2D hit = Physics2D.CircleCast(_rb.position, _obstacleRadius, p_desiredDir, _obstacleCheckDistance, _obstacleMask);
        if (hit.collider == null)
        {
            return p_desiredDir;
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

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject == _player)
        {
            EnnemyIsAttacking?.Invoke(_damage);
        }


    }
}
