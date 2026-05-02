using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using BNG;

/// <summary>
/// Place this on a trigger zone on the trail.
/// When the player walks through it, the screen fades to black,
/// "A little while later..." appears, the player is teleported,
/// and the lighting shifts to dawn.
///
/// SETUP:
///   1. Create an empty GameObject on the trail where the skip should trigger.
///   2. Add a Box or Sphere Collider → tick Is Trigger.
///   3. Add this script.
///   4. Set Teleport Destination to the target spawn point Transform.
///   5. Set Dawn Light to your Directional Light.
///   6. Adjust dawn color/intensity in the Inspector.
///   7. Play — walk through the trigger to fire the sequence.
/// </summary>
public class TrailTimeskip : MonoBehaviour
{
    [Header("Teleport")]
    [Tooltip("Where the player lands after the timeskip. Create an empty GameObject at that spot.")]
    public Transform teleportDestination;

    [Tooltip("Where the Park Ranger lands after the timeskip. Create an empty GameObject near the player destination.")]
    public Transform rangerDestination;

    [Header("Dawn Lighting")]
    [Tooltip("Drag your scene's Directional Light here.")]
    public Light dawnLight;

    [Tooltip("The dawn sky color tint applied to ambient light.")]
    public Color dawnAmbientColor = new Color(0.8f, 0.5f, 0.3f);

    [Tooltip("Dawn directional light color (warm orange/pink).")]
    public Color dawnLightColor = new Color(1.0f, 0.75f, 0.45f);

    [Tooltip("Dawn light intensity.")]
    [Range(0f, 3f)]
    public float dawnLightIntensity = 0.6f;

    [Tooltip("Dawn light Y rotation (sun angle on horizon).")]
    public float dawnLightAngle = 15f;

    [Header("Skybox")]
    [Tooltip("Drag a dawn skybox material here. Leave empty to skip skybox change.")]
    public Material dawnSkybox;

    [Header("Timeskip Text")]
    [Tooltip("Text shown on the black screen. Default: 'A little while later...'")]
    public string timeskipMessage = "A little while later...";

    [Tooltip("How long the text stays on screen (seconds).")]
    public float textHoldDuration = 2.5f;

    [Header("Fade Timing")]
    public float fadeOutDuration = 0.8f;
    public float fadeInDuration  = 1.2f;

    [Header("Settings")]
    public bool triggerOnceOnly = true;

    // ── internal ──────────────────────────────────────────────────────────────
    private bool hasTriggered = false;
    private Canvas overlayCanvas;
    private Image blackPanel;
    private TextMeshProUGUI messageText;

    // ── setup ─────────────────────────────────────────────────────────────────
    void Awake()
    {
        BuildOverlay();
    }

    /// <summary>Creates a world-space black overlay canvas parented to the camera — works in VR.</summary>
    private void BuildOverlay()
    {
        // Find the VR camera
        Camera cam = Camera.main;
        if (cam == null) cam = FindObjectOfType<Camera>();

        GameObject canvasGO = new GameObject("TimeskipOverlay");
        DontDestroyOnLoad(canvasGO);

        overlayCanvas = canvasGO.AddComponent<Canvas>();
        overlayCanvas.renderMode = RenderMode.WorldSpace;
        overlayCanvas.sortingOrder = 999;

        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();

        // Parent to camera and position just in front of it
        if (cam != null)
        {
            canvasGO.transform.SetParent(cam.transform, false);
            canvasGO.transform.localPosition = new Vector3(0, 0, 0.8f);
            canvasGO.transform.localRotation = Quaternion.identity;
            canvasGO.transform.localScale    = new Vector3(0.001f, 0.001f, 0.001f);
        }

        // Size the canvas to fill the view at 0.5m distance
        RectTransform canvasRT = canvasGO.GetComponent<RectTransform>();
        canvasRT.sizeDelta = new Vector2(2000, 2000);

        // Black background panel
        GameObject panelGO = new GameObject("BlackPanel");
        panelGO.transform.SetParent(canvasGO.transform, false);

        blackPanel = panelGO.AddComponent<Image>();
        blackPanel.color = new Color(0, 0, 0, 0);

        RectTransform rt = panelGO.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        // Message text
        GameObject textGO = new GameObject("TimeskipText");
        textGO.transform.SetParent(panelGO.transform, false);

        messageText = textGO.AddComponent<TextMeshProUGUI>();
        messageText.text = timeskipMessage;
        messageText.fontSize = 120;
        messageText.fontStyle = FontStyles.Italic;
        messageText.alignment = TextAlignmentOptions.Center;
        messageText.color = new Color(1, 1, 1, 0);

        RectTransform trt = textGO.GetComponent<RectTransform>();
        trt.anchorMin = new Vector2(0.1f, 0.4f);
        trt.anchorMax = new Vector2(0.9f, 0.6f);
        trt.offsetMin = Vector2.zero;
        trt.offsetMax = Vector2.zero;

        overlayCanvas.gameObject.SetActive(false);
    }

    // ── trigger ───────────────────────────────────────────────────────────────
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (hasTriggered && triggerOnceOnly) return;

        if (teleportDestination == null)
        {
            Debug.LogWarning("[TrailTimeskip] No teleport destination set!");
            return;
        }

