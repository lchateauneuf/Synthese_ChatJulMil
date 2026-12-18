using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Unity.Cinemachine;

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
    private CinemachineImpulseSource _impulseSource;

    /// <summary>
    /// Déclenché quand le nombre de vies change, avec les vies restantes.
    /// </summary>
    public static event Action<int> LivesChanged;

    /// <summary>
    /// Déclancher quand la tour est détruite
    /// </summary>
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
        // Divise les vies en quatre paliers pour activer progressivement la fumée
        _smokeIndex = _startingLives/4;

        _healtBar.maxValue = _startingLives;
        _healtBar.value = _lives;
        _impulseSource = GetComponentInChildren<CinemachineImpulseSource>();
    }

    private void Start()
    {
        // Tous les OnEnable de la scène ont eu lieu : le HUD est déjà abonné
        LivesChanged?.Invoke(_lives);
    }

    /// <summary>
    /// Applique des dégâts à la tour, met à jour l'interface et la fumée, puis gère sa destruction si ses vies tombent à zéro.
    /// </summary>
    /// <param name="p_damage">Quantité de dégâts infligés à la tour.</param>
    public void TakeDamage(int p_damage)
    {
        // Déjà détruit : un deuxième coup dans le même pas ne compte pas
        if (_lives <= 0)
        {
            return;
        }

        _lives -= p_damage;
        // Active les couches de fumée selon les seuils de vie restants
        if (_lives <= (3 * _smokeIndex))
        {
            _smokeParticle[0].SetActive(true);
        }
        if (_lives <= (2 * _smokeIndex))
        {
            _smokeParticle[1].SetActive(true);
        }
        if (_lives <= _smokeIndex)
        {
            _smokeParticle[2].SetActive(true);
        }
      
        _healtBar.value = _lives;
        _impulseSource.GenerateImpulse(); // Fait vibrer la caméra quand elle prend des dégats
        LivesChanged?.Invoke(_lives);

        if (_lives > 0)
        {
            return;
        }

        Died?.Invoke();
        Instantiate(_TowerExplosion, transform.position, Quaternion.identity);
        Destroy(gameObject);
        
    }

    //Si la vie change dans les habilité choisi la tour change son nombre de vie restant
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

    // Coroutine qui fait jouer l'animation de l'augmentation de vie de la tour
    private IEnumerator HealBurstAnim()
    {
        GameObject healBurstInstance = Instantiate(_healBurst, transform.position, Quaternion.identity);
        yield return new WaitForSeconds(1.5f);
        Destroy(healBurstInstance);
    }

    public void DestroyTower()
    {
        TakeDamage(_lives);
    }

}
