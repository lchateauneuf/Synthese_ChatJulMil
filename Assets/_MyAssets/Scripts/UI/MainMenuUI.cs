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
        _audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        _mainPanel.SetActive(true);
        ShowMainPanel();

        if (_mainPanel == null || _instructionPanel == null || _creditPanel == null)
        {
            Debug.LogError("Vérifier si les panneaux sont insérer dans le MenuCanvas");
        }

        if (_mainFirstSelected == null || _instructionsFirstSelected == null || _creditFirstSelected == null)
        {
            Debug.LogError("Vérifier si les boutons first selected sont insérer dans le MenuCanvas");
        }
    }

    public void PlayGame()
    {
        // Démarre la coroutine pour jouer le son de clic et charger la scène suivante
        StartCoroutine(ClicAndLoadScene(SceneManager.GetActiveScene().buildIndex + 1));
    }

    public void ShowInstruction()
    {
        _audioSource.PlayOneShot(_clic);
        _mainPanel.SetActive(false);
        _instructionPanel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(_instructionsFirstSelected);
    }

    public void ShowCredit()
    {
        _audioSource.PlayOneShot(_clic);
        _creditPanel.SetActive(true);
        _mainPanel.SetActive(false);
        EventSystem.current.SetSelectedGameObject(_creditFirstSelected);
    }

    public void Quit()
    {
        StartCoroutine(ClicAndQuitGame());
    }

    /// <summary>
    /// Méthode qui affiche le panneaux principal et désactive les tous les autres panneaux
    /// </summary>
    public void ShowMainPanel()
    {
        if (_mainPanel.activeSelf == false)
        {
            _audioSource.PlayOneShot(_clic);

        }
        _mainPanel.SetActive(true);
        _instructionPanel.SetActive(false);
        _creditPanel.SetActive(false);
        EventSystem.current.SetSelectedGameObject(_mainFirstSelected);
    }

    private IEnumerator ClicAndLoadScene(int sceneIndex)
    {
        _audioSource.PlayOneShot(_clic);
        yield return new WaitForSeconds(0.3f);
        SceneManager.LoadScene(sceneIndex);
    }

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
