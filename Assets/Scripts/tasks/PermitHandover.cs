using UnityEngine;
using BNG;

/// <summary>
/// Place on an empty GameObject positioned near the permit checker's hand/body.
/// Add a Sphere Collider (Is Trigger) — when the player holds the permit and
/// releases it near this zone, the character speaks and the task completes.
///
/// SETUP:
///  1. Create an empty child of the Character → name it "PermitHandoverZone".
///  2. Position it near the character's outstretched hand (~chest height).
///  3. Add a Sphere Collider → Is Trigger → Radius 0.4.
///  4. Attach this script.
///  5. Assign Ai Client, Permit Object, and Task Index in Inspector.
/// </summary>
public class PermitHandover : MonoBehaviour
{
    [Header("References")]
    [Tooltip("The Permit GameObject in the scene.")]
    public GameObject permitObject;
    public RangerAIClient aiClient;

    [Header("Task")]
    [Tooltip("To-do task completed when permit is handed over. Set -1 to skip.")]
    public int taskIndexToComplete = -1;

    [Header("Dialogue")]
    [TextArea(2, 4)]
    public string handoverPrompt = "A visitor just handed you their trail permit to check before the Angels Landing hike. Say thank you warmly, tell them to enjoy the hike, and remind them to be careful on the chains in one or two sentences.";

    [Header("Permit Behaviour")]
    [Tooltip("Hide the permit after handing it over.")]
    public bool hidePermitAfterHandover = true;

    private bool hasBeenHandedOver = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasBeenHandedOver) return;

        // Check if the permit entered this zone
        if (permitObject == null) return;

        // Check if this collider belongs to the permit
        if (other.gameObject != permitObject &&
            other.transform.root.gameObject != permitObject) return;

        // Make sure permit is being held (not just flying through)
        Grabbable grab = permitObject.GetComponent<Grabbable>();
        if (grab == null || !grab.BeingHeld) return;

        AcceptPermit();
    }

    private void AcceptPermit()
    {
        hasBeenHandedOver = true;
        Debug.Log("[PermitHandover] Permit accepted!");

        // Drop and hide the permit
        if (permitObject != null)
        {
            Grabbable grab = permitObject.GetComponent<Grabbable>();
            if (grab != null && grab.BeingHeld)
                grab.DropItem(false, true);

            if (hidePermitAfterHandover)
                permitObject.SetActive(false);
        }

        // Complete to-do task
        if (taskIndexToComplete >= 0 && ToDoListManager.Instance != null &&
            ToDoListManager.Instance.CurrentTaskIndex == taskIndexToComplete)
        {
            ToDoListManager.Instance.CompleteCurrentTask();
        }

        // Character speaks
        if (aiClient != null)
        {
            aiClient.AskRanger(handoverPrompt, reply =>
                Debug.Log("[PermitChecker] " + reply));
        }
    }
}
