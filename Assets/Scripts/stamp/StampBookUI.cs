using System.Text;
using UnityEngine;
using TMPro;

/// <summary>
/// Stamp book UI — always visible, no grabbing required.
/// Left page: stamps 1-4. Right page: stamps 5-8 + count.
/// </summary>
public class StampBookUI : MonoBehaviour
{
    [Header("Left Page — Stamps 1-4")]
    public GameObject leftPageCanvas;
    public TextMeshProUGUI leftHeaderText;
    public TextMeshProUGUI leftStampText;

    [Header("Right Page — Stamps 5-8 + Count")]
    public GameObject rightPageCanvas;
    public TextMeshProUGUI rightHeaderText;
    public TextMeshProUGUI rightStampText;
    public TextMeshProUGUI countText;

    [Header("Task Completion")]
    [Tooltip("Task index completed when book is first grabbed. Set -1 to skip.")]
    public int grabTaskIndex = 2;

    [Header("Colors")]
    public string collectedColor = "#4CAF50";
    public string missingColor   = "#888888";

    private bool taskCompleted = false;

    private void Start()
    {
        // Always show both pages
        if (leftPageCanvas  != null) leftPageCanvas.SetActive(true);
        if (rightPageCanvas != null) rightPageCanvas.SetActive(true);

        RefreshUI();

        if (StampManager.Instance != null)
            StampManager.Instance.onStampCollected.AddListener(OnNewStamp);
    }

    private void OnDestroy()
    {
        if (StampManager.Instance != null)
            StampManager.Instance.onStampCollected.RemoveListener(OnNewStamp);
    }

    /// <summary>Still wire to GrabbableUnityEvents OnGrab to complete the task.</summary>
    public void OnBookGrabbed()
    {
        TryCompleteTask();
    }

    private void TryCompleteTask()
    {
        if (taskCompleted || grabTaskIndex < 0) return;

        ToDoListManager mgr = ToDoListManager.Instance;
        if (mgr == null) return;

        if (mgr.CurrentTaskIndex == grabTaskIndex)
        {
            taskCompleted = true;
            mgr.CompleteCurrentTask();
        }
    }

    private void OnNewStamp(StampManager.Stamp stamp)
    {
        RefreshUI();
    }

    private void RefreshUI()
    {
        if (StampManager.Instance == null) return;

        var stamps = StampManager.Instance.stamps;

        if (leftHeaderText  != null) leftHeaderText.text  = "Trail Stamps";
        if (rightHeaderText != null) rightHeaderText.text = "Trail Stamps";

        StringBuilder left  = new StringBuilder();
        StringBuilder right = new StringBuilder();

        for (int i = 0; i < stamps.Count; i++)
        {
            if (i < 4) left.AppendLine(BuildStampLine(stamps[i]));
            else       right.AppendLine(BuildStampLine(stamps[i]));
        }

        if (leftStampText  != null) leftStampText.text  = left.ToString();
        if (rightStampText != null) rightStampText.text = right.ToString();

        if (countText != null)
            countText.text = StampManager.Instance.CollectedCount + " / " + stamps.Count + " collected";
    }

    private string BuildStampLine(StampManager.Stamp s)
    {
        if (s.collected)
            return $"<color={collectedColor}><b>✦ {s.stampName}</b>\n<size=70%>  {s.location}</size></color>\n";
        else
            return $"<color={missingColor}>○ {s.stampName}\n<size=70%>  ???</size></color>\n";
    }
}
