using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ToDoListManager : MonoBehaviour
{
    public static ToDoListManager Instance { get; private set; }

    [System.Serializable]
    public class ToDoTask
    {
        [TextArea(1, 3)]
        public string taskDescription = "New Task";
        [HideInInspector] public bool isCompleted = false;
    }

    public List<ToDoTask> tasks = new List<ToDoTask>
    {
        new ToDoTask { taskDescription = "Meet the Park Ranger" },
        new ToDoTask { taskDescription = "Pick up the map from the kiosk" },
        new ToDoTask { taskDescription = "Visit the first landmark" },
        new ToDoTask { taskDescription = "Collect all 3 park tokens" },
        new ToDoTask { taskDescription = "Return to the main plaza" },
    };

    public UnityEvent onTaskCompleted;
    public UnityEvent onAllTasksCompleted;

    public int CurrentTaskIndex { get; private set; }

    public bool AllCompleted
    {
        get { return CurrentTaskIndex >= tasks.Count; }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void CompleteCurrentTask()
    {
        if (AllCompleted) return;
        tasks[CurrentTaskIndex].isCompleted = true;
        CurrentTaskIndex++;
        if (onTaskCompleted != null) onTaskCompleted.Invoke();
        if (AllCompleted && onAllTasksCompleted != null) onAllTasksCompleted.Invoke();
    }

    public float GetProgressNormalized()
    {
        if (tasks.Count == 0) return 1f;
        return (float)CurrentTaskIndex / tasks.Count;
    }

    public string GetProgressText()
    {
        return CurrentTaskIndex + " / " + tasks.Count;
    }
}
