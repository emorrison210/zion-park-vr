using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class StarField : MonoBehaviour
{
    [Header("=== STAR SETTINGS ===")]
    public int starCount = 80;

    [Tooltip("The white dot sprite to use for stars (use Unity's default circle or a simple white dot)")]
    public Sprite starSprite;

    [Range(0.5f, 4f)]
    public float minSize = 1f;
    [Range(0.5f, 4f)]
    public float maxSize = 3f;

    [Header("=== SKY AREA ===")]
    [Tooltip("Stars will be placed within this fraction of screen height from the top")]
    [Range(0.1f, 0.6f)]
    public float skyHeightFraction = 0.45f;

    [Header("=== TWINKLE ===")]
    public float minTwinkleSpeed = 0.5f;
    public float maxTwinkleSpeed = 2f;

    private RectTransform _rect;

    void Start()
    {
        _rect = GetComponent<RectTransform>();
        StartCoroutine(SpawnStars());
    }

    private IEnumerator SpawnStars()
    {
        yield return null;

        float w = _rect.rect.width;
        float h = _rect.rect.height;

        for (int i = 0; i < starCount; i++)
        {
            GameObject star = new GameObject("Star_" + i);
            star.transform.SetParent(transform, false);

            Image img = star.AddComponent<Image>();
            img.color = new Color(1f, 1f, 1f, Random.Range(0.2f, 0.8f));
            if (starSprite != null)
                img.sprite = starSprite;

            RectTransform rt = star.GetComponent<RectTransform>();
            float size = Random.Range(minSize, maxSize);
            rt.sizeDelta = new Vector2(size, size);

            // place randomly in the sky region
            float x = Random.Range(-w * 0.5f, w * 0.5f);
            float y = Random.Range(h * 0.5f - h * skyHeightFraction, h * 0.5f);
            rt.anchoredPosition = new Vector2(x, y);

            // start twinkle coroutine
            float speed = Random.Range(minTwinkleSpeed, maxTwinkleSpeed);
            float startPhase = Random.Range(0f, Mathf.PI * 2f);
            float baseAlpha = Random.Range(0.2f, 0.7f);
            StartCoroutine(Twinkle(img, speed, startPhase, baseAlpha));
        }
    }

    private IEnumerator Twinkle(Image img, float speed, float phase, float baseAlpha)
    {
        while (img != null)
        {
            float t = Time.time * speed + phase;
            float alpha = baseAlpha + Mathf.Sin(t) * 0.3f;
            alpha = Mathf.Clamp01(alpha);

            Color c = img.color;
            c.a = alpha;
            img.color = c;

            yield return null;
        }
    }
}
