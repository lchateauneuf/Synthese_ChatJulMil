using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "Gardien/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Informations")]
    [SerializeField] private string _enemyName;
    
    public string EnemyName => _enemyName;

    [SerializeField] private GameObject _enemyPrefab;

    public GameObject EnemyPrefab => _enemyPrefab;

    [Header("Apparition")]
    [SerializeField] private int _minimumWave;

    public int MinimumWave => _minimumWave;

    [SerializeField] private int _spawnChance;

    public int SpawnChance => _spawnChance;

    [Header("Type d'ennemi")]
    [SerializeField] private bool _isBoss;
    [SerializeField] private int _numberOfEnemiesToSpawn;


    public bool IsBoss => _isBoss;
}
