using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AbilityUI : MonoBehaviour
{
    [Tooltip("Texte du nom de l'habileté")]
    [SerializeField] private TMP_Text _nameText;
    [Tooltip("Texte de la description de l'habileté")]
    [SerializeField] private TMP_Text _descriptionText;
    [Tooltip("Icône de l'habileté")]
    [SerializeField] private Image _icon;
    [Tooltip("Bouton de l'habileté")]
    [SerializeField] private Button _selectionButton;

    /// <summary>
    /// Méthode qui met à jour le cadre des habiletés
    /// </summary>
    /// <param name="abilityData">Données de l'habileté</param>
    public void UpdateCardeUI(AbilityData abilityData)
    {
        _nameText.text = abilityData.Name;
        _descriptionText.text = abilityData.Description;
        _icon.sprite = abilityData.Icon;
    }


}
