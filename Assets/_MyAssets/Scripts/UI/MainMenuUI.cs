using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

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

    private void Start()
    {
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
        // Charge la scène suivante
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void ShowInstruction()
    {
        _mainPanel.SetActive(false);
        _instructionPanel.SetActive(true);
    }

    public void ShowCredit()
    {
        _creditPanel.SetActive(true);
        _mainPanel.SetActive(false);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    /// <summary>
    /// Méthode qui affiche le panneaux principal et désactive les tous les autres panneaux
    /// </summary>
    public void ShowMainPanel()
    {
        _mainPanel.SetActive(true);
        _instructionPanel.SetActive(false);
        _creditPanel.SetActive(false);
        EventSystem.current.SetSelectedGameObject(_mainFirstSelected);
    }

}
