using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Affiche les meilleurs pointages, une ligne par pointage.
/// </summary>
public class HighScoreTableUI : MonoBehaviour
{
    [Tooltip("Parent des lignes de gauche, muni d'un Vertical Layout Group")]
    [SerializeField] private Transform _leftRowContainer;
    [Tooltip("Parent des lignes de droite, muni d'un Vertical Layout Group")]
    [SerializeField] private Transform _rightRowContainer;
    [Tooltip("Prefab d'une ligne du tableau")]
    [SerializeField] private HighScoreRowUI _rowPrefab;

    private void OnEnable()
    {
        Refresh();
    }

    /// <summary>
    /// Reconstruit le tableau à partir des pointages enregistrés.
    /// </summary>
    public void Refresh()
    {
        // On repart d'un tableau vide ; Destroy n'agit qu'à la fin de l'image
        foreach (Transform child in _leftRowContainer)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
        foreach (Transform child in _rightRowContainer)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        List<HighScoreEntry> entries = HighScoreStore.Load();

        if (entries.Count == 0)
        {
            Debug.LogError("Aucun pointage enregistré. Le tableau ne peut pas être affiché.");
            return;
        }

        for (int i = 0; i < entries.Count; i++)
        {
            if (i < 5)
            {
                HighScoreRowUI row = Instantiate(_rowPrefab, _leftRowContainer);
                row.SetValues(i + 1, entries[i].PlayerName, entries[i].Score, entries[i].Wave);
            }
            else
            {
                HighScoreRowUI row = Instantiate(_rowPrefab, _rightRowContainer);
                row.SetValues(i + 1, entries[i].PlayerName, entries[i].Score, entries[i].Wave);
            }
        }
    }
}

