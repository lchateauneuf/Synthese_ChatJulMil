using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;
using Unity.VisualScripting;


public class GameManager : MonoBehaviour
{
    
    [Header("Fin de partie")]
    [Tooltip("Délai avant l'écran de fin, après la mort du joueur, en secondes")]
    [SerializeField] private float _endDelay = 2f;


    [Header("Réapparition du joueur")]
    [Tooltip("Prefab du player")]
    [SerializeField] private GameObject _playerPrefab;
    [Tooltip("La position que le player apparait")]
    [SerializeField] private Vector2 _spawnPosition = new Vector2(0, -2);
    [Tooltip("Temps avant que le player apparait")]
    [SerializeField] private float _reviveTime = 3f;

    [Tooltip("Main camera de la scène")]
    [SerializeField] private CinemachineCamera _camera;

    [Header("Gestion des capacités")]
    [Tooltip("Script de l'AbilityManager.cs")]
    [SerializeField] private AbilityManager _abilityManager;

    [Header("Sons")]
    [Tooltip("Son joué à la fin de la partie")]
    [SerializeField] private AudioClip _gameOverSound;
    [Tooltip("Vague réussie")]
    [SerializeField] private AudioClip _waveCompletedSound;
    [Tooltip("Son joué lors de la apparition du joueur")]
    [SerializeField] private AudioClip _playerSpawnSound;


    private GameInput _gameInput;
    private EnemyWaveManager _enemyWaveManager;
    private Player _currentPlayer;
    private bool _isWaitingForRespawn;
    private int _score;
    private bool _isGameOver;
    private int _totalWave = 1;
    private int _playerDeath;
    private AudioSource _audioSource;
    [SerializeField] private GameUI _gameUI;
    

    /// <summary>
    /// Instance unique du GameManager, accessible depuis n'importe quel script.
    /// </summary>
    public static GameManager Instance { get; private set; }

    /// <summary>
    /// Transform du joueur actuel, accessible depuis n'importe quel script.
    /// </summary>
    public Transform PlayerTransform => _currentPlayer.transform;
  
    private void Awake()
    {
        // Un gestionnaire par partie : il n'a pas à survivre à sa scène
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        _audioSource = GetComponent<AudioSource>();
    }

    // Fait apparaitre le player
    private void Start()
    {
        _score = 0;
        SpawnPlayer();
        
    }

    private void OnEnable()
    {

        EnnemyTower.Killed += HandleEnemyKilled;
        EnnemyPlayer.Killed += HandleEnemyKilled;
        ShootingEnnemy.Killed += HandleEnemyKilled;
        EnemyWaveManager.WaveCompleted += HandleWaveCompleted;
        TowerManager.Died += HandleTowerDied;

    }

    private void OnDisable()
    {
        EnnemyTower.Killed -= HandleEnemyKilled;
        EnnemyPlayer.Killed -= HandleEnemyKilled;
        ShootingEnnemy.Killed -= HandleEnemyKilled;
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

    //Méthode pour mettre a jour le nombre d'ennemies tuer
    private void HandleEnemyKilled(int points)
    {
        // Après la mort du joueur, les lasers encore en vol ne comptent plus
        if (_isGameOver)
        {
            return;
        }
        
        _score += points;
        GameResults.Record(_score, _totalWave);
    }

    //Méthode pour gerer si la tour se fait détruire
    private void HandleTowerDied()
    {
        // si la tour est détruite la partie fini
        _isGameOver = true;

        
        if (_gameUI != null)
        {
            _gameUI.ShowGameOverText();
        }

        // Utiliser la méthode Record pour enregistrer le score final et la vague finale
        GameResults.Record(_score, _totalWave);

        // Jouer le son de fin de partie
        _audioSource.PlayOneShot(_gameOverSound);

        // Une classe statique survit au changement de scène
        //GameResults.Record(_score);
        StartCoroutine(LoadEndSceneRoutine());

        _playerDeath = 0;
    }


    // ajoute des points a la fin d'une vague
    private void HandleWaveCompleted(int points, int waveNumber)
    {
        if (_isGameOver)
        {

            return;
        }

        _totalWave = waveNumber;
        _score += points;
       

        GameResults.Record(_score, _totalWave);
        // Jouer le son de vague réussie
        _audioSource.PlayOneShot(_waveCompletedSound);
    }


    // Coroutine pour changer de scène
    private IEnumerator LoadEndSceneRoutine()
    {

        // Le temps de voir l'explosion de la tour
        yield return new WaitForSeconds(_endDelay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    // méthode pour faire apparaitre le player avec tous ses habiletés et prend la position du joueur pour la renvoyer au ennemies
    private void SpawnPlayer()
    {
        if(_playerDeath == 0)
        {
            _score = 0;
            GameResults.Record(_score, _totalWave);
        }

        _playerDeath++;

        // Instancier le joueur à la position de spawn
        GameObject playerObject = Instantiate(_playerPrefab, _spawnPosition, Quaternion.identity);
        _currentPlayer = playerObject.GetComponent<Player>();

        // S'abonner à l'événement de mort du joueur
        _currentPlayer.PlayerDiedAction += HandlePlayerDeath;

        // Mettre à jour la caméra pour suivre le joueur
        _camera.Follow = _currentPlayer.transform;

        // Mettre à jour le gestionnaire de capacités pour le joueur actuel
        _abilityManager.SetPlayer(_currentPlayer.transform);

        foreach (AbilityData ability in _abilityManager.AcquiredAbilities) // Appliquer les capacités acquises au joueur
        {
            if (ability.Type != AbilityType.PlayerInvincible) 
            {
            _currentPlayer.ApplyAbility(ability);


            }

        }

        foreach (ShootingEnnemy enemy in FindObjectsByType<ShootingEnnemy>(FindObjectsSortMode.None)) // Appliquer la cible du joueur à tous les ennemis existants
        {
            enemy.SetTarget(_currentPlayer.transform);
        }

        foreach (EnnemyPlayer enemy in FindObjectsByType<EnnemyPlayer>(FindObjectsSortMode.None)) // Appliquer la cible du joueur à tous les ennemis existants
        {
            enemy.SetTarget(_currentPlayer.transform);
        }

        foreach (BossEnnemyPlayer enemy in FindObjectsByType<BossEnnemyPlayer>(FindObjectsSortMode.None)) // Appliquer la cible du joueur à toutes les tours ennemies existantes
        {
            enemy.SetTarget(_currentPlayer.transform);
        }

        // Jouer le son de spawn du joueur
        _audioSource.PlayOneShot(_playerSpawnSound);

    }


    //Méthode pour gerer la mort du joueur
    private void HandlePlayerDeath(Player player)
    {
        if (_isWaitingForRespawn == true)
        {
            return;
        }

        _isWaitingForRespawn = true;

       
        StartCoroutine(_gameUI.DeathCountdown()); // commence la coroutine qui fait un décompte de la mort du joueur

        StartCoroutine(RespawnPlayerCoroutine()); // fait réaparaitre le joueur

    }

    // coroutine pour faire réaparaitre le player
    private IEnumerator RespawnPlayerCoroutine()
    {
        
        Destroy(_currentPlayer.gameObject);

        yield return new WaitForSeconds(_reviveTime);

        SpawnPlayer();

        _isWaitingForRespawn = false;

    }

   
}


