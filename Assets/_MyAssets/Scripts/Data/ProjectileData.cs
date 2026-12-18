using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileData", menuName = "Enemy/ProjectileData")] // Crée un menu contextuel pour créer des instances de ProjectileData dans l'éditeur Unity
public class ProjectileData : ScriptableObject
{
    [Tooltip("Prefab du projectile")]
    [SerializeField] private ThrownObject _projectile;


    /// <summary>
    /// Prefab du projectile associé à cette donnée.
    /// </summary>
    public ThrownObject Projectile => _projectile;
}

