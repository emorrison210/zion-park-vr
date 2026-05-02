using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

public class RangerVoiceClient : MonoBehaviour
{
    [Header("Backend")]
    public string voiceEndpointUrl = "http://localhost:5000/voice";

    [Header("Audio Playback")]
    public AudioSource rangerSpeaker;

    [Header("Recording")]
    public int sampleRate = 16000;
    public float maxRecordSeconds = 3.5f;
    public string preferredMicContains = "Oculus";

    [Header("UI")]
    public RangerBubbleUI bubbleUI;

    [Header("Debug")]
    public bool logMicDevices = false;
    public bool logAmplitude = false;
    public float silenceThreshold = 0.003f;

    private AudioClip recording;
    private bool isRecording;
    private string micDevice;

    [Serializable]
    private class VoiceJsonResponse
    {
        public string transcript;
        public string replyText;
        public string audioBase64;
        public string audioFormat;
        public string error;
    }

    public bool IsRecording => isRecording;

    // START RECORDING
    public void StartRecording()
    {
        if (isRecording) return;

        if (Microphone.devices.Length == 0)
        {
            Debug.LogError("No microphone detected.");
            bubbleUI?.SetStatus("No microphone detected.");
            return;
        }

        if (logMicDevices)
        {
            Debug.Log("---- Microphone.devices ----");
            foreach (var d in Microphone.devices)
                Debug.Log("Mic device: " + d);
        }

        micDevice = PickMicDevice();
        Debug.Log("Using mic: " + micDevice);

        bubbleUI?.SetStatus("Listening...");

        isRecording = true;
        recording = Microphone.Start(micDevice, false, Mathf.CeilToInt(maxRecordSeconds), sampleRate);
    }

    // STOP RECORDING
    public void StopRecordingAndSend(Action<string> onTranscript, Action<string> onReplyText)
    {
        if (!isRecording) return;

        int pos = Microphone.GetPosition(micDevice);
        Microphone.End(micDevice);
        isRecording = false;

        if (pos <= 0)
        {
            onTranscript?.Invoke("(no audio captured)");
            onReplyText?.Invoke("(no audio captured)");
            bubbleUI?.SetStatus("No audio captured.");
            return;
        }

        bubbleUI?.SetStatus("Thinking...");

        float[] samples = new float[recording.samples * recording.channels];
        recording.GetData(samples, 0);

        int trimmedSamples = pos * recording.channels;
        float[] trimmed = new float[trimmedSamples];
        Array.Copy(samples, trimmed, trimmedSamples);

        AudioClip clip = AudioClip.Create("mic_raw", pos, recording.channels, recording.frequency, false);
        clip.SetData(trimmed, 0);

        clip = ForceMono(clip);

        if (logAmplitude)
        {
            float maxAmp = GetMaxAmplitude(clip);
            Debug.Log($"Mic clip length={clip.length:F2}s maxAmplitude={maxAmp:F4}");

            if (maxAmp < silenceThreshold)
            {
                onReplyText?.Invoke("(mic looks silent)");
                bubbleUI?.SetStatus("Mic looks silent.");
            }
        }

        byte[] wav = WavUtility.FromAudioClip(clip);

        StartCoroutine(PostWavGetJson(wav, onTranscript, onReplyText));
    }

    // SEND AUDIO TO SERVER
    private IEnumerator PostWavGetJson(byte[] wav, Action<string> onTranscript, Action<string> onReplyText)
    {
        using var req = new UnityWebRequest(voiceEndpointUrl, "POST");

        req.uploadHandler = new UploadHandlerRaw(wav);
        req.downloadHandler = new DownloadHandlerBuffer();

        req.SetRequestHeader("Content-Type", "audio/wav");
        req.SetRequestHeader("Accept", "application/json");

        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Voice request failed: " + req.error);
            bubbleUI?.SetStatus("Request failed.");
            yield break;
        }

        string json = req.downloadHandler.text;

        VoiceJsonResponse payload = JsonUtility.FromJson<VoiceJsonResponse>(json);

        if (!string.IsNullOrEmpty(payload.error))
        {
            Debug.LogError("Server error: " + payload.error);
            bubbleUI?.SetStatus("Server error.");
            yield break;
        }

        onTranscript?.Invoke(payload.transcript);
        onReplyText?.Invoke(payload.replyText);

        if (string.IsNullOrEmpty(payload.audioBase64))
        {
            bubbleUI?.SetStatus("No audio returned.");
            yield break;
        }

        byte[] mp3Bytes = Convert.FromBase64String(payload.audioBase64);

        string path = Path.Combine(Application.temporaryCachePath, "ranger_reply.mp3");

        File.WriteAllBytes(path, mp3Bytes);

        using UnityWebRequest audioReq = UnityWebRequestMultimedia.GetAudioClip("file://" + path, AudioType.MPEG);

        yield return audioReq.SendWebRequest();

        if (audioReq.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Audio load failed: " + audioReq.error);
            bubbleUI?.SetStatus("Audio load failed.");
            yield break;
        }

        AudioClip replyClip = DownloadHandlerAudioClip.GetContent(audioReq);

        if (rangerSpeaker != null && replyClip != null)
        {
            rangerSpeaker.Stop();
            rangerSpeaker.clip = replyClip;
            rangerSpeaker.Play();

            bubbleUI?.SetStatus("");
        }
    }

    // PICK MIC
    private string PickMicDevice()
    {
        if (!string.IsNullOrEmpty(preferredMicContains))
        {
            foreach (var d in Microphone.devices)
            {
                if (d.IndexOf(preferredMicContains, StringComparison.OrdinalIgnoreCase) >= 0)
                    return d;
            }
        }

        return Microphone.devices[0];
    }

    // GET MAX AMPLITUDE
    private float GetMaxAmplitude(AudioClip clip)
    {
        float[] data = new float[clip.samples * clip.channels];
        clip.GetData(data, 0);

        float max = 0;

        for (int i = 0; i < data.Length; i++)
        {
            float a = Mathf.Abs(data[i]);
            if (a > max) max = a;
        }

        return max;
    }

    // FORCE MONO
    private AudioClip ForceMono(AudioClip clip)
    {
        if (clip.channels == 1) return clip;

        float[] stereo = new float[clip.samples * clip.channels];
        clip.GetData(stereo, 0);

        float[] mono = new float[clip.samples];

        for (int i = 0; i < clip.samples; i++)
        {
            float sum = 0;
            for (int c = 0; c < clip.channels; c++)
                sum += stereo[i * clip.channels + c];

            mono[i] = sum / clip.channels;
        }

        AudioClip monoClip = AudioClip.Create("mono", clip.samples, 1, clip.frequency, false);
        monoClip.SetData(mono, 0);

        return monoClip;
    }
}