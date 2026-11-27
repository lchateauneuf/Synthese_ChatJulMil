using System;
using System.Collections;
using UnityEngine;

public class EnemyWaveManager : MonoBehaviour
{


    [SerializeField] SpawnManager[] _spawnPoints;

    [SerializeField] private int _EnnemyPerSpawnPoint = 3;

    [SerializeField] private int _numberIncreasePerWave = 2;

    [SerializeField] private float _betweenWaveDelay = 10f;
    [SerializeField] private float _firstEnemyDelay = 3f;
    [Tooltip("Délai minimal entre deux ennemis, en secondes")]
    [SerializeField] private float _minEnemyDelay = 4f;
    [Tooltip("Délai maximal entre deux ennemis, en secondes")]
    [SerializeField] private float _maxEnemyDelay = 7f;

    [SerializeField] private int _pointPerWave = 500;

    [SerializeField] private AbilityManager _abilityManager;

    private int _waveNumber = 1;
    private int _ennemyAlive = 0;
    private bool _isSpawning = true;

    public static event Action<int> WaveCompleted;
    private void OnEnable()
    {
        EnnemyTower.Killed += EnnemyDeath;
        TowerManager.Died += HandleTowerDied;
    }
    private void OnDisable()
    {
        EnnemyTower.Killed -= EnnemyDeath;
        TowerManager.Died -= HandleTowerDied;
    }



    private void Start()
    {
        StartCoroutine(SpawnEnemyCoroutine());
    }

    private IEnumerator SpawnEnemyCoroutine()
    {
        yield return new WaitForSeconds(_firstEnemyDelay);

        while (_isSpawning == true)
        {
            for (int i = 0; i < _EnnemyPerSpawnPoint; i++)
            {
                for (int j = 0; j < _spawnPoints.Length ; j++)
                {
                    _spawnPoints[j].SpawnEnemy();
                    _ennemyAlive++;

                   
                } 

                float delay = UnityEngine.Random.Range(_minEnemyDelay, _maxEnemyDelay);
                yield return new WaitForSeconds(delay);
            }

            while (_ennemyAlive > 0)
            {
                yield return null;
            }

            WaveCompleted?.Invoke(_pointPerWave);
            _abilityManager.ShowAbilityPanel();
            _waveNumber++;
            _EnnemyPerSpawnPoint += _numberIncreasePerWave;
            yield return new WaitForSeconds(_betweenWaveDelay);
        }
    }

    public void EnnemyDeath(int p_points)
    {
        _ennemyAlive--;
    }

    private void HandleTowerDied()
    {
        // La boucle de la coroutine s'arrête à son prochain tour
        _isSpawning = false;
    }
}
