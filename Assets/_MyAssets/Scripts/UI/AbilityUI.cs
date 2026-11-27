using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AbilityUI : MonoBehaviour
{
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _descriptionText;
    [SerializeField] private Image _icon;

    public void UpdateCardeUI(AbilityData abilityData)
    {
        _nameText.text = abilityData.name;
        _descriptionText.text = abilityData.Description;
        _icon.sprite = abilityData.Icon;
    }
}
