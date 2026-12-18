using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]

public class ThrownObject : MonoBehaviour
{
    // Marge au-delà du bord de l'écran avant la destruction, en unités
    private const float OffScreenMargin = 1f;

    [Header("Paramètre du projectile")]
    [Tooltip("Vitesse de l'objet, en unités par seconde")]
    [SerializeField] private float _speed = 12f;
    [Tooltip("Projectile à tête chercheuse")]
    [SerializeField] private bool _isFollowing;
    [Tooltip("Direction : vers quoi l'objet se dirige")]
    [SerializeField] private Transform _reacheObject;
    [Tooltip("Décalage de rotation pour que le projectile pointe vers sa direction de déplacement")]
    [SerializeField] private float _rotationOffset = 90f;
    [Tooltip("Si vrai, l'objet tourne pour suivre sa direction de déplacement")]
    [SerializeField] private bool _objectRotation = true;
    [Tooltip("Détruit l'objet quand il touche le joueur")]
    [SerializeField] private bool _destroyOnHit = true;
    [SerializeField] private float _damage = 1f;

    [Tooltip("Durée de vie maximale du projectile avant destruction automatique, en secondes")]
    [SerializeField] private float _lifeTime = 10f;

    private Rigidbody2D _rb;
    private float _limitY;
    private Vector2 _direction;
    private bool _hasThrown;
    private bool _hasHitPlayer;


    /// <summary>
    /// Événement déclenché lorsque l'ennemi attaque le joueur. Le paramètre float représente les dégâts infligés par l'ennemi.
    /// </summary>
    public static event Action<float> EnnemyIsAttacking;


    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>(); // Récupère le rigid body du projectile
        _limitY = Camera.main != null ? Camera.main.orthographicSize + OffScreenMargin : 10f; // Inscrit la limite de la caméra
    }

    private void Start()
    {
        Destroy(gameObject, _lifeTime); // Détruit l'objet s'il reste en vit trop longtemps
    }

    /// <summary>
    /// Méthode pour définir l'objet que le projectile doit atteindre. Cela peut être utilisé pour ajuster la cible du projectile en fonction du contexte du jeu.
    /// </summary>
    /// <param name="target">L'objet que le projectile doit atteindre.</param>
    public void SetReacheObject(Transform target)
    {
        _reacheObject = target; // Set le target pour le porjectile
    }
    private void FixedUpdate()
    {
        // Sorti de l'écran par le haut ou par le bas : il ne touchera plus rien
        if (Mathf.Abs(_rb.position.y) > _limitY)
        {
            Destroy(gameObject);
        }

        if (_reacheObject == null)
        {
            return;
        }


        // Projectile à tête chercheuse : la direction est recalculée à chaque frame pour suivre le joueur continuellement
        if (_isFollowing == true) 
        {
            _direction = ((Vector2)_reacheObject.position - _rb.position).normalized;
            _rb.linearVelocity = _direction * _speed;
            _limitY = Camera.main.orthographicSize + OffScreenMargin;
        }

        // Projectile normal : la direction est calculée une seule fois pour se diriger vers la position initiale du joueur lors de son instanciation
        else if (_hasThrown == false)
        {
            _hasThrown = true; // On empechèche le retour dans la condition pour que la direction soit calculée une seule fois
            _direction = ((Vector2)_reacheObject.position - _rb.position).normalized;
            _rb.linearVelocity = _direction * _speed;
            _limitY = Camera.main.orthographicSize + OffScreenMargin;
        }

        // N'applique la rotation que si _objectRotation est activé
        if (_objectRotation == true)
        {
            RotateProjectile();
        }
    }

    /// <summary>
    /// Méthode pour définir les dégâts de l'objet lancé. Cela peut être utilisé pour ajuster la puissance de l'attaque en fonction du contexte du jeu.
    /// </summary>
    /// <param name="damage">Les dégâts à infliger par l'objet lancé.</param>
    public void SetDamage(float damage)
    {
        _damage = damage;
    }

    private void RotateProjectile()
    {
        if (_direction.sqrMagnitude > 0.0001f) // S'assure que la direction n'est pas nulle
        {
            float angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg + _rotationOffset; // Calcul l'angle nécéssaire en radiant et le convertis en degré pour le rigidBody
            _rb.rotation = angle; // Applique la rotation au rigidBody
        }

    }
    /// <summary>
    /// Ajoute une vitesse à celle du laser, juste après sa création.
    /// </summary>
    /// <param name="extraSpeed">Vitesse ajoutée, en unités par seconde.</param>
    public void AddSpeed(float extraSpeed)
    {
        _speed += extraSpeed;
    }

    /// <summary>
    /// Méthode pour détruire l'objet lancé. Cela peut être utilisé pour retirer le projectile du jeu lorsqu'il atteint sa cible ou sort de l'écran.
    /// </summary>
    public void DestroyObject()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_hasHitPlayer) // S'il a déja touché le joueur on sort
        {
            return;
        }

        // Contact du porjectile avec le joueur
        Player player = collision.gameObject.GetComponentInParent<Player>();
        if(player != null)
        {
            // Empêche ce même projectile de toucher le joueur plusieurs fois
            _hasHitPlayer = true;

            EnnemyIsAttacking?.Invoke(_damage);

            // Détruire l eprojectile s'il à l apermission de le faire
            if (_destroyOnHit)
            {
                DestroyObject();
            }

        }
    }
}
