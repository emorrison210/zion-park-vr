using UnityEngine;

/// <summary>
/// Drop this on any GameObject with a Trigger Collider.
/// When the player enters for the first time, the AI Ranger speaks
/// the fact defined in `rangerPrompt` — automatically, no button press needed.
///
/// SETUP PER STOPPING POINT:
///   1. Create an empty GameObject at your desired trail spot.
///   2. Add a SphereCollider (or BoxCollider), tick "Is Trigger", set radius ~2–3m.
///   3. Add this script.
///   4. Drag your RangerAIClient into the `aiClient` slot.
///   5. Write a specific prompt in `rangerPrompt`.
///   6. Optionally set `taskIndexToComplete` if this stop advances the to-do list.
/// </summary>
public class TrailStoppingPoint : MonoBehaviour
{
    [Header("Ranger AI")]
    [Tooltip("Drag the GameObject that has RangerAIClient attached.")]
    public RangerAIClient aiClient;

    [Header("Stopping Point Content")]
    [Tooltip("Name shown in debug logs and optionally on a future UI label.")]
    public string stopName = "Trail Stop";

    [TextArea(3, 6)]
    [Tooltip("The exact prompt sent to the AI Ranger when the player enters this zone.")]
    public string rangerPrompt =
        "You are standing at a scenic overlook in Zion National Park. " +
        "Share one fascinating geological fact about the sandstone cliffs in 2 sentences. " +
        "Be specific, vivid, and enthusiastic.";

    [Header("Task Completion (optional)")]
    [Tooltip("Set to the task index this stop should complete. -1 = no task completion.")]
    public int taskIndexToComplete = -1;

    [Header("Cooldown / Repeat")]
    [Tooltip("If true, this stop can only ever fire once per game session. " +
             "If false, it resets after the player exits and re-enters.")]
    public bool triggerOnceOnly = true;

    // ── state ─────────────────────────────────────────────────────────────────
    private bool hasTriggered = false;
    private bool taskCompleted = false;

    // ── trigger ───────────────────────────────────────────────────────────────
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (hasTriggered && triggerOnceOnly)
            return;

        hasTriggered = true;
        FireRangerFact();
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        // Allow re-trigger on re-entry if not once-only
        if (!triggerOnceOnly)
            hasTriggered = false;
    }

    // ── core logic ────────────────────────────────────────────────────────────
    private void FireRangerFact()
    {
        if (aiClient == null)
        {
            Debug.LogWarning($"[TrailStop: {stopName}] No RangerAIClient assigned!");
            return;
        }

        Debug.Log($"[TrailStop: {stopName}] Player entered — asking ranger...");

        aiClient.AskRanger(rangerPrompt, reply =>
        {
            Debug.Log($"[TrailStop: {stopName}] Ranger said: {reply}");
            TryCompleteTask();
        });
    }

    private void TryCompleteTask()
    {
        if (taskIndexToComplete < 0 || taskCompleted) return;

        ToDoListManager mgr = ToDoListManager.Instance;
        if (mgr == null) return;

        if (mgr.CurrentTaskIndex == taskIndexToComplete)
        {
            taskCompleted = true;
            mgr.CompleteCurrentTask();
            Debug.Log($"[TrailStop: {stopName}] Task {taskIndexToComplete} completed!");
        }
    }

    // ── editor gizmo: show the trigger zone visually in Scene view ────────────
    void OnDrawGizmos()
    {
        Gizmos.color = new Color(0.2f, 0.9f, 0.4f, 0.25f);
        SphereCollider sc = GetComponent<SphereCollider>();
        BoxCollider    bc = GetComponent<BoxCollider>();

        if (sc != null)
            Gizmos.DrawSphere(transform.position, sc.radius * transform.lossyScale.x);
        else if (bc != null)
            Gizmos.DrawCube(transform.position + bc.center, Vector3.Scale(bc.size, transform.lossyScale));
        else
            Gizmos.DrawWireSphere(transform.position, 1.5f); // fallback

        Gizmos.color = new Color(0.2f, 0.9f, 0.4f, 0.9f);
        UnityEditor.Handles.Label(transform.position + Vector3.up * 1.8f, stopName);
    }
}
