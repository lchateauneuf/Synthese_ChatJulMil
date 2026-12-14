using UnityEngine;

[CreateAssetMenu(fileName = "NewAbilityData", menuName = "Gardien/Ability Data")]
public class AbilityData : ScriptableObject
{
    [Header("Informations")]
    [Tooltip("Nom de l'amélioration")]
    [SerializeField] private string _name;
    public string Name => _name;


    [Tooltip("Description affichée dans le menu de sélection")]
    [TextArea]
    [SerializeField] private string _description;
    public string Description => _description;


    [Tooltip("Icône représentant l'amélioration")]
    [SerializeField] private Sprite _icon;
    public Sprite Icon => _icon;

     
    [Header("Effet")]
    [Tooltip("Type d'amélioration")]
    [SerializeField] private AbilityType _abilityType;
    public AbilityType Type => _abilityType;


    [Tooltip("Valeur de l'amélioration")]
    [SerializeField] private float _value;
    public float Value => _value;
}


/// <summary>
/// Types d'améliorations disponibles.
/// </summary>
public enum AbilityType
{
    PlayerSpeed,
    PlayerDamage,
    EnemySpeed,
    PlayerHealth,
    TowerRegen,
    PlayerInvincible
}