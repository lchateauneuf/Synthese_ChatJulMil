using UnityEngine;
using System;

public class SpecialAttackHitbox : MonoBehaviour
{
    [SerializeField] private float _fallBackDamage = 10f;
    [SerializeField] private bool _hitOncePerSpawn = true;

    private bool _hasHit = false;
    private float _damage;

    public static event Action<float> EnnemyIsAttacking;

    private void Awake()
    {
        _damage = _fallBackDamage;
    }

    public void DestroySelf()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(_hitOncePerSpawn && _hasHit) return;

        if(collision.TryGetComponent<Player>(out _))
        {
            _hasHit = true;
            EnnemyIsAttacking?.Invoke(_damage);
        }
    }

}
