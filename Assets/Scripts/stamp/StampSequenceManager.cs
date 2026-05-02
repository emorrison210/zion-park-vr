using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Controls which trail sign's indicator is active at any given time.
/// Uses Indicator.Show()/Hide() so the sign itself never disappears.
/// </summary>
public class StampSequenceManager : MonoBehaviour
{
    public static StampSequenceManager Instance { get; private set; }

    [Header("Signs — drag all 8 in order")]
    public List<TrailSign> signs = new List<TrailSign>();

    [Header("Task Gate")]
    [Tooltip("First indicator shows once CurrentTaskIndex is >= this value. Set to book pickup task index + 1.")]
    public int unlockAfterTask = 3;

    [Header("Completion")]
    [Tooltip("To-do task completed after the LAST sign is activated. Set -1 to skip.")]
    public int completeTaskIndex = -1;

    private int currentIndex = 0;
    private bool unlocked = false;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        // Hide all indicators at start
        foreach (var sign in signs)
        {
            var ind = sign?.GetComponentInChildren<Indicator>(true);
            if (ind != null) ind.Hide();
        }

        CheckUnlock();
    }

    private void Update()
    {
        if (!unlocked) CheckUnlock();
    }

    private void CheckUnlock()
    {
        if (ToDoListManager.Instance == null) return;
        if (ToDoListManager.Instance.CurrentTaskIndex >= unlockAfterTask)
        {
            if (!unlocked)
            {
                unlocked = true;
                Debug.Log("[StampSequence] Unlocked — showing first sign indicator.");
                ShowIndicator(currentIndex);
            }
        }
    }

    public void OnSignActivated(TrailSign sign)
    {
        int index = signs.IndexOf(sign);
        if (index < 0 || index != currentIndex) return;

        HideIndicator(currentIndex);
        currentIndex++;

        if (currentIndex < signs.Count)
        {
            Debug.Log("[StampSequence] Moving to sign " + currentIndex + ": " + signs[currentIndex].stampName);
            ShowIndicator(currentIndex);
        }
        else
        {
            Debug.Log("[StampSequence] All signs collected!");
            if (completeTaskIndex >= 0 && ToDoListManager.Instance != null &&
                ToDoListManager.Instance.CurrentTaskIndex == completeTaskIndex)
            {
                ToDoListManager.Instance.CompleteCurrentTask();
            }
        }
    }

    public void InitSign(TrailSign sign)
    {
        // All signs start hidden — Start() and CheckUnlock() handle first one
        var ind = sign?.GetComponentInChildren<Indicator>(true);
        if (ind != null) ind.Hide();
    }

    private void ShowIndicator(int index)
    {
        if (index >= signs.Count) return;
        var ind = signs[index]?.GetComponentInChildren<Indicator>(true);
        if (ind != null)
        {
            ind.Show();
            Debug.Log("[StampSequence] Showing indicator: " + signs[index].stampName);
        }
        else
            Debug.LogWarning("[StampSequence] No Indicator found on: " + signs[index]?.stampName);
    }

    private void HideIndicator(int index)
    {
        if (index >= signs.Count) return;
        var ind = signs[index]?.GetComponentInChildren<Indicator>(true);
        if (ind != null) ind.Hide();
    }
}
