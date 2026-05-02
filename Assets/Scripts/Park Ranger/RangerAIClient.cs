using System;
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class RangerAIClient : MonoBehaviour
{
    public string endpointUrl = "http://localhost:5000/ranger";

    [Header("Audio — drag this character's own AudioSource here")]
    public AudioSource rangerSpeaker;

    [Serializable]
    public class RangerRequest
    {
        public string message;
        public string location;
        public string tone;
    }

    [Serializable]
    private class RangerResponse
    {
        public string reply;
        public string audioBase64;
        public string audioFormat;
        public string error;
    }

    /// <summary>
    /// Ask the ranger something. onReply is called with the text reply.
    /// Audio plays automatically through rangerSpeaker.
    /// </summary>
    public void AskRanger(string question, Action<string> onReply)
    {
        StartCoroutine(Post(question, onReply));
    }

    IEnumerator Post(string question, Action<string> onReply)
    {
        RangerRequest reqObj = new RangerRequest
        {
            message  = question,
            location = "Zion National Park",
            tone     = "friendly ranger"
        };

        string json = JsonUtility.ToJson(reqObj);

        using UnityWebRequest req = new UnityWebRequest(endpointUrl, "POST");
        byte[] body = Encoding.UTF8.GetBytes(json);

        req.uploadHandler   = new UploadHandlerRaw(body);
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");

        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("[RangerAI] Request failed: " + req.error);
            onReply?.Invoke("(error) " + req.error);
            yield break;
        }

        RangerResponse resp = JsonUtility.FromJson<RangerResponse>(req.downloadHandler.text);

        if (!string.IsNullOrEmpty(resp.error))
        {
            Debug.LogError("[RangerAI] Server error: " + resp.error);
            onReply?.Invoke("(server error)");
            yield break;
        }

        // Fire text callback
        onReply?.Invoke(resp.reply);
        Debug.Log("[RangerAI] Reply: " + resp.reply);

        // Play audio
        if (!string.IsNullOrEmpty(resp.audioBase64))
        {
            Debug.Log("[RangerAI] Audio received, playing on: " +
                      (rangerSpeaker != null ? rangerSpeaker.gameObject.name : "NULL — no AudioSource assigned!"));
            yield return StartCoroutine(PlayAudio(resp.audioBase64));
        }
        else
        {
            Debug.LogWarning("[RangerAI] No audioBase64 in response — server may not be returning TTS.");
        }
    }

    private IEnumerator PlayAudio(string audioBase64)
    {
        if (rangerSpeaker == null)
        {
            Debug.LogError("[RangerAI] rangerSpeaker is NULL — drag an AudioSource into the Ranger Speaker slot!");
            yield break;
        }

        byte[] mp3Bytes;
        try
        {
            mp3Bytes = Convert.FromBase64String(audioBase64);
        }
        catch (Exception e)
        {
            Debug.LogError("[RangerAI] Failed to decode audio base64: " + e.Message);
            yield break;
        }

        string path = Path.Combine(Application.temporaryCachePath, "ranger_chat_reply.mp3");
        File.WriteAllBytes(path, mp3Bytes);
        Debug.Log("[RangerAI] Audio written to: " + path);

        using UnityWebRequest audioReq = UnityWebRequestMultimedia.GetAudioClip(
            "file://" + path, AudioType.MPEG);

        yield return audioReq.SendWebRequest();

        if (audioReq.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("[RangerAI] Audio load failed: " + audioReq.error);
            yield break;
        }

        AudioClip clip = DownloadHandlerAudioClip.GetContent(audioReq);

        if (clip == null)
        {
            Debug.LogError("[RangerAI] AudioClip is null after loading.");
            yield break;
        }

        rangerSpeaker.Stop();
        rangerSpeaker.clip = clip;
        rangerSpeaker.Play();
        Debug.Log("[RangerAI] Playing clip, length: " + clip.length + "s");
    }
}