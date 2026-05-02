using UnityEngine;
using UnityEngine.UI;

public class ParallaxLayer : MonoBehaviour
{
    [Header("=== PARALLAX SETTINGS ===")]
    [Tooltip("How strongly this layer reacts to mouse movement. " +
             "Back layers = small value (~5). Front layers = bigger value (~20).")]
    public float parallaxStrength = 10f;

    [Tooltip("How smoothly the layer follows. Lower = floatier, higher = snappier.")]
    public float smoothSpeed = 5f;

    private Vector2 _origin;
    private RectTransform _rect;

    void Start()
    {
        _rect = GetComponent<RectTransform>();
        _origin = _rect.anchoredPosition;
    }

    void Update()
    {
        Vector2 screen = new Vector2(Screen.width, Screen.height);
        Vector2 mouse  = (Vector2)Input.mousePosition - screen * 0.5f;
        Vector2 norm   = mouse / screen;

        Vector2 target = _origin + norm * parallaxStrength;

        _rect.anchoredPosition = Vector2.Lerp(_rect.anchoredPosition, target, Time.deltaTime * smoothSpeed);
    }
}
