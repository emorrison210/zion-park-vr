using UnityEngine;

/// <summary>
/// Place on any GameObject in the scene (e.g. the Permit or an empty called "RangerPrompts").
/// When the to-do list reaches the specified task index, the ranger automatically speaks.
///
/// SETUP:
///  1. Attach this script to any GameObject.
///  2. Set Task Index to the task you want to trigger on (e.g. 1 for "Pick up permit").
///  3. Assign the Ai Client (drag RangerChatSystem in).
///  4. Write the prompt — this is what gets sent to the AI to generate the ranger's line.
/// </summary>
public class TaskRangerPrompt : MonoBehaviour
{
    [Header("Task Trigger")]
    [Tooltip("Ranger speaks when the active task reaches this index.")]
    public int taskIndex = 1;

    [Header("Ranger")]
    public RangerAIClient aiClient;

    [Header("Prompt")]
    [TextArea(3, 6)]
    [Tooltip("What you send to the AI to generate the ranger's spoken line.")]
    public string rangerPrompt = "Tell the visitor in one friendly sentence to pick up the trail permit from the table before heading out.";

    [Header("Delay")]
    [Tooltip("Seconds to wait before the ranger speaks after the task activates.")]
    public float speakDelay = 1.5f;

    private bool hasFired = false;
    private float delayTimer = -1f;

    private void OnEnable()
    {
        if (ToDoListManager.Instance != null)
            ToDoListManager.Instance.onTaskCompleted.AddListener(OnTaskCompleted);
    }

    private void OnDisable()
    {
        if (ToDoListManager.Instance != null)
            ToDoListManager.Instance.onTaskCompleted.RemoveListener(OnTaskCompleted);
    }

    private void Start()
    {
        // Handle case where this task is already active at start
        CheckAndQueue();
    }

    private void Update()
    {
        if (delayTimer < 0f) return;

        delayTimer -= Time.deltaTime;
        if (delayTimer <= 0f)
        {
            delayTimer = -1f;
            FireRangerSpeech();
        }
    }

    private void OnTaskCompleted()
    {
        CheckAndQueue();
    }

    private void CheckAndQueue()
    {
        if (hasFired) return;
        if (ToDoListManager.Instance == null) return;
        if (ToDoListManager.Instance.CurrentTaskIndex != taskIndex) return;

        // Queue the speech after a short delay so it feels natural
        delayTimer = speakDelay;
    }

    private void FireRangerSpeech()
    {
        if (hasFired) return;
        hasFired = true;

        if (aiClient == null)
        {
            Debug.LogWarning("[TaskRangerPrompt] No AI Client assigned.");
            return;
        }

        Debug.Log("[TaskRangerPrompt] Ranger speaking for task " + taskIndex);
        aiClient.AskRanger(rangerPrompt, reply =>
        {
            Debug.Log("[Ranger] " + reply);
        });
    }
}
