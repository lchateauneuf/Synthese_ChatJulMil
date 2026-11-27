using System.Collections.Generic;
using UnityEngine;

public class AbilityManager : MonoBehaviour
{
    [Header("Amélioration disponible")]
    [Tooltip("Liste des scriptable object proposé au joueur")]
    [SerializeField] private AbilityData[] _abilities;

    [SerializeField] private AbilityUI[] _AbilityUIList;
    [SerializeField] private GameObject _abilityPanel;

    private List<AbilityData> _abilityChoices = new List<AbilityData>();
    public void AbilitySelection()
    {
        _abilityChoices.Clear();

        for (int i = 0; i < 3; i++)
        {
            int index = Random.Range(0, _abilities.Length);

            _abilityChoices.Add(_abilities[index]);

            _AbilityUIList[i].UpdateCardeUI(_abilityChoices[i]);
        }
        
    }

    public void ShowAbilityPanel()
    {
        AbilitySelection();
        _abilityPanel.SetActive(true);
    }
}
