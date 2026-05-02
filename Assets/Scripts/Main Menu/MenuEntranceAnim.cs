using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MenuEntranceAnim : MonoBehaviour
{
    [Header("=== ANIMATION SETTINGS ===")]
    public float delay = 0f;
    public float duration = 0.7f;
    public float slideOffset = 20f;

    private CanvasGroup _cg;
    private RectTransform _rect;
    private Vector2 _targetPos;
    private bool _ready = false;

    void Awake()
    {
        _cg = GetComponent<CanvasGroup>();
        if (_cg == null)
            _cg = gameObject.AddComponent<CanvasGroup>();
        _cg.alpha = 0f;
    }

    void Start()
    {
        StartCoroutine(Init());
    }

    private IEnumerator Init()
    {
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(
            GetComponentInParent<RectTransform>()
        );

        for (int i = 0; i < 5; i++)
            yield return new WaitForEndOfFrame();

        _rect = GetComponent<RectTransform>();
        _targetPos = _rect.anchoredPosition;
        _ready = true;

        yield return StartCoroutine(AnimateIn());
    }

    private IEnumerator AnimateIn()
    {
        yield return new WaitForSeconds(delay);

        float t = 0f;
        Vector2 startPos = _targetPos + Vector2.down * slideOffset;
        _rect.anchoredPosition = startPos;

        while (t < duration)
        {
            t += Time.deltaTime;
            float eased = 1f - Mathf.Pow(1f - Mathf.Clamp01(t / duration), 3f);
            _cg.alpha = eased;
            _rect.anchoredPosition = Vector2.Lerp(startPos, _targetPos, eased);
            yield return null;
        }

        _cg.alpha = 1f;
        _rect.anchoredPosition = _targetPos;
    }
}
