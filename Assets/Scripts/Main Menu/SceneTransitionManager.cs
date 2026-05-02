using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SceneTransitionManager : MonoBehaviour
{
    [Header("=== FADE OVERLAY ===")]
    [Tooltip("A full screen black Image — same setup as the one in MainMenu")]
    public Image fadeOverlay;

    [Header("=== OPTIONAL WELCOME TEXT ===")]
    [Tooltip("Optional text that briefly appears as you fade in")]
    public TextMeshProUGUI welcomeText;

    [Header("=== TIMING ===")]
    [Tooltip("How long the initial black screen holds before fading")]
    public float holdDuration = 0.5f;

    [Tooltip("How long the fade from black takes")]
    public float fadeDuration = 2.5f;

    [Tooltip("How long the welcome text stays visible before fading out")]
    public float textHoldDuration = 2f;

    [Tooltip("How long the welcome text takes to fade out")]
    public float textFadeDuration = 1f;

    [Header("=== WELCOME TEXT SETTINGS ===")]
    public string welcomeMessage = "Welcome to Zion National Park";

    void Start()
    {
        // overlay starts fully black
        if (fadeOverlay != null)
        {
            fadeOverlay.gameObject.SetActive(true);
            Color c = fadeOverlay.color;
            c.a = 1f;
            fadeOverlay.color = c;
        }

        // Hides welcome text initially
        if (welcomeText != null)
        {
            welcomeText.text = welcomeMessage;
            Color tc = welcomeText.color;
            tc.a = 0f;
            welcomeText.color = tc;
        }

        StartCoroutine(PlaySpawnSequence());
    }

    private IEnumerator PlaySpawnSequence()
    {
        yield return new WaitForSeconds(holdDuration);

        if (welcomeText != null)
            yield return StartCoroutine(FadeText(welcomeText, 0f, 1f, 0.8f));

        // text visible
        yield return new WaitForSeconds(textHoldDuration);

        // fade from black simultaneously fading out text
        if (welcomeText != null)
            StartCoroutine(FadeText(welcomeText, 1f, 0f, textFadeDuration));

        yield return StartCoroutine(FadeOverlayOut());
    }

    private IEnumerator FadeOverlayOut()
    {
        if (fadeOverlay == null) yield break;

        float t = 0f;
        Color c = fadeOverlay.color;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            c.a = 1f - Mathf.SmoothStep(0f, 1f, t / fadeDuration);
            fadeOverlay.color = c;
            yield return null;
        }

        c.a = 0f;
        fadeOverlay.color = c;
        fadeOverlay.gameObject.SetActive(false);
    }

    private IEnumerator FadeText(TextMeshProUGUI text, float from, float to, float duration)
    {
        float t = 0f;
        Color c = text.color;

        while (t < duration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(from, to, t / duration);
            text.color = c;
            yield return null;
        }

        c.a = to;
        text.color = c;
    }
}
