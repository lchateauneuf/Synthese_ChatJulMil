using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileData", menuName = "Enemy/ProjectileData")]
public class ProjectileData : ScriptableObject
{
    [Tooltip("Prefab du projectile")]
    [SerializeField] private ThrownObject _projectile;

    public ThrownObject Projectile => _projectile;
}

