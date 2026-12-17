using UnityEngine;
using TMPro;
using System.Collections;
using System;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    [Header("Paramètres")]
    [Tooltip("Son de la nouvelle vague")]
    [SerializeField] AudioClip _newWaveSound;
    [Tooltip("Panneau de mort")]
    [SerializeField] GameObject _DeathPanel;

    [Header("Textes")]
    [Tooltip("Texte de d�compte avant l'apparition")]
    [SerializeField] TMP_Text _countDownText;
    [Tooltip("Texte du score")]
    [SerializeField] private TMP_Text _scoreText;
    [Tooltip("Texte du temps de jeu")]
    [SerializeField] private TMP_Text _timeText;
    [Tooltip("Texte de game over")]
    [SerializeField] GameObject _gameOverText;
    [Tooltip("Panneau affichant le but du jeu")]
    [SerializeField] private GameObject _goalPanel;

    private Coroutine _fadeOutCoroutine;
    private const float fadeDuration = 5.0f; // Durée par défaut, à ajuster selon le besoin
    private AudioSource _audioSource;
    private int _countDownStartTime = 3;
    private int _countDownTime = 1;
    private Image _goalImage;


    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>(); // On va chercher l'audioSource
        _goalImage = _goalPanel.GetComponentInChildren<Image>();
    }

    private void Start()
    {
       StartCoroutine(ShowGoalPanel());
    }

    private void Update()
    {
        UpdatePoints(); // On update les points � chaque frame

        // Le temps change � chaque image : on le relit � chaque image
        float elapsed = Time.timeSinceLevelLoad;
        int minutes = (int)(elapsed / 60f);
        int seconds = (int)(elapsed % 60f);
        _timeText.text = $"{minutes:00}:{seconds:00}";

    }

    /// <summary>
    /// Méthode pour afficher le texte de la vague et lancer la coroutine de fondu.
    /// </summary>
    /// <param name="p_waveText">Le texte TMP à afficher et à faire disparaître progressivement.</param>
    public void ShowWaveText(TMP_Text p_waveText)
    {
        if (p_waveText == null) // Sécurité
        {
            return;
        }

        // Jouer le son de nouvelle vague
        _audioSource.PlayOneShot(_newWaveSound);

        // On affiche le texte
        Color color = p_waveText.color;
        color.a = 1f;
        p_waveText.color = color;

        //On fait jouer la dégradation du texte
        if (_fadeOutCoroutine != null)
        {
            StopCoroutine(_fadeOutCoroutine);
        }
        if (fadeDuration > 0f)
        {
            _fadeOutCoroutine = StartCoroutine(FadeOutText(p_waveText));
        }
    }

    /// <summary>
    /// Méthode pour afficher le texte de fin de partie.
    /// </summary>
    public void ShowGameOverText()
    {
        _gameOverText.SetActive(true);
    }

    private IEnumerator FadeOutText(TMP_Text p_waveText)
    {
        float elapsedTime = 0f;
        Color color = p_waveText.color;
        while (elapsedTime < fadeDuration) // Le texte disparait au fur et à mesure de la durée
        {
            elapsedTime += Time.deltaTime;
            color.a = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
            p_waveText.color = color;
            yield return null;
        }

        //Le texte disparait
        color.a = 0f;
        p_waveText.color = color;
        _fadeOutCoroutine = null;
    }

    public IEnumerator DeathCountdown()
    {
        _DeathPanel.gameObject.SetActive(true); //Panneau de mort affiché
        
        // Countdown avant la réapparition du joueur
        for (int i = _countDownStartTime; i > 0; i--)
        {
            _countDownText.text = $"{i.ToString()} sec";

            yield return new WaitForSeconds(_countDownTime);
        }

        _countDownText.text = "Allez";

       yield return new WaitForSeconds(0.2f);

        _DeathPanel.gameObject.SetActive(false); // On désactive le panneau
    }

    private void UpdatePoints()
    {
        int score = GameResults.FinalScore; // Update le score total

        _scoreText.text = $"{score} points"; // Affiche le score
    }

    private IEnumerator ShowGoalPanel()
    {
        _goalPanel.SetActive(true);

        yield return new WaitForSeconds(2f);

        float elapsedTime = 0f;
        Color color = _goalImage.color;
        while (elapsedTime < fadeDuration) // Le texte disparait au fur et à mesure de la durée
        {
            elapsedTime += Time.deltaTime;
            color.a = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
            _goalImage.color = color;
            yield return null;
        }

        //L'image disparait
        _goalPanel.SetActive(false);

    }
}
