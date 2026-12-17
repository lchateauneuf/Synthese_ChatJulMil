using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class EndMenuUI : MonoBehaviour
{
    // Index des scènes dans la Scene List
    private const int MainMenuSceneIndex = 0;
    private const int GameSceneIndex = 1;

    [Header("Panneaux")]
    [Tooltip("Panneau des résultats, avec le tableau des meilleurs pointages")]
    [SerializeField] private GameObject _resultsPanel;
    [Tooltip("Panneau de saisie du nom, pour un nouveau meilleur pointage")]
    [SerializeField] private GameObject _nameEntryPanel;
    [Tooltip("Panneau de saisie du mot de passe qui efface les meilleurs pointages")]
    [SerializeField] private GameObject _resetPanel;

    [Header("Affichage")]
    [Tooltip("Texte du pointage final")]
    [SerializeField] private TMP_Text _scoreText;
    [Tooltip("Tableau des meilleurs pointages")]
    [SerializeField] private HighScoreTableUI _highScoreTable;

    [Header("Saisie du nom")]
    [Tooltip("Délai, en secondes, avant que la saisie du nom se ferme d'elle-même")]
    [SerializeField] private float _nameEntryTimeout = 60f;

    [Header("Navigation")]
    [Tooltip("Bouton sélectionné à l'affichage des résultats")]
    [SerializeField] private GameObject _resultsFirstSelected;
    [Tooltip("Bouton sélectionné à l'affichage de la saisie du nom")]
    [SerializeField] private GameObject _nameEntryFirstSelected;
    [Tooltip("Bouton sélectionné à l'affichage de la saisie du mot de passe")]
    [SerializeField] private GameObject _resetFirstSelected;

    [Header("Réinitialisation")]
    [Tooltip("Mot de passe qui efface les meilleurs vagues, en majuscules")]
    [SerializeField] private string _resetPassword = "CHAJUMIL";

    [Header("Sons")]
    [Tooltip("Son joué lors d'un clic sur un bouton")]
    [SerializeField] private AudioClip _clic;

    private AudioSource _audioSource; //AudioSource

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>(); //On va chercher l'audioSource
    }

    private void Start()
    {
        int score = GameResults.FinalScore;
        int wave = GameResults.FinalWave;

        _scoreText.text = $"Vague {wave}\nScore {score}";

        if (score > 0 && HighScoreStore.Qualifies(score)) // Si le joueur fais partie des highscores on ouvre le panneau d'entrée des noms
        {
            ShowPanel(_nameEntryPanel, _nameEntryFirstSelected);
            StartCoroutine(NameEntryTimeoutRoutine());
        }
        else // Sinon on affiche directement les résultats
        {
            ShowResults();
        }
    }

    /// <summary>
    /// Enregistre le pointage de la partie sous le nom saisi, puis affiche les résultats.
    /// </summary>
    /// <param name="playerName">Nom saisi par le joueur.</param>
    public void SaveHighScore(string playerName)
    {
        HighScoreStore.Add(playerName, GameResults.FinalScore, GameResults.FinalWave);
        ShowResults();
    }

    /// <summary>
    /// Affiche le panneau de saisie du mot de passe de réinitialisation.
    /// </summary>
    public void ShowResetPanel()
    {
        _audioSource.PlayOneShot(_clic);
        ShowPanel(_resetPanel, _resetFirstSelected);
    }

    /// <summary>
    /// Efface les meilleurs pointages si le mot de passe est le bon, puis affiche les résultats.
    /// </summary>
    /// <param name="password">Mot de passe saisi.</param>
    public void TryResetHighScores(string password)
    {
        if (password == _resetPassword)
        {
            HighScoreStore.Clear();
        }

        ShowResults();
    }

    /// <summary>
    /// Affiche le pointage final et le tableau des meilleurs pointages.
    /// </summary>
    public void ShowResults()
    {
        ShowPanel(_resultsPanel, _resultsFirstSelected);
        _highScoreTable.Refresh();
    }

    /// <summary>
    /// Lance une nouvelle partie.
    /// </summary>
    public void PlayAgain()
    {
        StartCoroutine(ClicAndLoadScene(GameSceneIndex));
    }

    /// <summary>
    /// Retourne au menu principal.
    /// </summary>
    public void ReturnToMainMenu()
    {
        StartCoroutine(ClicAndLoadScene(MainMenuSceneIndex));
    }

    /// <summary>
    /// Ferme le jeu, ou arrête le mode Play dans l'éditeur.
    /// </summary>
    public void QuitGame()
    {
        StartCoroutine(ClicAndQuitGame());
    }

    private IEnumerator NameEntryTimeoutRoutine()
    {
        yield return new WaitForSeconds(_nameEntryTimeout);

        // Sur une borne, un joueur peut partir sans écrire son nom : la borne revient aux résultats
        if (_nameEntryPanel.activeSelf)
        {
            ShowResults();
        }
    }

    //Affichage des différents panneaux
    private void ShowPanel(GameObject panel, GameObject firstSelected)
    {
        if (_resultsPanel.activeSelf == false) 
        {
            _audioSource.PlayOneShot(_clic); // Si le panneau n'est pas actif on fait joueur le son de clic quand il s'ouvre
        }
        _resultsPanel.SetActive(panel == _resultsPanel);
        _nameEntryPanel.SetActive(panel == _nameEntryPanel);
        _resetPanel.SetActive(panel == _resetPanel);
        EventSystem.current.SetSelectedGameObject(firstSelected); // First Selected
    }

    // Coroutine du chnagement de scène
    private IEnumerator ClicAndLoadScene(int sceneIndex)
    {
        _audioSource.PlayOneShot(_clic); // On fait jouer le son de clic avec de changer la scène
        yield return new WaitForSeconds(0.3f);
        SceneManager.LoadScene(sceneIndex); // On change la scène
    }

    // Coroutine appellée quand le joueur quitte le jeu
    private IEnumerator ClicAndQuitGame()
    {
        _audioSource.PlayOneShot(_clic); // On fait jouer le son de clic avant de quitter
        yield return new WaitForSeconds(0.3f);

        // Quitte le jeu ou arrête le mode Play dans l'éditeur
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif

    }
}

