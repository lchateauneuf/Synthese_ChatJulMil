using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;
using UnityEngine.SocialPlatforms.Impl;

public class GameManager : MonoBehaviour
{
    
    [Header("Fin de partie")]
    [Tooltip("Délai avant l'écran de fin, après la mort du joueur, en secondes")]
    [SerializeField] private float _endDelay = 2f;


    [Header("Réapparition du joueur")]
    [SerializeField] private GameObject _playerPrefab;
    [SerializeField] private Vector2 _spawnPosition = new Vector2(0, -2);
    [SerializeField] private float _reviveTime = 3f;

    [SerializeField] private CinemachineCamera _camera;

    [Header("Gestion des capacités")]
    [SerializeField] private AbilityManager _abilityManager;

    private EnemyWaveManager _enemyWaveManager;
    private Player _currentPlayer;
    private bool _isWaitingForRespawn;
    private int _score;
    private bool _isGameOver;
    private int _totalWave;

    /// <summary>
    /// Instance unique du GameManager, accessible depuis n'importe quel script.
    /// </summary>
    public static GameManager Instance { get; private set; }

    /// <summary>
    /// Transform du joueur actuel, accessible depuis n'importe quel script.
    /// </summary>
    public Transform PlayerTransform => _currentPlayer.transform;


    /// <summary>
    /// Déclenché quand le pointage change, avec le nouveau pointage.
    /// </summary>
    public static event Action<int> ScoreChanged;


  
    private void Awake()
    {
        // Un gestionnaire par partie : il n'a pas à survivre à sa scène
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        SpawnPlayer();
    }

    private void OnEnable()
    {

        EnnemyTower.Killed += HandleEnemyKilled;
        EnemyWaveManager.WaveCompleted += HandleWaveCompleted;
        TowerManager.Died += HandleTowerDied;

    }

    private void OnDisable()
    {
        EnnemyTower.Killed -= HandleEnemyKilled;
        EnemyWaveManager.WaveCompleted -= HandleWaveCompleted;
        TowerManager.Died -= HandleTowerDied;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void HandleEnemyKilled(int points)
    {
        // Après la mort du joueur, les lasers encore en vol ne comptent plus
        if (_isGameOver)
        {
            return;
        }
        
        _score += points;
        ScoreChanged?.Invoke(_score);
    }

    private void HandleTowerDied()
    {
        _isGameOver = true;


        // Utiliser la méthode Record pour enregistrer le score final et la vague finale
        GameResults.Record(_score, _totalWave);

        // Une classe statique survit au changement de scène
        //GameResults.Record(_score);
        StartCoroutine(LoadEndSceneRoutine());
    }

    private void HandleWaveCompleted(int points, int waveNumber)
    {
        if (_isGameOver)
        {

            return;
        }

        _totalWave = waveNumber;
        _score += points;
        ScoreChanged?.Invoke(_score);
    }

    private IEnumerator LoadEndSceneRoutine()
    {
        // Le temps de voir l'explosion du vaisseau
        yield return new WaitForSeconds(_endDelay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    private void SpawnPlayer()
    {
        // Instancier le joueur à la position de spawn
        GameObject playerObject = Instantiate(_playerPrefab, _spawnPosition, Quaternion.identity);
        _currentPlayer = playerObject.GetComponent<Player>();

        // S'abonner à l'événement de mort du joueur
        _currentPlayer.PlayerDiedAction += HandlePlayerDeath;

        // Mettre à jour la caméra pour suivre le joueur
        _camera.Follow = _currentPlayer.transform;

        // Mettre à jour le gestionnaire de capacités pour le joueur actuel
        _abilityManager.SetPlayer(_currentPlayer.transform);

        foreach (ShootingEnnemy enemy in FindObjectsByType<ShootingEnnemy>(FindObjectsSortMode.None))
        {
            enemy.SetTarget(_currentPlayer.transform);
        }

    }

    private void HandlePlayerDeath(Player player)
    {
        if (_isWaitingForRespawn == true)
        {
            return;
        }

        _isWaitingForRespawn = true;

        StartCoroutine(RespawnPlayerCoroutine());

    }

    private IEnumerator RespawnPlayerCoroutine()
    {
        
        yield return new WaitForSeconds(_reviveTime);

        Destroy(_currentPlayer.gameObject);

        SpawnPlayer();

        _isWaitingForRespawn = false;

    }
}


