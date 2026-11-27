using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    
    [Header("Fin de partie")]
    [Tooltip("Délai avant l'écran de fin, après la mort du joueur, en secondes")]
    [SerializeField] private float _endDelay = 2f;

    private int _score;
    private bool _isGameOver;

    public static GameManager Instance { get; private set; }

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

        // Une classe statique survit au changement de scène
        //GameResults.Record(_score);
        StartCoroutine(LoadEndSceneRoutine());
    }

    private void HandleWaveCompleted(int points)
    {
        if (_isGameOver)
        {
            return;
        }

        _score += points;
        ScoreChanged?.Invoke(_score);
    }

    private IEnumerator LoadEndSceneRoutine()
    {
        // Le temps de voir l'explosion du vaisseau
        yield return new WaitForSeconds(_endDelay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}


