using UnityEngine;

/// <summary>
/// Place one of these at each trail stopping point.
/// When the player enters the trigger zone, they collect the stamp
/// and the ranger speaks a fact about that location.
///
/// SETUP:
///  1. Create an empty GameObject at each trail stop.
///  2. Add a Sphere Collider → check Is Trigger → set Radius to ~3.
///  3. Attach this script.
///  4. Set Stamp Name to match exactly what's in StampManager's list.
///  5. Assign Ai Client and write a Ranger Prompt for this location.
///  6. Optionally assign a Task Index to complete when stamped.
/// </summary>
public class StampStation : MonoBehaviour
{
    [Header("Stamp")]
    [Tooltip("Must match the stampName in StampManager exactly.")]
    public string stampName = "Trailhead";

    [Header("Ranger")]
    public RangerAIClient aiClient;
    [TextArea(3, 6)]
    public string rangerPrompt = "The visitor just arrived at the Zion Canyon Trailhead. Give one fascinating fact about this location in 2 sentences.";

    [Header("To-Do Task (optional)")]
    [Tooltip("Set to -1 to not complete any task.")]
    public int taskIndexToComplete = -1;

    [Header("Indicator")]
    [Tooltip("Optionally assign a Indicator on this object to show before stamp is collected.")]
    public Indicator indicator;

    [Header("Visual Feedback")]
    [Tooltip("Optional particle effect to play when stamped.")]
    public ParticleSystem stampEffect;

    private bool collected = false;

    private void Start()
    {
        // If already collected (scene reload), hide indicator
        if (StampManager.Instance != null && StampManager.Instance.IsCollected(stampName))
        {
            collected = true;
            if (indicator != null) indicator.gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;
        if (!other.CompareTag("Player")) return;

        collected = true;

        // Collect the stamp
        if (StampManager.Instance != null)
            StampManager.Instance.CollectStamp(stampName);

        // Visual feedback
        if (stampEffect != null)
            stampEffect.Play();

        // Hide indicator
        if (indicator != null)
            indicator.gameObject.SetActive(false);

        // Complete to-do task
        if (taskIndexToComplete >= 0 && ToDoListManager.Instance != null)
        {
            if (ToDoListManager.Instance.CurrentTaskIndex == taskIndexToComplete)
                ToDoListManager.Instance.CompleteCurrentTask();
        }

        // Ranger speaks
        if (aiClient != null)
        {
            aiClient.AskRanger(rangerPrompt, reply =>
            {
                Debug.Log("[Ranger @ " + stampName + "] " + reply);
            });
        }
    }
}
