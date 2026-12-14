using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class TowerManager : MonoBehaviour
{
    [Header("Vies")]
    [Tooltip("Nombre de vies au début de la partie")]
    [SerializeField] private int _startingLives = 3;

    [Header("UI et Particules")]
    [Tooltip("Barre de vie de la tour")]
    [SerializeField] private Slider _healtBar;
    [Tooltip("Tableau de particules de fumée pour indiquer les dégâts")]
    [SerializeField] private GameObject[] _smokeParticle;
    [Tooltip("Explosion de la tour quand elle est détruite")]
    [SerializeField] private GameObject _TowerExplosion;
    [Tooltip("Particule de soin quand la tour est régénérée")]
    [SerializeField] private GameObject _healBurst;

    private int _lives;
    private int _smokeIndex;


    /// <summary>
    /// Déclenché quand le nombre de vies change, avec les vies restantes.
    /// </summary>
    public static event Action<int> LivesChanged;

    public static event Action Died;

    private void OnEnable()
    {
        AbilityManager.AbilityChange += HandleAbilityChange;
    }

    private void OnDisable()
    {
        AbilityManager.AbilityChange -= HandleAbilityChange;
    }

    private void Awake()
    {
        _lives = _startingLives;
        _smokeIndex = _startingLives/4;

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
        
        if(_lives == 3 *_smokeIndex)
        {
            _smokeParticle[0].SetActive(true);
        }
        else if (_lives == 2 * _smokeIndex)
        {
            _smokeParticle[1].SetActive(true);
        }
        if (_lives == _smokeIndex)
        {
            _smokeParticle[2].SetActive(true);
        }
      
        _healtBar.value = _lives;
        LivesChanged?.Invoke(_lives);
        Debug.Log(_lives);

        if (_lives > 0)
        {
            return;
        }

        Died?.Invoke();
        Instantiate(_TowerExplosion, transform.position, Quaternion.identity);
        Destroy(gameObject);
        
    }

    private void HandleAbilityChange(AbilityData p_ability)
    {
        if (p_ability.Type == AbilityType.TowerRegen)
        {
            if (_lives < _startingLives)
            {
                _lives = _startingLives;
            }
            _healtBar.value = _lives;
            LivesChanged?.Invoke(_lives);
            StartCoroutine(HealBurstAnim());
        }
    }

    private IEnumerator HealBurstAnim()
    {
        GameObject healBurstInstance = Instantiate(_healBurst, transform.position, Quaternion.identity);
        yield return new WaitForSeconds(1.5f);
        Destroy(healBurstInstance);
    }
}
