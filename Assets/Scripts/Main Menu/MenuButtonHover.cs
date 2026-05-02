using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class MenuButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Header("=== REFERENCES ===")]
    [Tooltip("The label TextMeshPro component on this button")]
    public TextMeshProUGUI labelText;

    [Tooltip("The small horizontal accent line that slides in on hover")]
    public RectTransform accentLine;

    [Tooltip("The number text (01, 02...) on this button")]
    public TextMeshProUGUI numberText;

    [Tooltip("The subtle description text that fades in on hover")]
    public TextMeshProUGUI descText;

    [Tooltip("Optional left glow bar (vertical line on left side)")]
    public Image leftGlowBar;

    [Header("=== COLORS ===")]
    public Color normalColor      = new Color(0.996f, 0.953f, 0.776f, 0.7f);   // warm white
    public Color hoverColor       = new Color(0.996f, 0.953f, 0.776f, 1.0f);   // bright warm white
    public Color activeColor      = new Color(0.984f, 0.753f, 0.141f, 1.0f);   // gold
    public Color numberNormal     = new Color(0.984f, 0.753f, 0.141f, 0.4f);
    public Color numberHover      = new Color(0.984f, 0.753f, 0.141f, 1.0f);

    [Header("=== ANIMATION SETTINGS ===")]
    public float animSpeed        = 8f;
    public float slideSpeed       = 10f;
    public float accentLineWidth  = 32f;
    public float hoverShiftX      = 6f;

    [Header("=== MANAGER REFERENCE ===")]
    [Tooltip("Drag your MenuManager GameObject here")]
    public MainMenuManager menuManager;

    private bool  _isHovered     = false;
    private bool  _isActive      = false;
    private float _targetLineW   = 0f;
    private float _currentLineW  = 0f;
    private Vector2 _labelOrigin;
    private RectTransform _labelRect;
    private CanvasGroup _descGroup;

    void Start()
    {
        if (labelText != null)
        {
            _labelRect = labelText.GetComponent<RectTransform>();
            _labelOrigin = _labelRect.anchoredPosition;
        }

        if (accentLine != null)
        {
            Vector2 sz = accentLine.sizeDelta;
            sz.x = 0f;
            accentLine.sizeDelta = sz;
        }

        if (descText != null)
        {
            _descGroup = descText.GetComponent<CanvasGroup>();
            if (_descGroup == null)
                _descGroup = descText.gameObject.AddComponent<CanvasGroup>();
            _descGroup.alpha = 0f;
        }

        if (leftGlowBar != null)
        {
            Color c = leftGlowBar.color;
            c.a = 0f;
            leftGlowBar.color = c;
        }
    }

    void Update()
    {
        float dt = Time.deltaTime;

        _currentLineW = Mathf.Lerp(_currentLineW, _targetLineW, dt * slideSpeed);
        if (accentLine != null)
        {
            Vector2 sz = accentLine.sizeDelta;
            sz.x = _currentLineW;
            accentLine.sizeDelta = sz;
        }

        if (labelText != null)
        {
            Color target = _isActive ? activeColor : (_isHovered ? hoverColor : normalColor);
            labelText.color = Color.Lerp(labelText.color, target, dt * animSpeed);
        }

        if (numberText != null)
        {
            Color target = _isHovered ? numberHover : numberNormal;
            numberText.color = Color.Lerp(numberText.color, target, dt * animSpeed);
        }

        if (_labelRect != null)
        {
            float targetX = _isHovered ? _labelOrigin.x + hoverShiftX : _labelOrigin.x;
            Vector2 pos = _labelRect.anchoredPosition;
            pos.x = Mathf.Lerp(pos.x, targetX, dt * animSpeed);
            _labelRect.anchoredPosition = pos;
        }

        if (_descGroup != null)
        {
            float targetAlpha = _isHovered ? 1f : 0f;
            _descGroup.alpha = Mathf.Lerp(_descGroup.alpha, targetAlpha, dt * animSpeed);
        }

        if (leftGlowBar != null)
        {
            Color c = leftGlowBar.color;
            float targetA = _isHovered ? 1f : 0f;
            c.a = Mathf.Lerp(c.a, targetA, dt * animSpeed * 1.5f);
            leftGlowBar.color = c;
        }
    }

    public void OnPointerEnter(PointerEventData e)
    {
        _isHovered = true;
        _targetLineW = accentLineWidth;
        menuManager?.PlayHover();
    }

    public void OnPointerExit(PointerEventData e)
    {
        _isHovered = false;
        if (!_isActive)
            _targetLineW = 0f;
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (labelText != null)
            labelText.color = Color.white;
    }

    public void SetActive(bool active)
    {
        _isActive = active;
        _targetLineW = active ? accentLineWidth : (_isHovered ? accentLineWidth : 0f);
    }
}
