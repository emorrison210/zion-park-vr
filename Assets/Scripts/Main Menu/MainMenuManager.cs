using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    [Header("=== SCENE NAMES (must match exactly in Build Settings) ===")]
    [Tooltip("The name of your main Zion game scene")]
    public string gameSceneName = "ZionPark";

    [Header("=== PANELS (drag UI panel GameObjects here) ===")]
    public GameObject mainPanel;        // The default menu panel
    public GameObject settingsPanel;    // Settings panel
    public GameObject creditsPanel;     // Credits panel

    public GameObject parkInfoPanel;

    [Header("=== TRANSITION OVERLAY ===")]
    [Tooltip("A full-screen black Image used for fade transitions")]
    public Image fadeOverlay;

    [Header("=== TRANSITION SETTINGS ===")]
    public float fadeDuration = 1.2f;

    [Header("=== AUDIO ===")]
    public AudioSource musicSource;
    [Tooltip("Ambient wind / nature sound")]
    public AudioClip ambientSound;
    [Tooltip("Short click sound for buttons")]
    public AudioClip buttonClickSound;
    [Tooltip("Hover sound for buttons")]
    public AudioClip buttonHoverSound;

    private AudioSource sfxSource;

    void Awake()
    {
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
    }

    void Start()
    {
        ShowPanel(mainPanel);

        if (fadeOverlay != null)
            StartCoroutine(FadeFromBlack());

        // Start ambient audio
        if (musicSource != null && ambientSound != null)
        {
            musicSource.clip = ambientSound;
            musicSource.loop = true;
            musicSource.volume = 0f;
            musicSource.Play();
            StartCoroutine(FadeAudioIn(musicSource, 0.4f, 2.5f));
        }
    }

    public void OnEnterPark()
    {
        PlayClick();
        StartCoroutine(LoadSceneWithFade(gameSceneName));
    }

    public void OnTrailGuide()
    {
        PlayClick();
        ShowPanel(parkInfoPanel);
    }

    public void OnSettings()
    {
        PlayClick();
        ShowPanel(settingsPanel);
    }

    public void OnCredits()
    {
        PlayClick();
        ShowPanel(creditsPanel);
    }

    public void OnBack()
    {
        PlayClick();
        ShowPanel(mainPanel);
    }

    public void OnQuit()
    {
        PlayClick();
        StartCoroutine(QuitWithFade());
    }

    public void PlayHover()
    {
        if (buttonHoverSound != null)
            sfxSource.PlayOneShot(buttonHoverSound, 0.3f);
    }

    public void PlayClick()
    {
        if (buttonClickSound != null)
            sfxSource.PlayOneShot(buttonClickSound, 0.7f);
    }

    private void ShowPanel(GameObject target)
    {
        if (mainPanel != null)     mainPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (creditsPanel != null) creditsPanel.SetActive(false);
        if (parkInfoPanel != null) parkInfoPanel.SetActive(false);

        if (target != null)
            target.SetActive(true);
    }

    private IEnumerator LoadSceneWithFade(string sceneName)
    {
        yield return StartCoroutine(FadeToBlack());
        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator QuitWithFade()
    {
        yield return StartCoroutine(FadeToBlack());
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private IEnumerator FadeToBlack()
    {
        if (fadeOverlay == null) yield break;
        fadeOverlay.gameObject.SetActive(true);
        float t = 0f;
        Color c = fadeOverlay.color;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Clamp01(t / fadeDuration);
            fadeOverlay.color = c;
            yield return null;
        }
    }

    private IEnumerator FadeFromBlack()
    {
        if (fadeOverlay == null) yield break;
        fadeOverlay.gameObject.SetActive(true);
        float t = 0f;
        Color c = fadeOverlay.color;
        c.a = 1f;
        fadeOverlay.color = c;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            c.a = 1f - Mathf.Clamp01(t / fadeDuration);
            fadeOverlay.color = c;
            yield return null;
        }
        fadeOverlay.gameObject.SetActive(false);
    }

    private IEnumerator FadeAudioIn(AudioSource source, float targetVolume, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            source.volume = Mathf.Lerp(0f, targetVolume, t / duration);
            yield return null;
        }
        source.volume = targetVolume;
    }
}
