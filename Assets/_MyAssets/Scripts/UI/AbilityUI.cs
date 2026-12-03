using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AbilityUI : MonoBehaviour
{
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _descriptionText;
    [SerializeField] private Image _icon;
    [SerializeField] private Button _selectionButton;

    public void UpdateCardeUI(AbilityData abilityData)
    {
        _nameText.text = abilityData.Name;
        _descriptionText.text = abilityData.Description;
        _icon.sprite = abilityData.Icon;
    }


}
