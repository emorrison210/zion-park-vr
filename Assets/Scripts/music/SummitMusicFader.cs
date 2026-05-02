using UnityEngine;

/// <summary>
/// Place on any GameObject near the summit (e.g. the Angels Landing Summit sign).
/// Fades music in as the player gets closer, fades out as they walk away.
///
/// SETUP:
///  1. Add an AudioSource to this GameObject.
///     - Set your music clip in the AudioSource.
///     - Check Loop.
///     - Set Volume to 0.
///     - Uncheck Play On Awake.
///     - Set Spatial Blend to 0 (2D — so it's not positional, just ambient).
///  2. Attach this script.
///  3. Assign the AudioSource and Player in the Inspector.
///  4. Adjust Start Distance and Full Volume Distance.
/// </summary>
public class SummitMusicFader : MonoBehaviour
{
    [Header("References")]
    public AudioSource musicSource;
    [Tooltip("Drag CameraRig here.")]
    public Transform player;

    [Header("Distance Settings")]
    [Tooltip("Music starts playing (very quietly) when player is within this distance.")]
    public float startDistance = 80f;
    [Tooltip("Music reaches full volume when player is within this distance.")]
    public float fullVolumeDistance = 20f;

    [Header("Volume")]
    [Tooltip("Maximum volume the music reaches at full distance.")]
    public float maxVolume = 0.8f;
    [Tooltip("How smoothly the volume changes. Lower = smoother.")]
    public float fadeSpeed = 1f;

    private float targetVolume = 0f;

    private void Start()
    {
        if (musicSource == null)
            musicSource = GetComponent<AudioSource>();

        if (player == null)
        {
            var go = GameObject.FindWithTag("Player");
            if (go != null) player = go.transform;
        }

        if (musicSource != null)
        {
            musicSource.volume = 0f;
            musicSource.loop   = true;
            musicSource.Play();  // starts silent, volume controlled by this script
        }
    }

    private void Update()
    {
        if (musicSource == null || player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist >= startDistance)
        {
            targetVolume = 0f;
        }
        else if (dist <= fullVolumeDistance)
        {
            targetVolume = maxVolume;
        }
        else
        {
            // Lerp between 0 and maxVolume based on how close they are
            float t = 1f - ((dist - fullVolumeDistance) / (startDistance - fullVolumeDistance));
            targetVolume = Mathf.Clamp01(t) * maxVolume;
        }

        // Smoothly move toward target volume
        musicSource.volume = Mathf.MoveTowards(musicSource.volume, targetVolume,
            fadeSpeed * Time.deltaTime);
    }
}
