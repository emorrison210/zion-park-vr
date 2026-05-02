using UnityEngine;
using BNG;

/// <summary>
/// Attach to TalkZone on ParkRangerNPC.
/// Ranger always speaks when player first walks up.
/// Hold A to talk via voice.
/// </summary>
public class RangerVoiceTrigger : MonoBehaviour
{
    public RangerVoiceClient voiceClient;
    public RangerAIClient aiClient;

    [Header("Intro")]
    [TextArea(2, 4)]
    [Tooltip("Prompt sent to AI for the opening greeting. Fallback used if no AI Client assigned.")]
    public string introPrompt = "Greet the visitor warmly, introduce yourself as Ranger Jake, and tell them they can hold the A button to ask you anything about Zion. Keep it to 2 sentences.";

    [TextArea(2, 4)]
    [Tooltip("Fallback line spoken if AI Client is not assigned.")]
    public string introFallback = "Howdy there! Welcome to Zion National Park! I'm Ranger Jake — hold A to talk to me anytime!";

    [Header("Task Completion")]
    [Tooltip("Task index completed when player first meets the ranger. Set -1 to skip.")]
    public int meetRangerTaskIndex = 0;

    private bool hasIntroduced = false;
    private bool taskCompleted = false;
    private bool wasHeld = false;
    private bool inRange = false;

    private InputBridge input;

    void Start()
    {
        input = InputBridge.Instance;
    }

    void Update()
    {
        if (!inRange || voiceClient == null || input == null) return;

        bool isHeld = input.AButton;

        if (isHeld && !wasHeld)
            voiceClient.StartRecording();

        if (!isHeld && wasHeld)
        {
            voiceClient.StopRecordingAndSend(
                transcript => Debug.Log("You said: " + transcript),
                reply => Debug.Log("Ranger: " + reply)
            );
        }

        wasHeld = isHeld;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        inRange = true;
        voiceClient?.bubbleUI?.SetInRange(true);

        // Always speak on first approach — no task gate
        if (!hasIntroduced)
        {
            hasIntroduced = true;
            PlayIntro();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        inRange   = false;
        wasHeld   = false;

        if (voiceClient != null && voiceClient.IsRecording)
            voiceClient.StopRecordingAndSend(t => { }, r => { });

        voiceClient?.bubbleUI?.SetInRange(false);
    }

    private void PlayIntro()
    {
        if (aiClient == null)
        {
            voiceClient?.bubbleUI?.SetStatus(introFallback);
            TryCompleteTask();
            return;
        }

        voiceClient?.bubbleUI?.SetStatus("...");
        aiClient.AskRanger(introPrompt, reply =>
        {
            Debug.Log("Ranger intro: " + reply);
            voiceClient?.bubbleUI?.SetStatus(reply);
            TryCompleteTask();
        });
    }

    private void TryCompleteTask()
    {
        if (taskCompleted || meetRangerTaskIndex < 0) return;

        ToDoListManager mgr = ToDoListManager.Instance;
        if (mgr == null) return;

        if (mgr.CurrentTaskIndex == meetRangerTaskIndex)
        {
            taskCompleted = true;
            mgr.CompleteCurrentTask();
            Debug.Log("[ToDoList] Met the Park Ranger — task complete!");
        }
    }
}
