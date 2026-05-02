using TMPro;
using UnityEngine;

public class RangerBubbleUI : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public TMP_Text bubbleText;

    private bool inRange;
    private string status = "";

    public void SetInRange(bool value)
    {
        inRange = value;

        if (!inRange)
        {
            status = "";
            UpdateBubble();
        }
    }

    public void SetStatus(string newStatus)
    {
        status = newStatus ?? "";
        UpdateBubble();
    }

    void UpdateBubble()
    {
        if (!inRange)
        {
            canvasGroup.alpha = 0;
            return;
        }

        canvasGroup.alpha = 1;

        if (status == "Listening...")
            bubbleText.text = "🎤 Listening...";
        else if (status == "Thinking...")
            bubbleText.text = "⏳ Thinking...";
        else if (!string.IsNullOrEmpty(status))
            bubbleText.text = status;
        else
            bubbleText.text = "Hold V to speak";
    }
}