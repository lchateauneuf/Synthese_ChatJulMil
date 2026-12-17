using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "Gardien/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Informations")]
    [SerializeField] private string _enemyName;


    /// <summary>
    /// Nom de l'ennemi associé à cette donnée.
    /// </summary>
    public string EnemyName => _enemyName;

    [Header("Prefab")]
    [SerializeField] private GameObject _enemyPrefab;

    /// <summary>
    /// Prefab de l'ennemi associé à cette donnée.
    /// </summary>
    public GameObject EnemyPrefab => _enemyPrefab;

    [Header("Apparition")]
    [SerializeField] private int _minimumWave;
    
    /// <summary>
    /// Vague minimale à laquelle cet ennemi peut apparaître.
    /// </summary>
    public int MinimumWave => _minimumWave;

    [Header("Chance d'apparition")]
    [SerializeField] private int _spawnChance;

    /// <summary>
    /// Chance d'apparition de cet ennemi.
    /// </summary>
    public int SpawnChance => _spawnChance;

    [Header("Type d'ennemi")]
    [SerializeField] private bool _isBoss;


    /// <summary>
    /// Est-ce que cet ennemi est un boss ?
    /// </summary>
    public bool IsBoss => _isBoss;
}
