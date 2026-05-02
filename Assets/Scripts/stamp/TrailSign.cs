using System.Collections;
using UnityEngine;
using BNG;

public class TrailSign : MonoBehaviour
{
    [Header("Stamp")]
    [Tooltip("Must match the stampName in StampManager exactly.")]
    public string stampName = "Trailhead";

    [Header("Ranger Dialogue")]
    public RangerAIClient aiClient;
    [TextArea(3, 6)]
    public string rangerPrompt = "Give one fascinating fact about this Zion location in 2 sentences.";

    [Header("To-Do Task (optional)")]
    [Tooltip("Completes this task when sign activated. Set -1 to skip.")]
    public int taskIndexToComplete = -1;

    [Header("Audio Feedback")]
    public AudioSource stampSound;

    private bool playerInRange = false;
    private bool hasBeenActivated = false;
    private bool wasPressed = false;
    private InputBridge input;

    private void Start()
    {
        input = InputBridge.Instance;

        if (StampSequenceManager.Instance != null)
            StampSequenceManager.Instance.InitSign(this);
        else
            Debug.LogWarning("[TrailSign] StampSequenceManager not found!");

        if (StampManager.Instance != null && StampManager.Instance.IsCollected(stampName))
            hasBeenActivated = true;
    }

    private void Update()
    {
        if (!playerInRange || hasBeenActivated || input == null) return;

        bool isPressed = input.BButton;

        if (isPressed && !wasPressed)
            Activate();

        wasPressed = isPressed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = true;
        Debug.Log("[TrailSign] Player entered range of: " + stampName);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = false;
        wasPressed    = false;
    }

    private void Activate()
    {
        hasBeenActivated = true;
        Debug.Log("[TrailSign] Activated: " + stampName);

        // Collect stamp
        if (StampManager.Instance != null)
            StampManager.Instance.CollectStamp(stampName);

        // Audio
        if (stampSound != null)
            stampSound.Play();

        // Fire stamp sequence first (this may complete task 4)
        if (StampSequenceManager.Instance != null)
            StampSequenceManager.Instance.OnSignActivated(this);
        else
            Debug.LogWarning("[TrailSign] StampSequenceManager missing on activate!");

        // Complete this sign's own task one frame later so task 4 finishes first
        if (taskIndexToComplete >= 0)
            StartCoroutine(CompleteTaskNextFrame(taskIndexToComplete));

        // Ranger speaks
        if (aiClient != null)
            aiClient.AskRanger(rangerPrompt, reply =>
                Debug.Log("[Ranger @ " + stampName + "] " + reply));
        else
            Debug.LogWarning("[TrailSign] No AI Client on: " + stampName);
    }

    private IEnumerator CompleteTaskNextFrame(int taskIndex)
    {
        yield return null; // wait one frame so StampSequenceManager finishes first

        ToDoListManager mgr = ToDoListManager.Instance;
        if (mgr == null) yield break;

        if (mgr.CurrentTaskIndex == taskIndex)
        {
            mgr.CompleteCurrentTask();
            Debug.Log("[TrailSign] Completed task " + taskIndex);
        }
        else
        {
            Debug.LogWarning("[TrailSign] Task " + taskIndex + " not current — CurrentTaskIndex is " + mgr.CurrentTaskIndex);
        }
    }
}
