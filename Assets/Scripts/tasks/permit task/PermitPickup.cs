using UnityEngine;
using BNG;

/// <summary>
/// Attach to the Permit GameObject.
/// Completes "pick up permit" task on first grab.
/// Completes "pocket the permit" task when snapped into the pocket holster.
///
/// SETUP:
///  1. Attach this to the Permit object alongside a Grabbable component.
///  2. Set Pick Up Task Index to the to-do task for picking it up.
///  3. Set Pocket Task Index to the to-do task for pocketing it.
///  4. On the Grabbable component, wire the onGrab event to PermitPickup.OnPermitGrabbed.
///  5. On the PocketHolster SnapZone, wire the OnSnapEvent to PermitPickup.OnPermitPocketed.
/// </summary>
public class PermitPickup : MonoBehaviour
{
    [Header("Task Indices")]
    [Tooltip("To-Do task index completed when player first picks up the permit.")]
    public int pickUpTaskIndex = 1;

    [Tooltip("To-Do task index completed when player snaps permit into pocket holster.")]
    public int pocketTaskIndex = 2;

    [Header("Optional Ranger Comment on Pickup")]
    [Tooltip("If assigned, ranger will speak when permit is first grabbed.")]
    public RangerAIClient aiClient;

    [Tooltip("What the ranger says when you pick up the permit.")]
    [TextArea(2, 3)]
    public string rangerPickupPrompt = "The visitor just picked up their permit. Give a one-sentence reminder about keeping it accessible on the trail.";

    private bool hasBeenPickedUp = false;
    private bool hasBeenPocketed = false;

    /// <summary>Wire this to the Grabbable's onGrab UnityEvent in the Inspector.</summary>
    public void OnPermitGrabbed()
    {
        if (hasBeenPickedUp) return;
        hasBeenPickedUp = true;

        Debug.Log("[Permit] Picked up!");

        // Complete pick-up task
        ToDoListManager mgr = ToDoListManager.Instance;
        if (mgr != null && mgr.CurrentTaskIndex == pickUpTaskIndex)
            mgr.CompleteCurrentTask();

        // Optional ranger comment
        if (aiClient != null)
        {
            aiClient.AskRanger(rangerPickupPrompt, reply =>
            {
                Debug.Log("[Ranger] " + reply);
            });
        }
    }

    /// <summary>Wire this to the PocketHolster SnapZone's OnSnapEvent in the Inspector.</summary>
    public void OnPermitPocketed()
    {
        if (hasBeenPocketed) return;
        hasBeenPocketed = true;

        Debug.Log("[Permit] Pocketed!");

        ToDoListManager mgr = ToDoListManager.Instance;
        if (mgr != null && mgr.CurrentTaskIndex == pocketTaskIndex)
            mgr.CompleteCurrentTask();
    }
}
