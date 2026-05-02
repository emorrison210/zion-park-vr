using System.Text;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Attach this to the Panel inside your Canvas.
/// This script ONLY handles displaying the task list.
/// BNG's ToggleActiveOnInputAction handles showing/hiding.
/// </summary>
public class ToDoMenuUI : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI headerText;
    public TextMeshProUGUI taskListText;
    public TextMeshProUGUI progressText;
    public Image progressBarFill;

    private void OnEnable()
    {
        // Refresh every time the panel is shown
        RefreshUI();

        if (ToDoListManager.Instance != null)
        {
            ToDoListManager.Instance.onTaskCompleted.AddListener(RefreshUI);
            ToDoListManager.Instance.onAllTasksCompleted.AddListener(RefreshUI);
        }
    }

    private void OnDisable()
    {
        if (ToDoListManager.Instance != null)
        {
            ToDoListManager.Instance.onTaskCompleted.RemoveListener(RefreshUI);
            ToDoListManager.Instance.onAllTasksCompleted.RemoveListener(RefreshUI);
        }
    }

    public void RefreshUI()
    {
        ToDoListManager mgr = ToDoListManager.Instance;
        if (mgr == null) return;

        if (headerText != null)
            headerText.text = "ZionPark To-Do";

        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < mgr.tasks.Count; i++)
        {
            string icon, color;

            if (mgr.tasks[i].isCompleted)
            {
                icon = "✓";
                color = "#4CAF50";
            }
            else if (i == mgr.CurrentTaskIndex)
            {
                icon = "▶";
                color = "#FFD700";
            }
            else
            {
                icon = "○";
                color = "#AAAAAA";
            }

            sb.AppendLine("<color=" + color + ">" + icon + " " + (i + 1) + ". " + mgr.tasks[i].taskDescription + "</color>");
        }

        if (taskListText != null)
            taskListText.text = sb.ToString();

        if (progressText != null)
            progressText.text = "Progress: " + mgr.GetProgressText();

        if (progressBarFill != null)
            progressBarFill.fillAmount = mgr.GetProgressNormalized();
    }
}
