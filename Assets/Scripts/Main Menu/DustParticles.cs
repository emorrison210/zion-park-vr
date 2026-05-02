using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DustParticles : MonoBehaviour
{
    [Header("=== PARTICLE SETTINGS ===")]
    public int particleCount = 20;
    public Sprite particleSprite;

    [Header("=== SIZE ===")]
    public float minSize = 2f;
    public float maxSize = 6f;

    [Header("=== SPEED ===")]
    public float minRiseSpeed = 20f;
    public float maxRiseSpeed = 60f;

    [Header("=== DRIFT ===")]
    public float driftAmount = 30f;

    [Header("=== SPAWN ZONE ===")]
    [Tooltip("Particles spawn in the bottom portion of the screen")]
    [Range(0.1f, 0.5f)]
    public float spawnHeightFraction = 0.35f;

    [Header("=== COLOR ===")]
    public Color particleColor = new Color(0.984f, 0.753f, 0.141f, 0.4f);

    private RectTransform _rect;

    void Start()
    {
        _rect = GetComponent<RectTransform>();
        StartCoroutine(InitParticles());
    }

    private IEnumerator InitParticles()
    {
        yield return null;

        for (int i = 0; i < particleCount; i++)
        {
            float startDelay = Random.Range(0f, 12f);
            StartCoroutine(ParticleLoop(startDelay));
        }
    }

    private IEnumerator ParticleLoop(float initialDelay)
    {
        yield return new WaitForSeconds(initialDelay);

        float w = _rect.rect.width;
        float h = _rect.rect.height;

        while (true)
        {
            // Create particle
            GameObject p = new GameObject("Dust");
            p.transform.SetParent(transform, false);

            Image img = p.AddComponent<Image>();
            img.color = new Color(particleColor.r, particleColor.g, particleColor.b, 0f);
            if (particleSprite != null)
                img.sprite = particleSprite;

            RectTransform rt = p.GetComponent<RectTransform>();
            float sz = Random.Range(minSize, maxSize);
            rt.sizeDelta = new Vector2(sz, sz);

            // Random spawn position in bottom region
            float startX = Random.Range(-w * 0.5f, w * 0.5f);
            float startY = Random.Range(-h * 0.5f, -h * 0.5f + h * spawnHeightFraction);
            rt.anchoredPosition = new Vector2(startX, startY);

            float speed = Random.Range(minRiseSpeed, maxRiseSpeed);
            float peakAlpha = Random.Range(0.1f, 0.45f);
            float driftX = Random.Range(-driftAmount, driftAmount);
            float totalDist = h * 1.2f;
            float duration = totalDist / speed;

            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float progress = t / duration;

                // Fade in, then fade out
                float alpha;
                if (progress < 0.1f)
                    alpha = Mathf.Lerp(0f, peakAlpha, progress / 0.1f);
                else if (progress > 0.85f)
                    alpha = Mathf.Lerp(peakAlpha, 0f, (progress - 0.85f) / 0.15f);
                else
                    alpha = peakAlpha;

                Color c = img.color;
                c.a = alpha;
                img.color = c;

                Vector2 pos = rt.anchoredPosition;
                pos.y = startY + progress * totalDist;
                pos.x = startX + Mathf.Sin(progress * Mathf.PI * 2f) * driftX;
                rt.anchoredPosition = pos;

                float scale = Mathf.Lerp(1f, 0.3f, progress);
                rt.localScale = Vector3.one * scale;

                yield return null;
            }

            Destroy(p);

            yield return new WaitForSeconds(Random.Range(0.5f, 3f));
        }
    }
}
