using UnityEngine;
using TMPro;

/// <summary>
/// Shows floating instruction text with a downward arrow.
/// Set manualControl = true for trail signs (StampSequenceManager controls visibility).
/// Set manualControl = false for permit/book (auto-shows based on taskIndex).
/// </summary>
public class Indicator : MonoBehaviour
{
    [Header("Task (ignored if Manual Control is on)")]
    [Tooltip("Shows when THIS task index is active. Ignored when Manual Control is checked.")]
    public int taskIndex = 1;

    [Header("Manual Control")]
    [Tooltip("Check for trail signs — StampSequenceManager calls Show()/Hide() directly.\nUncheck for permit/book — auto-shows based on task index.")]
    public bool manualControl = false;

    [Header("Text")]
    [TextArea(2, 4)]
    public string instructionText = "Pick up your permit!\nHold GRIP to grab";
    public Color textColor = Color.white;
    public float fontSize = 36f;

    [Header("Arrow (appears below text)")]
    public Color arrowColor = new Color(1f, 0.85f, 0f);
    public float arrowFontSize = 80f;

    [Header("Position & Scale")]
    public float hoverHeight = 0.8f;
    public float worldScale = 0.014f;

    [Header("Bob Animation")]
    public float bobSpeed = 1.5f;
    public float bobAmount = 0.06f;

    [Header("Billboard")]
    [Tooltip("Drag CenterEyeAnchor here so it always faces the player.")]
    public Transform playerCamera;

    private GameObject indicatorRoot;
    private float bobTimer;
    private bool isVisible = false;

    private void Start()
    {
        BuildIndicator();
        SetVisible(false);
    }

    private void Update()
    {
        if (manualControl)
        {
            Animate();
            return;
        }

        if (ToDoListManager.Instance == null) return;

        bool shouldShow = ToDoListManager.Instance.CurrentTaskIndex == taskIndex;
        if (shouldShow != isVisible)
            SetVisible(shouldShow);

        Animate();
    }

    private void Animate()
    {
        if (!isVisible || indicatorRoot == null) return;

        bobTimer += Time.deltaTime * bobSpeed;
        float yOffset = hoverHeight + Mathf.Sin(bobTimer) * bobAmount;
        indicatorRoot.transform.localPosition = new Vector3(0f, yOffset, 0f);

        if (playerCamera != null)
        {
            Vector3 dir = indicatorRoot.transform.position - playerCamera.position;
            dir.y = 0f;
            if (dir != Vector3.zero)
                indicatorRoot.transform.rotation = Quaternion.LookRotation(dir);
        }
    }

    /// <summary>Called by StampSequenceManager to show this indicator.</summary>
    public void Show() => SetVisible(true);

    /// <summary>Called by StampSequenceManager to hide this indicator.</summary>
    public void Hide() => SetVisible(false);

    private void SetVisible(bool visible)
    {
        isVisible = visible;
        if (indicatorRoot != null)
            indicatorRoot.SetActive(visible);
    }

    private void BuildIndicator()
    {
        indicatorRoot = new GameObject("IndicatorRoot");
        indicatorRoot.transform.SetParent(transform);
        indicatorRoot.transform.localPosition = new Vector3(0f, hoverHeight, 0f);
        indicatorRoot.transform.localRotation = Quaternion.identity;

        GameObject textObj = new GameObject("Label");
        textObj.transform.SetParent(indicatorRoot.transform);
        textObj.transform.localPosition = Vector3.zero;
        textObj.transform.localRotation = Quaternion.identity;
        textObj.transform.localScale    = Vector3.one * worldScale;

        TextMeshPro tmp          = textObj.AddComponent<TextMeshPro>();
        tmp.text                 =
            $"<size={fontSize}><color=#{ColorToHex(textColor)}>{instructionText}</color></size>" +
            $"\n<size={arrowFontSize}><color=#{ColorToHex(arrowColor)}>▼</color></size>";
        tmp.alignment            = TextAlignmentOptions.Center;
        tmp.fontStyle            = FontStyles.Bold;
        tmp.outlineWidth         = 0.25f;
        tmp.outlineColor         = new Color32(0, 0, 0, 220);
        tmp.enableWordWrapping   = false;
        tmp.rectTransform.sizeDelta = new Vector2(500f, 300f);
        tmp.rectTransform.anchoredPosition = Vector2.zero;
    }

    private string ColorToHex(Color c) => ColorUtility.ToHtmlStringRGB(c);
}
