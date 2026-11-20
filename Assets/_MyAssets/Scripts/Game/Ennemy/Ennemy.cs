using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Ennemy : MonoBehaviour
{
    private Rigidbody2D _rb;


    [Header("Déplacement")]
    [Tooltip("Vitesse de descente, en unités par seconde")]
    [SerializeField] private float _speed = 3f;

    [Tooltip("objet que l'ennemy doit atteindre")]
    [SerializeField] private GameObject _finalPosition;

    private bool _reachedTower = false;
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }




    private void FixedUpdate()
    {
        if(_reachedTower == true)
        {
            _rb.linearVelocity = Vector2.zero;
        }
        
        
        Vector2 objectPosition = _finalPosition.transform.position;
        Vector2 direction = (objectPosition - _rb.position).normalized;


        _rb.linearVelocity = direction * _speed;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        _reachedTower = true;
    }
}
