using System;
using UnityEngine;
using UnityEngine.UI;

public class TowerManager : MonoBehaviour
{
    [Header("Vies")]
    [Tooltip("Nombre de vies au début de la partie")]
    [SerializeField] private int _startingLives = 3;

    [SerializeField] private Slider _healtBar;


    private int _lives;


    /// <summary>
    /// Déclenché quand le nombre de vies change, avec les vies restantes.
    /// </summary>
    public static event Action<int> LivesChanged;

    public static event Action Died;

    private void Awake()
    {
        _lives = _startingLives;

        _healtBar.maxValue = _startingLives;
        _healtBar.value = _lives;
    }

    private void Start()
    {
        // Tous les OnEnable de la scène ont eu lieu : le HUD est déjà abonné
        LivesChanged?.Invoke(_lives);
    }

    public void TakeDamage(int p_damage)
    {
        // Déjà détruit : un deuxième coup dans le même pas ne compte pas
        if (_lives <= 0)
        {
            return;
        }

        _lives -= p_damage;
        _healtBar.value = _lives;
        LivesChanged?.Invoke(_lives);
        Debug.Log(_lives);

        if (_lives > 0)
        {
            return;
        }

        Died?.Invoke();
        Destroy(gameObject);
    }
}
