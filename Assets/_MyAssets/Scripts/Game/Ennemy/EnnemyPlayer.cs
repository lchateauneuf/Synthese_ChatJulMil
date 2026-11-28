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

    [SerializeField] public float _damage = 1f;

    private GameObject _player;
    private Rigidbody2D _rb;

    private bool _isAttacking;

    private void Start()
    {
        _player = FindAnyObjectByType<Player>().gameObject;
        _rb = GetComponentInChildren<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        
        Vector2 playerPosition = _player.transform.position;
        Vector2 direction = (playerPosition - _rb.position).normalized;

        _rb.linearVelocity = direction * _speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject == _player)
        {
            EnnemyIsAttacking?.Invoke(_damage);
        }


    }
}
