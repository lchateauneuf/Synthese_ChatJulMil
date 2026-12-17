using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileData", menuName = "Enemy/ProjectileData")] // Crée un menu contextuel pour créer des instances de ProjectileData dans l'éditeur Unity
public class ProjectileData : ScriptableObject
{
    [Tooltip("Prefab du projectile")]
    [SerializeField] private ThrownObject _projectile;
    [Tooltip("L'objet se détruit lorsqu'il touche le joueur")]
    [SerializeField] private bool _destroyOnHit = true;

    /// <summary>
    /// Prefab du projectile associé à cette donnée.
    /// </summary>
    public ThrownObject Projectile => _projectile;

    /// <summary>
    /// Booléen indiquant si le projectile doit se détruire lorsqu'il touche le joueur.
    /// </summary>
    public bool DestroyOnHit => _destroyOnHit;
}

