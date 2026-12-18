using System;
using System.Collections;
using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class EnemyWaveManager : MonoBehaviour
{

    [Header("Spawn Points")]
    [Tooltip("assignation de tout les point de spawn de la carte")]
    [SerializeField] SpawnManager[] _spawnPoints;
    [Tooltip("assignation du nombre d'ennemi apparissant par point de spawn")]
    [SerializeField] private int _EnnemyPerSpawnPoint = 3;
    [Tooltip("assignation du nombre d'ennemi augmentant a chaque vague")]
    [SerializeField] private int _numberIncreasePerWave = 2;

    [Header("Gestion du temps")]
    [Tooltip("Temps entre chaque vague d'ennemi")]
    [SerializeField] private float _betweenWaveDelay = 10f;
    [Tooltip("Temps avant l'apparition du premier ennemi")]
    [SerializeField] private float _firstEnemyDelay = 3f;
    [Tooltip("Délai minimal entre deux ennemis, en secondes")]
    [SerializeField] private float _minEnemyDelay = 4f;
    [Tooltip("Délai maximal entre deux ennemis, en secondes")]
    [SerializeField] private float _maxEnemyDelay = 7f;

    [Header("UI et Scripts")]
    [Tooltip("Texte qui affiche le numéro de la vague")]
    [SerializeField] private TMP_Text _waveNumberUI;
    [Tooltip("Texte qui affiche le nombre d'ennemi restant")]
    [SerializeField] private TMP_Text _enemyTextUI;
    [Tooltip("assignation du script AbilityManager")]
    [SerializeField] private AbilityManager _abilityManager;
    [Tooltip("assignation du script GameUI")]
    [SerializeField] private GameUI _gameUI;
    [Tooltip("assignation du système de particule e pluie")]
    [SerializeField] private GameObject _rainParticle;

    [Header("Points et difficulté")]
    [Tooltip("Points accordés à la complétion d'une vague")]
    [SerializeField] private int _pointPerWave = 500;
    [Tooltip("Pourcentage d'augmentation de difficulté appliqué après chaque vague")]
    [SerializeField] private float _difficultyPourcentageAugmentation;

    [Header("Ennemis et Boss")]
    [Tooltip("Liste des données d'ennemis et de boss disponibles")]
    [SerializeField] private List<EnemyData> _enemyDataList;
    [Tooltip("Panneaux UI d'annonce affichés lors de l'arrivée d'un boss")]
    [SerializeField] private GameObject _bossPanelList;

    private int _waveNumber = 1;
    private int _ennemyAlive = 0;
    private bool _isSpawning = true;
    

    /// <summary>
    /// Déclenché lorsqu'une vague est complétée, avec les points accordés et le numéro de la vague.
    /// </summary>
    public static event Action<int, int> WaveCompleted;

    /// <summary>
    /// Déclenché lorsqu'une vague se termine pour appliquer l'augmentation de difficulté.
    /// </summary>
    public static event Action<float> DifficultyChanged;


    private void OnEnable()
    {
        EnnemyTower.Killed += EnnemyDeath;
        EnnemyPlayer.Killed += EnnemyDeath;
        ShootingEnnemy.Killed += EnnemyDeath;
        SummoningEnemy.Killed += EnnemyDeath;
        SummoningEnemy.EnemySummoned += HandleEnemySummoned;
        BossEnnemyPlayer.Killed += EnnemyDeath;
        TowerManager.Died += HandleTowerDied;
    }
    private void OnDisable()
    {
        EnnemyTower.Killed -= EnnemyDeath;
        EnnemyPlayer.Killed -= EnnemyDeath;
        ShootingEnnemy.Killed -= EnnemyDeath;
        SummoningEnemy.Killed -= EnnemyDeath;
        SummoningEnemy.EnemySummoned -= HandleEnemySummoned;
        BossEnnemyPlayer.Killed -= EnnemyDeath;
        TowerManager.Died -= HandleTowerDied;
    }



    private void Start()
    {
        _ennemyAlive = 0;
        StartCoroutine(SpawnEnemyCoroutine());
    }

    private void Update()
    {
        UpdateEnemyNumberText();
    }

    private IEnumerator SpawnEnemyCoroutine()
    {

        yield return new WaitForSeconds(_firstEnemyDelay);
        
        if(_waveNumber >= 3)
        {
            _rainParticle.SetActive(true);
        }

        _waveNumberUI.text = $"Vague {_waveNumber}";
        _gameUI.ShowWaveText(_waveNumberUI);

        

        while (_isSpawning == true)
        {
            // On récupère le joueur pour lui signaler le début et la fin de la vague (pour l'habilité d'invincibilité)
            Player player = FindAnyObjectByType<Player>();
            if (player != null)
            {
                player.OnWaveStarted(); // On signale au joueur que la vague a commencé
            }

            // Fait apparaître les vagues d'ennemis réguliers sur chaque point de spawn
            for (int i = 0; i < _EnnemyPerSpawnPoint; i++)
            {
                for (int j = 0; j < _spawnPoints.Length ; j++)
                {

                    EnemyData enemy = GetRandomEnemyData();

                        _spawnPoints[j].SpawnEnemy(enemy);
                        _ennemyAlive++;

                } 

                float delay = UnityEngine.Random.Range(_minEnemyDelay, _maxEnemyDelay);
                yield return new WaitForSeconds(delay);
            }


            // Vérifie si un boss est prévu pour cette vague
            EnemyData bossData = FindBossData();

            if (bossData != null)
            {

                StartCoroutine(ShowBossPanel());
                

                int randomSpawnPoint = UnityEngine.Random.Range(0, _spawnPoints.Length);

                _spawnPoints[randomSpawnPoint].SpawnEnemy(bossData);
                _ennemyAlive++;

                while (_ennemyAlive > 0)
                {
                    yield return null;
                }
            }

            // Attend que tous les ennemis réguliers de la vague soient éliminés
            while (_ennemyAlive > 0)
            {
                yield return null;
            }

            // La vague est terminée, on peut déclencher l'événement WaveCompleted
            WaveCompleted?.Invoke(_pointPerWave, _waveNumber);

            // La vague est terminée, on peut appeler la méthode OnWaveEnded() du joueur
            if (player != null)
            {
                player.OnWaveEnded();
            }
            

            _abilityManager.ShowAbilityPanel();
            yield return new WaitForSeconds(10);
            _abilityManager.HideAbilityPanel();
            
            
            DifficultyChanged?.Invoke(_difficultyPourcentageAugmentation);

            _waveNumber++;
            _waveNumberUI.text = $"Vague {_waveNumber}";
            _gameUI.ShowWaveText(_waveNumberUI);

            if (_waveNumber >= 3)
            {
                _rainParticle.SetActive(true);
            }

            

            _EnnemyPerSpawnPoint += _numberIncreasePerWave;
            yield return new WaitForSeconds(_betweenWaveDelay);
        }
    }

    /// <summary>
    /// Décrémente le compteur d'ennemis vivants lorsqu'un ennemi est éliminé.
    /// </summary>
    /// <param name="p_points">Points accordés par l'ennemi éliminé.</param>
    public void EnnemyDeath(int p_points)
    {
        _ennemyAlive--;
    }


    private void HandleTowerDied()
    {
        // On récupère le joueur pour lui signaler le début et la fin de la vague (pour l'habilité d'invincibilité)
        Player player = FindAnyObjectByType<Player>();

        player.StopPlayerMovement();
        // La boucle de la coroutine s'arrête à son prochain tour
        _isSpawning = false;

    }

    private EnemyData GetRandomEnemyData()
    {
        List<EnemyData> dataChoices = new List<EnemyData>();
        int totalChances = 0;

        // Filtre les ennemis réguliers éligibles pour la vague actuelle
        foreach (EnemyData enemyData in _enemyDataList)
        {
            if(_waveNumber < enemyData.MinimumWave)
            {
                continue;
            }
            else if (enemyData.IsBoss == true)
            {
                continue;
            }

            dataChoices.Add(enemyData);
            totalChances += enemyData.SpawnChance;
        }

        int randomChance = UnityEngine.Random.Range(0, totalChances);

        foreach (EnemyData enemyData in dataChoices)
        {
            randomChance -= enemyData.SpawnChance;

            if(randomChance < 0)
            {
                return enemyData;
            }
        }

        return null;
    }

    private EnemyData FindBossData()
    {
        foreach(EnemyData enemyData in _enemyDataList)
        {
            if(enemyData.IsBoss == true && enemyData.MinimumWave == _waveNumber)
            {
                return enemyData;
            }
            
        }

        return null;
    }


    private void HandleEnemySummoned(int p_number)
    {
        _ennemyAlive += p_number;
    }

    private void UpdateEnemyNumberText()
    {
        _enemyTextUI.text = $"{_ennemyAlive} restant";
    }

    private IEnumerator ShowBossPanel()
    {
       
        _bossPanelList.SetActive(true);
        yield return new WaitForSecondsRealtime(4f);
        _bossPanelList.SetActive(false);
       
    }
}
