using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace MRCane.TTS
{
public static class GoogleTextToSpeech
{
    private const string TTS_API_URL = "https://texttospeech.googleapis.com/v1/text:synthesize?key=";

    // Map of language codes to voice names
    private static readonly Dictionary<string, string> LanguageVoiceMap = new Dictionary<string, string>
    {
        { "en-US", "en-US-Standard-B" }, // English (US)
        { "es-ES", "es-ES-Chirp3-HD-Aoede" }, // Spanish (Spain)
        { "cmn-CN", "cmn-CN-Chirp3-HD-Aoede" }, // Chinese (Mandarin)
        { "tr-TR", "tr-TR-Chirp3-HD-Aoede" }, // Turkish
        { "ru-RU", "ru-RU-Chirp3-HD-Aoede" },  // Russian
        { "fr-FR", "fr-FR-Chirp3-HD-Achernar" }, // French
        { "bn-IN", "bn-IN-Chirp3-HD-Aoede" }, // Bengali
        { "ar-XA", "ar-XA-Chirp3-HD-Achernar" } // Arabic
        // Add more languages as needed
    };

    [Serializable]
    private class Input
    {
        public string text;
    }

    [Serializable]
    private class Voice
    {
        public string languageCode;
        public string name; // Voice name (e.g., "es-ES-Chirp3-HD-Aoede")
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
        // Get the appropriate voice name for the language code
        string voiceName;
        if (LanguageVoiceMap.ContainsKey(languageCode))
        {
            voiceName = LanguageVoiceMap[languageCode];
        }
        else
        {
            Debug.LogWarning($"⚠️ No voice found for language code: {languageCode}. Using default voice.");
            voiceName = "en-US-Standard-B"; // Default voice
        }

        var requestObj = new TTSRequest
        {
            input = new Input { text = text },
            voice = new Voice { languageCode = languageCode, name = voiceName },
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

            AudioClip clip = null;

            if (audioRequest.result == UnityWebRequest.Result.Success)
            {
                try
                {
                    clip = DownloadHandlerAudioClip.GetContent(audioRequest);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"❌ Error processing audio request: {ex.Message}");
                }
            }
            else
            {
                Debug.LogError("❌ Failed to load audio clip: " + audioRequest.error);
            }

            onComplete?.Invoke(clip);
        }
        else
        {
            Debug.LogError($"❌ Google TTS API Error: {request.error}");
            Debug.LogError($"📥 Response: {request.downloadHandler.text}");
            onComplete?.Invoke(null);
        }
    }
}
}