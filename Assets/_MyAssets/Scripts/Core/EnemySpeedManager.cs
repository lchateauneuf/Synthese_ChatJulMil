using UnityEngine;

public class EnemySpeedManager : MonoBehaviour
{
    private float _difficultyMultiplier = 1.0f;
    private float _attackMultiplier = 1.0f;
    private float _abilityMultiplier = 1.0f;

    // Propriété publique pour accéder au multiplicateur de difficulté
    public float DifficultyMultiplier => _difficultyMultiplier;
    // Propriété publique pour accéder au multiplicateur d'aptitude
    public float AbilityMultiplier => _abilityMultiplier;

    // Propriété publique pour accéder au temps d'attaque
    public float AttackMultiplier => _attackMultiplier;

    private void OnEnable()
    {
        AbilityManager.AbilityChange += OnAbilityChange;
        EnemyWaveManager.DifficultyChanged += HandleDifficultyChange;
    }

    private void OnDisable()
    {
        AbilityManager.AbilityChange -= OnAbilityChange;
        EnemyWaveManager.DifficultyChanged -= HandleDifficultyChange;
    }

    private void OnAbilityChange(AbilityData p_ability)
    {
        switch (p_ability.Type)
        {
            case AbilityType.EnemySpeed:
                {
                    _abilityMultiplier = Mathf.Max(0.2f, _abilityMultiplier - p_ability.Value);
                    break;
                }
        }
    }

    private void HandleDifficultyChange(float p_augmentationPourcentage)
    {
        _difficultyMultiplier += p_augmentationPourcentage;
        _attackMultiplier += p_augmentationPourcentage;

    }
}

