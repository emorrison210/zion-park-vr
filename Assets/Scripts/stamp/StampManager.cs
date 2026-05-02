using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Singleton that tracks all collected trail stamps.
/// Attach to any persistent GameObject (e.g. a new empty called "StampManager").
/// </summary>
public class StampManager : MonoBehaviour
{
    public static StampManager Instance { get; private set; }

    [System.Serializable]
    public class Stamp
    {
        public string stampName;
        [TextArea(1, 2)]
        public string location;
        [HideInInspector] public bool collected = false;
    }

    [Header("Stamps (add one per trail stop)")]
    public List<Stamp> stamps = new List<Stamp>
    {
        new Stamp { stampName = "Trailhead",       location = "Zion Canyon Trailhead" },
        new Stamp { stampName = "Riverside Walk",  location = "Virgin River Overlook"  },
        new Stamp { stampName = "Scout Lookout",   location = "Scout Lookout Vista"    },
        new Stamp { stampName = "Angels Landing",  location = "Angels Landing Summit"  },
    };

    public UnityEvent<Stamp> onStampCollected;
    public UnityEvent onAllStampsCollected;

    public int CollectedCount
    {
        get
        {
            int count = 0;
            foreach (var s in stamps) if (s.collected) count++;
            return count;
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public bool CollectStamp(string stampName)
    {
        foreach (var s in stamps)
        {
            if (s.stampName == stampName && !s.collected)
            {
                s.collected = true;
                Debug.Log("[Stamps] Collected: " + stampName);
                onStampCollected?.Invoke(s);
                if (CollectedCount == stamps.Count)
                    onAllStampsCollected?.Invoke();
                return true;
            }
        }
        return false;
    }

    public bool IsCollected(string stampName)
    {
        foreach (var s in stamps)
            if (s.stampName == stampName) return s.collected;
        return false;
    }
}
