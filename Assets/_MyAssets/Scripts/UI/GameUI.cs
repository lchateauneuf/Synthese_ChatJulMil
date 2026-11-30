using UnityEngine;
using TMPro;
using System.Collections;

public class GameUI : MonoBehaviour
{
    private Coroutine _fadeOutCoroutine;
    private const float fadeDuration = 5.0f; // Durée par défaut, à ajuster selon le besoin


    /// <summary>
    /// Méthode pour afficher le texte de la vague et lancer la coroutine de fondu.
    /// </summary>
    /// <param name="p_waveText">Le texte TMP à afficher et à faire disparaître progressivement.</param>
    public void ShowWaveText(TMP_Text p_waveText)
    {
        if (p_waveText == null)
        {
            Debug.LogError("Le wave text est null.");
            return;
        }

        Color color = p_waveText.color;
        color.a = 1f;
        p_waveText.color = color;

        if (_fadeOutCoroutine != null)
        {
            StopCoroutine(_fadeOutCoroutine);
        }
        if (fadeDuration > 0f)
        {
            _fadeOutCoroutine = StartCoroutine(FadeOutText(p_waveText));
        }
    }

    private IEnumerator FadeOutText(TMP_Text p_waveText)
    {
        float elapsedTime = 0f;
        Color color = p_waveText.color;
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            color.a = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
            p_waveText.color = color;
            yield return null;
        }

        color.a = 0f;
        p_waveText.color = color;
        _fadeOutCoroutine = null;
    }
}
