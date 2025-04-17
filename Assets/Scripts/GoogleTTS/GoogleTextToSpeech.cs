using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;
using Newtonsoft.Json;
using System;

public class GoogleTextToSpeech : MonoBehaviour
{
    private const string TTS_API_URL = "https://texttospeech.googleapis.com/v1/text:synthesize?key=";

    [Serializable]
    private class Input
    {
        public string text;
    }

    [Serializable]
    private class Voice
    {
        public string languageCode;
        public string name; // Optional: "es-ES-Standard-A"
    }

    [Serializable]
    private class AudioConfig
    {
        public string audioEncoding = "MP3";
    }

    [Serializable]
    private class TTSRequest
    {
        public Input input;
        public Voice voice;
        public AudioConfig audioConfig;
    }

    [Serializable]
    private class TTSResponse
    {
        public string audioContent;
    }

    public static IEnumerator SynthesizeSpeech(string text, string languageCode, string apiKey, Action<AudioClip> onComplete)
    {
        var requestObj = new TTSRequest
        {
            input = new Input { text = text },
            voice = new Voice { languageCode = languageCode },
            audioConfig = new AudioConfig { audioEncoding = "MP3" }
        };

        string jsonBody = JsonConvert.SerializeObject(requestObj);
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);

        string requestUrl = TTS_API_URL + apiKey;
        Debug.Log($"📡 Sending request to: {requestUrl}");
        Debug.Log($"📤 JSON Body: {jsonBody}");

        UnityWebRequest request = new UnityWebRequest(requestUrl, "POST");
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            var response = JsonConvert.DeserializeObject<TTSResponse>(request.downloadHandler.text);
            byte[] audioData = Convert.FromBase64String(response.audioContent);

            string path = System.IO.Path.Combine(Application.persistentDataPath, "temp_speech.mp3");
            System.IO.File.WriteAllBytes(path, audioData);

            UnityWebRequest audioRequest = UnityWebRequestMultimedia.GetAudioClip("file://" + path, AudioType.MPEG);
            yield return audioRequest.SendWebRequest();

            if (audioRequest.result == UnityWebRequest.Result.Success)
            {
                AudioClip clip = DownloadHandlerAudioClip.GetContent(audioRequest);
                onComplete?.Invoke(clip);
            }
            else
            {
                Debug.LogError("❌ Failed to load audio clip: " + audioRequest.error);
                onComplete?.Invoke(null);
            }
        }
        else
        {
            Debug.LogError("❌ Google TTS API Error: " + request.error);
            onComplete?.Invoke(null);
        }
    }
}