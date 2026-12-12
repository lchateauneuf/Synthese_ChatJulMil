using System;
using System.Collections.Generic;
using UnityEngine;

public class AbilityManager : MonoBehaviour
{
    [Header("Amélioration disponible")]
    [Tooltip("Liste des scriptable object proposé au joueur")]
    [SerializeField] private AbilityData[] _abilities;

    [SerializeField] private AbilityUI[] _AbilityUIList;
    [SerializeField] private GameObject _abilityPanel;

    [SerializeField] private Transform _player;
    [SerializeField] private GameObject _abilityEffectPrefab;

    [Header("Sons")]
    [SerializeField] private AudioClip _upgradeSound;

    private AudioSource _audioSource;
    private List<AbilityData> _abilityChoices = new List<AbilityData>();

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
        _abilityPanel.SetActive(true);
    }

    public void SelectedAbility(int p_cardIndex)
    {
        AbilityData selectedAbility = _abilityChoices[p_cardIndex];
        
        AbilityChange?.Invoke(selectedAbility);

        // Effet sonore d'amélioration
        _audioSource.PlayOneShot(_upgradeSound);

        _abilityPanel.SetActive(false);

        Instantiate(_abilityEffectPrefab, _player.position, Quaternion.identity, _player);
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
