using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class AbilityManager : MonoBehaviour
{
    [Header("Amélioration disponible")]
    [Tooltip("Liste des scriptable object proposé au joueur")]
    [SerializeField] private AbilityData[] _abilities;

    [SerializeField] private AbilityUI[] _AbilityUIList;
    [SerializeField] private GameObject _abilityPanel;
    [SerializeField] private GameObject _firstSelectedObject;

    [SerializeField] private Transform _player;
    [SerializeField] private GameObject _abilityEffectPrefab;

    [Header("Sons")]
    [SerializeField] private AudioClip _upgradeSound;

    private AudioSource _audioSource;
    private List<AbilityData> _abilityChoices = new List<AbilityData>();
    private readonly List<AbilityData> _acquiredAbilities = new List<AbilityData>();

    //Liste en lecture seule des capacités acquises par le joueur, accessible depuis d'autres scripts.
    public IReadOnlyList<AbilityData> AcquiredAbilities => _acquiredAbilities;

    /// <summary>
    /// Événement déclenché lorsqu'une capacité est sélectionnée, avec la capacité choisie en paramètre.
    /// </summary>
    public static event Action<AbilityData> AbilityChange;

    public void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    public void AbilitySelection()
    {
        _abilityChoices.Clear();

        for (int i = 0; i < 3; i++)
        {
            int index = UnityEngine.Random.Range(0, _abilities.Length);

            _abilityChoices.Add(_abilities[index]);

            _AbilityUIList[i].UpdateCardeUI(_abilityChoices[i]);
        }
        
    }

    public void ShowAbilityPanel()
    {
        AbilitySelection();
        _abilityPanel.SetActive(true); // Affiche le panneau d'amélioration
        EventSystem.current.SetSelectedGameObject(_firstSelectedObject);

    }

    public void SelectedAbility(int p_cardIndex)
    {
        
        AbilityData selectedAbility = _abilityChoices[p_cardIndex]; // Récupère la capacité sélectionnée à partir de la liste des choix

        _acquiredAbilities.Add(selectedAbility); // Ajoute la capacité sélectionnée à la liste des capacités acquises

        // Déclenche l'événement AbilityChange pour notifier les autres scripts de la sélection de la capacité
        AbilityChange?.Invoke(selectedAbility);

        // Effet sonore d'amélioration
        _audioSource.PlayOneShot(_upgradeSound);

        _abilityPanel.SetActive(false); // Masque le panneau d'amélioration après la sélection

        Instantiate(_abilityEffectPrefab, _player.position, Quaternion.identity, _player); // Instancie l'effet visuel d'amélioration à la position du joueur
    }

    public void HideAbilityPanel()
    {
        _abilityPanel.SetActive(false);
    }

    public void SetPlayer(Transform p_player)
    {
        _player = p_player;
    }

}
