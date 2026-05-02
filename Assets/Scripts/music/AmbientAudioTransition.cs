using System.Collections;
using UnityEngine;

public class AmbientAudioTransition : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource fromAudio;
    public AudioSource toAudio;

    [Header("Crossfade Settings")]
    public float crossfadeDuration = 3f;
    public float windTargetVolume = 0.8f;

    [Header("Reverse on Exit")]
    public bool reverseOnExit = true;

    // Track how many Player colliders are inside so we only
    // crossfade once when entering and once when fully exiting
    private int playerCollidersInside = 0;
    private bool isWindActive = false;
    private Coroutine currentFade;

    private void Start()
    {
        if (toAudio != null)
        {
            toAudio.volume = 0f;
            if (!toAudio.isPlaying)
                toAudio.Play();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerCollidersInside++;

        // Only trigger crossfade on first Player collider entering
        if (playerCollidersInside == 1 && !isWindActive)
        {
            isWindActive = true;
            Debug.Log("[AudioTrigger] Crossfading to wind.");
            if (currentFade != null) StopCoroutine(currentFade);
            currentFade = StartCoroutine(Crossfade(fromAudio, toAudio, windTargetVolume));
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerCollidersInside = Mathf.Max(0, playerCollidersInside - 1);

        // Only reverse when ALL Player colliders have exited
        if (playerCollidersInside == 0 && isWindActive && reverseOnExit)
        {
            isWindActive = false;
            Debug.Log("[AudioTrigger] Crossfading back to birds.");
            float birdsVolume = 0.8f;
            if (currentFade != null) StopCoroutine(currentFade);
            currentFade = StartCoroutine(Crossfade(toAudio, fromAudio, birdsVolume));
        }
    }

    private IEnumerator Crossfade(AudioSource fadeOut, AudioSource fadeIn, float fadeInTarget)
    {
        float startFadeOutVolume = fadeOut != null ? fadeOut.volume : 0f;
        float startFadeInVolume  = fadeIn  != null ? fadeIn.volume  : 0f;
        float timer = 0f;

        while (timer < crossfadeDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / crossfadeDuration);

            if (fadeOut != null) fadeOut.volume = Mathf.Lerp(startFadeOutVolume, 0f, t);
            if (fadeIn  != null) fadeIn.volume  = Mathf.Lerp(startFadeInVolume, fadeInTarget, t);

            yield return null;
        }

        if (fadeOut != null) fadeOut.volume = 0f;
        if (fadeIn  != null) fadeIn.volume  = fadeInTarget;
    }
}
