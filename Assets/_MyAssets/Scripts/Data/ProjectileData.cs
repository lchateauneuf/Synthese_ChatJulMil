using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileData", menuName = "Enemy/ProjectileData")]
public class ProjectileData : ScriptableObject
{
    [Tooltip("Prefab du projectile")]
    [SerializeField] private ThrownObject _projectile;
    [Tooltip("L'objet se détruit lorsqu'il touche le joueur")]
    [SerializeField] private bool _destroyOnHit = true;
    public ThrownObject Projectile => _projectile;
    public bool DestroyOnHit => _destroyOnHit;
}

