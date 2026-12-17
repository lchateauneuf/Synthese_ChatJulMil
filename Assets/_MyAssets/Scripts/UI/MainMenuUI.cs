using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System.Collections;


public class MainMenuUI : MonoBehaviour
{
    [Header("Panneaux")]
    [Tooltip("Panneaux principal, avec les boutons du menu")]
    [SerializeField] private GameObject _mainPanel;
    [Tooltip("Panneaux des instructions")]
    [SerializeField] private GameObject _instructionPanel;
    [Tooltip("Panneaux des crédit")]
    [SerializeField] private GameObject _creditPanel;

    [Header("Navigation")]
    [Tooltip("Bouton selectionner à l'affichage du panneaux principal")]
    [SerializeField] private GameObject _mainFirstSelected;
    [Tooltip("Bouton selectionner à l'affichage du panneaux des instructions")]
    [SerializeField] private GameObject _instructionsFirstSelected;
    [Tooltip("Bouton selectionner à l'affichage du panneaux des crédits")]
    [SerializeField] private GameObject _creditFirstSelected;

    [Header("Sons")]
    [SerializeField] private AudioClip _clic;

    private AudioSource _audioSource;

    private void Awake() 
    {
        _audioSource = GetComponent<AudioSource>(); // Récupère l'AudioSource attaché à ce GameObject
    }

    private void Start() // Initialise l'affichage du menu et valide que les références requises sont assignées
    {
        _mainPanel.SetActive(true);
        ShowMainPanel();

        // Vérifie la présence des panneaux UI
        if (_mainPanel == null || _instructionPanel == null || _creditPanel == null)
        {
            Debug.LogError("Vérifier si les panneaux sont insérer dans le MenuCanvas");
        }

        // Vérifie la présence des boutons sélectionnés par défaut
        if (_mainFirstSelected == null || _instructionsFirstSelected == null || _creditFirstSelected == null)
        {
            Debug.LogError("Vérifier si les boutons first selected sont insérer dans le MenuCanvas");
        }
    }

    /// <summary>
    /// Lance la partie en jouant le son de clic puis en chargeant la scène suivante.
    /// </summary>
    public void PlayGame()
    {
        // Démarre la coroutine pour jouer le son de clic et charger la scène suivante
        StartCoroutine(ClicAndLoadScene(SceneManager.GetActiveScene().buildIndex + 1));
    }

    /// <summary>
    /// Affiche le panneau des instructions, masque le menu principal et sélectionne le bouton par défaut.
    /// </summary>
    public void ShowInstruction()
    {
        // Joue le son, bascule les panneaux et déplace le focus UI
        _audioSource.PlayOneShot(_clic);
        _mainPanel.SetActive(false);
        _instructionPanel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(_instructionsFirstSelected);
    }

    /// <summary>
    /// Affiche le panneau des crédits, masque le menu principal et sélectionne le bouton par défaut.
    /// </summary>
    public void ShowCredit()
    {
        // Joue le son, bascule les panneaux et déplace le focus UI
        _audioSource.PlayOneShot(_clic);
        _creditPanel.SetActive(true);
        _mainPanel.SetActive(false);
        EventSystem.current.SetSelectedGameObject(_creditFirstSelected);
    }

    /// <summary>
    /// Déclenche la séquence de fermeture du jeu après un court délai sonore.
    /// </summary>
    public void Quit()
    {
        StartCoroutine(ClicAndQuitGame());
    }

    /// <summary>
    /// Méthode qui affiche le panneaux principal et désactive les tous les autres panneaux
    /// </summary>
    public void ShowMainPanel()
    {
        // Joue le son seulement si on revient d'un autre panneau
        if (_mainPanel.activeSelf == false)
        {
            _audioSource.PlayOneShot(_clic);

        }
        // Réactive le menu principal et cache les sous-panneaux
        _mainPanel.SetActive(true);
        _instructionPanel.SetActive(false);
        _creditPanel.SetActive(false);

        // Sélectionne le bouton par défaut pour la navigation au clavier ou à la manette
        EventSystem.current.SetSelectedGameObject(_mainFirstSelected);
    }

    // Attend la fin du son de clic avant de charger la scène cible
    private IEnumerator ClicAndLoadScene(int sceneIndex)
    {
        _audioSource.PlayOneShot(_clic);
        yield return new WaitForSeconds(0.3f);
        SceneManager.LoadScene(sceneIndex);
    }

    // Attend la fin du son de clic puis quitte le jeu ou arrête le mode Play
    private IEnumerator ClicAndQuitGame()
    {
        _audioSource.PlayOneShot(_clic);
        yield return new WaitForSeconds(0.3f);

        // Quitte le jeu ou arrête le mode Play dans l'éditeur
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif

    }
}  
