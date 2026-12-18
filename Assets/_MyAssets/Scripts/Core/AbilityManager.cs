using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class AbilityManager : MonoBehaviour
{
    [Header("Amélioration disponible")]
    [Tooltip("Liste des scriptable object proposé au joueur")]
    [SerializeField] private AbilityData[] _abilities;
    
    [Header("Menu d'habilités")]
    [Tooltip("List d'habilités")]
    [SerializeField] private AbilityUI[] _AbilityUIList;
    [Tooltip("Paneaux des habilité")]
    [SerializeField] private GameObject _abilityPanel;
    [Tooltip("Première habilité séléctionner")]
    [SerializeField] private GameObject _firstSelectedObject;
    [Tooltip("Prefab de l'habilité")]
    [SerializeField] private GameObject _abilityEffectPrefab;

    [Header("composante du joueur")]
    [Tooltip("Transform du player")]
    [SerializeField] private Transform _player;
    

    [Header("Sons")]
    [SerializeField] private AudioClip _upgradeSound;

    private AudioSource _audioSource;
    private Player _playerScript;

    // Liste des abilité
    private List<AbilityData> _abilityChoices = new List<AbilityData>();
    private readonly List<AbilityData> _acquiredAbilities = new List<AbilityData>();

    //Liste en lecture seule des capacités acquises par le joueur, accessible depuis d'autres scripts.
    public IReadOnlyList<AbilityData> AcquiredAbilities => _acquiredAbilities;

    /// <summary>
    /// Événement déclenché lorsqu'une capacité est sélectionnée, avec la capacité choisie en paramètre.
    /// </summary>
    public static event Action<AbilityData> AbilityChange;



    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }


    /// <summary>
    /// Méthode pour séléctionner l'habilité
    /// </summary>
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


    /// <summary>
    /// Méthode pour montrer la séléction des habilités
    /// </summary>
    public void ShowAbilityPanel()
    {
        AbilitySelection();
        _abilityPanel.SetActive(true); // Affiche le panneau d'amélioration

        if (_playerScript != null)
        {
            _playerScript.StopPlayerMovement();
        }

        
        EventSystem.current.SetSelectedGameObject(_firstSelectedObject);
        

    }

    /// <summary>
    /// Méthode pour selctionner l'habilité
    /// </summary>
    /// <param name="p_cardIndex">Habilité en question</param>
    public void SelectedAbility(int p_cardIndex)
    {
        
        AbilityData selectedAbility = _abilityChoices[p_cardIndex]; // Récupère la capacité sélectionnée à partir de la liste des choix

        _acquiredAbilities.Add(selectedAbility); // Ajoute la capacité sélectionnée à la liste des capacités acquises

        // Déclenche l'événement AbilityChange pour notifier les autres scripts de la sélection de la capacité
        AbilityChange?.Invoke(selectedAbility);

        // Effet sonore d'amélioration
        _audioSource.PlayOneShot(_upgradeSound);

        HideAbilityPanel(); // Masque le panneau d'amélioration après la sélection
        

        Instantiate(_abilityEffectPrefab, _player.position, Quaternion.identity, _player); // Instancie l'effet visuel d'amélioration à la position du joueur
    }

    /// <summary>
    /// Méthode pour désactiver le paneaux des habilité
    /// </summary>
    public void HideAbilityPanel()
    {
        _abilityPanel.SetActive(false);
        

        if( _playerScript != null )
        {
           _playerScript.StartPlayerMovement();
        }
    }

    /// <summary>
    /// méthode pour mettre a jour les parametre du joueur
    /// </summary>
    /// <param name="p_player">Transform du player</param>
    public void SetPlayer(Transform p_player)
    {
        _player = p_player;
        _playerScript = p_player.GetComponent<Player>();

        if(_abilityPanel.activeSelf && _playerScript != null)
        {
            _playerScript.StopPlayerMovement();
        }
    }

}
