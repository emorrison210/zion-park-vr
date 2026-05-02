using System.Collections;
using UnityEngine;
using BNG;

public class MenuPointerManager : MonoBehaviour
{
    [Header("=== POINTER OBJECTS ===")]
    [Tooltip("Drag in RightHandPointer")]
    public UIPointer rightPointer;

    [Tooltip("Drag in LeftHandPointer")]
    public UIPointer leftPointer;

    [Header("=== CONTROLLER INPUT ===")]
    [Tooltip("Input axis name for right trigger")]
    public string rightTriggerAxis = "RightTrigger";

    [Tooltip("Input axis name for left trigger")]
    public string leftTriggerAxis = "LeftTrigger";

    [Tooltip("How far trigger must be pressed to activate (0-1)")]
    [Range(0.1f, 0.9f)]
    public float triggerThreshold = 0.5f;

    private bool _rightActive = false;
    private bool _leftActive = false;

    void Start()
    {
        // both pointers off
        SetPointerActive(rightPointer, false);
        SetPointerActive(leftPointer, false);
    }

    void Update()
    {
        // Check right trigger
        float rightTrigger = GetTriggerValue(rightTriggerAxis);
        float leftTrigger  = GetTriggerValue(leftTriggerAxis);

        if (rightTrigger > triggerThreshold)
        {
            // Right trigger pressed — activate right, deactivate left
            if (!_rightActive)
            {
                SetPointerActive(rightPointer, true);
                SetPointerActive(leftPointer, false);
                _rightActive = true;
                _leftActive  = false;
            }
        }
        else if (leftTrigger > triggerThreshold)
        {
            // Left trigger pressed — activate left, deactivate right
            if (!_leftActive)
            {
                SetPointerActive(leftPointer, true);
                SetPointerActive(rightPointer, false);
                _leftActive  = true;
                _rightActive = false;
            }
        }
        else
        {
            _rightActive = false;
            _leftActive  = false;
        }
    }

    private float GetTriggerValue(string axisName)
    {
        try
        {
            return Input.GetAxis(axisName);
        }
        catch
        {
            return 0f;
        }
    }

    private void SetPointerActive(UIPointer pointer, bool active)
    {
        if (pointer == null) return;

        LineRenderer line = pointer.GetComponent<LineRenderer>();
        if (line != null)
            line.enabled = active;

        pointer.enabled = active;
    }
}
