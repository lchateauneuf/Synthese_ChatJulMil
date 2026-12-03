using System;
using System.Collections;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;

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

    [Tooltip("Texte qui affiche le numéro de la vague")]
    [SerializeField] private TMP_Text _waveNumberUI;

    [SerializeField] private int _pointPerWave = 500;

    [SerializeField] private AbilityManager _abilityManager;

    [SerializeField] private GameUI _gameUI;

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

        _waveNumberUI.text = $"Vague {_waveNumber}";
        _gameUI.ShowWaveText(_waveNumberUI);

        while (_isSpawning == true)
        {
            for (int i = 0; i < _EnnemyPerSpawnPoint; i++)
            {
                for (int j = 0; j < _spawnPoints.Length ; j++)
                {
                    //if (_waveNumber < 5)
                    //{
                        _spawnPoints[j].SpawnEnemyTower();
                        _ennemyAlive++;
                    //}
                    //else 
                    //{
                    //    _spawnPoints[j].SpawnEnemyPlayer();
                    //    _ennemyAlive++;
                    //}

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
            yield return new WaitForSeconds(10);
            _abilityManager.HideAbilityPanel();


            _waveNumber++;
            _waveNumberUI.text = $"Vague {_waveNumber}";
            _gameUI.ShowWaveText(_waveNumberUI);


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
