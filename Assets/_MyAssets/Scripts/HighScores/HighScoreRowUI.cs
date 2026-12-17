using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class HighScoreRowUI : MonoBehaviour
{
    [Header("Textes")]
    [Tooltip("Texte du rang")]
    [SerializeField] private TMP_Text _rankText;
    [Tooltip("Texte du nom")]
    [SerializeField] private TMP_Text _nameText;
    [Tooltip("Texte de la vague")]
    [SerializeField] private TMP_Text _waveText;
    [Tooltip("Texte du pointage")]
    [SerializeField] private TMP_Text _scoreText;

    [Header("Podium")]
    [Tooltip("Fond de la ligne")]
    [SerializeField] private Image _background;
    [Tooltip("Fond de la ligne pour le 1er rang")]
    [SerializeField] private Sprite _firstPlaceBackground;
    [Tooltip("Fond de la ligne pour le 2e rang")]
    [SerializeField] private Sprite _secondPlaceBackground;
    [Tooltip("Fond de la ligne pour le 3e rang")]
    [SerializeField] private Sprite _thirdPlaceBackground;
    [Tooltip("Fond de la ligne pour les autres rangs")]
    [SerializeField] private Sprite _otherPlaceBackground;


    /// <summary>
    /// Remplit la ligne.
    /// </summary>
    /// <param name="rank">Rang, à partir de 1.</param>
    /// <param name="playerName">Nom du joueur.</param>
    /// <param name="score">Pointage.</param>
    /// <param name="wave">Vague.</param>
    public void SetValues(int rank, string playerName, int score, int wave)
    {
        if (rank == 1)
        {
            _rankText.text = "1er";
            _background.sprite = _firstPlaceBackground;
        }
        else if (rank == 2)
        {
            _rankText.text = "2e";
            _background.sprite = _secondPlaceBackground;
        }
        else if (rank == 3)
        {
            _rankText.text = "3e";
            _background.sprite = _thirdPlaceBackground;
        }
        else if (rank > 3)
        {
            _rankText.text = $"{rank}e";
            _background.sprite = _otherPlaceBackground;
        }
        _nameText.text = playerName;
        _scoreText.text = $"{score} points";
        _waveText.text = $"{wave}e vagues";
    }
}
