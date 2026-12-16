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

    /// <summary>
    /// Méthode pour définir les dégâts de l'attaque spéciale. Cela permet de personnaliser les dégâts infligés par l'attaque en fonction des besoins du jeu.
    /// </summary>
    /// <param name="damage">Les dégâts à infliger par l'attaque spéciale.</param>
    public void SetDamage(float damage)
    {
        _damage = damage;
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
