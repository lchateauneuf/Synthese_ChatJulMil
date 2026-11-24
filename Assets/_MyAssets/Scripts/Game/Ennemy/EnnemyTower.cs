using System;
using System.Collections;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class EnnemyTower : MonoBehaviour
{
    private Rigidbody2D _rb;


    [Header("Déplacement")]
    [Tooltip("Vitesse de descente, en unités par seconde")]
    [SerializeField] private float _speed = 3f;
    [Tooltip("objet que l'ennemy doit atteindre")]
    [SerializeField] private GameObject _reacheObject;


    [Header("Dégats")]
    [SerializeField] private int _damage = 1;
    [SerializeField] private float _attackTime = 2f;



    private bool _asReachedObject = false;
    private bool _isAttacking = false;



    /// <summary>
    /// Déclenché quand un laser du joueur détruit un ennemi, avec ses points.
    /// </summary>
    public static event Action Killed;



    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }


    private void FixedUpdate()
    {
        if(_asReachedObject == true)
        {
            _rb.linearVelocity = Vector2.zero;

            return;
        }
        
        
        Vector2 objectPosition = _reacheObject.transform.position;
        Vector2 direction = (objectPosition - _rb.position).normalized;


        _rb.linearVelocity = direction * _speed;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<TowerManager>(out TowerManager tower) && _isAttacking == false)
        {
            _asReachedObject = true;
            _isAttacking = true;
            _rb.linearVelocity = Vector2.zero;
            StartCoroutine(AttackObjectSpeed(tower));
        }
        else if(collision.TryGetComponent<Player>(out _))
        {
            Destroy(gameObject);
            Killed?.Invoke();
        }
        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject == _reacheObject)
        {
            _asReachedObject = false;
           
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

}
