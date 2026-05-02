using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameComplete : MonoBehaviour
{
    [Header("Scene")]
    public string mainMenuSceneName = "MainMenu";

    [Header("Timing")]
    public float delayBeforeFade = 3f;
    public float fadeDuration = 4f;

    [Header("Completion Message")]
    [TextArea(1, 3)]
    public string completionMessage = "Congratulations!\nYou reached Angels Landing!";
    public float messageDisplayTime = 4f;

    [Header("Auto Listen")]
    public bool autoListen = true;

    private bool hasTriggered = false;
    private GameObject fadeCanvas;
    private Image fadeImage;
    private TextMeshProUGUI messageText;
    private List<AudioSource> allAudioSources = new List<AudioSource>();

    private void Start()
    {
        BuildFadeCanvas();

        if (autoListen && ToDoListManager.Instance != null)
        {
            ToDoListManager.Instance.onAllTasksCompleted.AddListener(TriggerEnding);
            Debug.Log("[GameComplete] Listening for all tasks complete.");
        }
        else
        {
            Debug.LogWarning("[GameComplete] Could not subscribe — ToDoListManager.Instance is null or autoListen is off.");
        }
    }

    private void OnDestroy()
    {
        if (ToDoListManager.Instance != null)
            ToDoListManager.Instance.onAllTasksCompleted.RemoveListener(TriggerEnding);
    }

    public void TriggerEnding()
    {
        if (hasTriggered) return;
        hasTriggered = true;
        Debug.Log("[GameComplete] TriggerEnding called — starting sequence.");
        StartCoroutine(EndingSequence());
    }

    private IEnumerator EndingSequence()
    {
        Debug.Log("[GameComplete] Waiting " + delayBeforeFade + " seconds before fade.");
        yield return new WaitForSeconds(delayBeforeFade);

        // Collect all audio sources for fadeout
        allAudioSources.Clear();
        allAudioSources.AddRange(FindObjectsOfType<AudioSource>());
        Debug.Log("[GameComplete] Found " + allAudioSources.Count + " AudioSources to fade.");

        // Store original volumes
        float[] originalVolumes = new float[allAudioSources.Count];
        for (int i = 0; i < allAudioSources.Count; i++)
            originalVolumes[i] = allAudioSources[i].volume;

        // Show message
        fadeCanvas.SetActive(true);
        messageText.text = completionMessage;
        messageText.gameObject.SetActive(true);
        fadeImage.color = new Color(0, 0, 0, 0.75f);
        Debug.Log("[GameComplete] Showing message.");

        yield return new WaitForSeconds(messageDisplayTime);

        // Fade to black + fade out all audio simultaneously
        Debug.Log("[GameComplete] Starting fade to black.");
        messageText.gameObject.SetActive(false);

        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / fadeDuration);

            // Fade screen to black
            fadeImage.color = new Color(0, 0, 0, t);

            // Fade all audio down
            for (int i = 0; i < allAudioSources.Count; i++)
            {
                if (allAudioSources[i] != null)
                    allAudioSources[i].volume = Mathf.Lerp(originalVolumes[i], 0f, t);
            }

            yield return null;
        }

        fadeImage.color = new Color(0, 0, 0, 1f);
        yield return new WaitForSeconds(0.5f);

        Debug.Log("[GameComplete] Loading scene: " + mainMenuSceneName);
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void BuildFadeCanvas()
    {
        fadeCanvas = new GameObject("GameCompleteFade");
        DontDestroyOnLoad(fadeCanvas);

        // Find VR camera to parent the canvas to
        Camera cam = Camera.main;
        if (cam == null) cam = FindObjectOfType<Camera>();

        Canvas canvas = fadeCanvas.AddComponent<Canvas>();
        canvas.renderMode   = RenderMode.WorldSpace;
        canvas.sortingOrder = 999;

        if (cam != null)
        {
            fadeCanvas.transform.SetParent(cam.transform, false);
            fadeCanvas.transform.localPosition = new Vector3(0, 0, 0.8f);
            fadeCanvas.transform.localRotation = Quaternion.identity;
            fadeCanvas.transform.localScale    = new Vector3(0.001f, 0.001f, 0.001f);
            canvas.worldCamera = cam;
        }

        fadeCanvas.AddComponent<CanvasScaler>();
        fadeCanvas.AddComponent<GraphicRaycaster>();

        RectTransform canvasRT = fadeCanvas.GetComponent<RectTransform>();
        canvasRT.sizeDelta = new Vector2(2000, 2000);

        GameObject imgObj = new GameObject("FadeImage");
        imgObj.transform.SetParent(fadeCanvas.transform, false);
        fadeImage       = imgObj.AddComponent<Image>();
        fadeImage.color = new Color(0, 0, 0, 0);

        RectTransform rt = imgObj.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        GameObject textObj = new GameObject("MessageText");
        textObj.transform.SetParent(fadeCanvas.transform, false);
        messageText           = textObj.AddComponent<TextMeshProUGUI>();
        messageText.text      = "";
        messageText.fontSize  = 120;
        messageText.color     = Color.white;
        messageText.alignment = TextAlignmentOptions.Center;
        messageText.fontStyle = FontStyles.Bold;

        RectTransform trt = textObj.GetComponent<RectTransform>();
        trt.anchorMin = new Vector2(0.1f, 0.3f);
        trt.anchorMax = new Vector2(0.9f, 0.7f);
        trt.offsetMin = Vector2.zero;
        trt.offsetMax = Vector2.zero;

        messageText.gameObject.SetActive(false);
        fadeCanvas.SetActive(false);
    }
}