        hasTriggered = true;
        StartCoroutine(TimeskipSequence());
    }

    // ── main sequence ─────────────────────────────────────────────────────────
    private IEnumerator TimeskipSequence()
    {
        overlayCanvas.gameObject.SetActive(true);
        messageText.text = timeskipMessage;

        // 1 — Fade to black
        yield return StartCoroutine(FadePanel(0f, 1f, fadeOutDuration));

        // 2 — Show text (fade in)
        yield return StartCoroutine(FadeText(0f, 1f, 0.5f));

        // 3 — Teleport player and ranger while screen is black
        TeleportPlayer();
        TeleportRanger();

        // 4 — Apply dawn lighting
        ApplyDawnLighting();

        // 5 — Hold on text
        yield return new WaitForSeconds(textHoldDuration);

        // 6 — Fade text out
        yield return StartCoroutine(FadeText(1f, 0f, 0.4f));

        // 7 — Fade back in from black
        yield return StartCoroutine(FadePanel(1f, 0f, fadeInDuration));

        overlayCanvas.gameObject.SetActive(false);
    }

    // ── teleport ──────────────────────────────────────────────────────────────
    private void TeleportPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogWarning("[TrailTimeskip] No GameObject tagged 'Player' found.");
            return;
        }

        Transform rig = player.transform.root;

        // The camera sits at a horizontal offset from the rig root (head tracking).
        // Subtract that offset so the player lands exactly at the destination.
        Camera cam = Camera.main;
        Vector3 camOffset = Vector3.zero;
        if (cam != null)
        {
            camOffset = cam.transform.position - rig.position;
            camOffset.y = 0; // ignore vertical, only correct horizontal drift
        }

        CharacterController[] ccs = rig.GetComponentsInChildren<CharacterController>();
        foreach (var cc in ccs) cc.enabled = false;

        rig.position = teleportDestination.position - camOffset;

        foreach (var cc in ccs) cc.enabled = true;

        Debug.Log("[TrailTimeskip] Teleported to " + teleportDestination.position);
    }

    // ── ranger teleport ──────────────────────────────────────────────────────
    private void TeleportRanger()
    {
        if (rangerDestination == null) return;

        GameObject ranger = GameObject.Find("ParkRangerNPC");
        if (ranger == null)
        {
            Debug.LogWarning("[TrailTimeskip] ParkRangerNPC not found in scene.");
            return;
        }

        // Disable NavMesh agent briefly so the position change sticks
        UnityEngine.AI.NavMeshAgent agent = ranger.GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (agent != null) agent.enabled = false;

        ranger.transform.position = rangerDestination.position;
        ranger.transform.rotation = rangerDestination.rotation;

        if (agent != null) agent.enabled = true;

        Debug.Log("[TrailTimeskip] Ranger teleported to " + rangerDestination.position);
    }

    // ── dawn lighting ─────────────────────────────────────────────────────────
    private void ApplyDawnLighting()
    {
        RenderSettings.ambientLight = dawnAmbientColor;

        // Swap skybox if one is assigned
        if (dawnSkybox != null)
        {
            RenderSettings.skybox = dawnSkybox;
            DynamicGI.UpdateEnvironment();
        }

        if (dawnLight != null)
        {
            dawnLight.color     = dawnLightColor;
            dawnLight.intensity = dawnLightIntensity;

            // Rotate light to sit low on the horizon (dawn angle)
            Vector3 euler = dawnLight.transform.eulerAngles;
            dawnLight.transform.eulerAngles = new Vector3(dawnLightAngle, euler.y, euler.z);
        }
        else
        {
            Debug.LogWarning("[TrailTimeskip] No Directional Light assigned — lighting won't change.");
        }
    }

    // ── fade helpers ──────────────────────────────────────────────────────────
    private IEnumerator FadePanel(float from, float to, float duration)
    {
        float t = 0;
        while (t < duration)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(from, to, t / duration);
            blackPanel.color = new Color(0, 0, 0, a);
            yield return null;
        }
        blackPanel.color = new Color(0, 0, 0, to);
    }

    private IEnumerator FadeText(float from, float to, float duration)
    {
        float t = 0;
        while (t < duration)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(from, to, t / duration);
            messageText.color = new Color(1, 1, 1, a);
            yield return null;
        }
        messageText.color = new Color(1, 1, 1, to);
    }

    // ── scene gizmo ───────────────────────────────────────────────────────────
    void OnDrawGizmos()
    {
        Gizmos.color = new Color(1f, 0.7f, 0.2f, 0.3f);
        SphereCollider sc = GetComponent<SphereCollider>();
        BoxCollider    bc = GetComponent<BoxCollider>();

        if (sc != null)
            Gizmos.DrawSphere(transform.position, sc.radius * transform.lossyScale.x);
        else if (bc != null)
            Gizmos.DrawCube(transform.position + bc.center, Vector3.Scale(bc.size, transform.lossyScale));
        else
            Gizmos.DrawWireSphere(transform.position, 1.5f);

        if (teleportDestination != null)
        {
            Gizmos.color = new Color(1f, 0.7f, 0.2f, 0.9f);
            Gizmos.DrawLine(transform.position, teleportDestination.position);
            Gizmos.DrawWireSphere(teleportDestination.position, 0.5f);
        }

#if UNITY_EDITOR
        UnityEditor.Handles.Label(transform.position + Vector3.up * 2f, "Timeskip Trigger");
#endif
    }
}
