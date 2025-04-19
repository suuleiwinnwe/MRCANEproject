using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

public static class GoogleTextToSpeech
{
    private const string TTS_API_URL = "https://texttospeech.googleapis.com/v1/text:synthesize?key=";

    // Updated voice mappings to use standard voices for better compatibility
    private static readonly Dictionary<string, string> LanguageVoiceMap = new Dictionary<string, string>
    {
        { "en-US", "en-US-Standard-B" },      // English (US)
        { "es-ES", "es-ES-Standard-A" },      // Spanish (Spain)
        { "cmn-CN", "cmn-CN-Standard-A" },    // Chinese (Mandarin)
        { "tr-TR", "tr-TR-Standard-A" },      // Turkish
        { "ru-RU", "ru-RU-Standard-A" }       // Russian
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
        public string name;
        public string ssmlGender = "NEUTRAL";  // Added gender parameter
    }

    [Serializable]
    private class AudioConfig
    {
        public string audioEncoding = "MP3";
        public double speakingRate = 1.0;      // Normal speaking rate
        public double pitch = 0.0;             // Default pitch
        public double volumeGainDb = 0.0;      // Default volume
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
    if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(languageCode) || string.IsNullOrEmpty(apiKey))
    {
        Debug.LogError(" Invalid parameters provided to SynthesizeSpeech");
        onComplete?.Invoke(null);
        yield break;
    }

    // Get the appropriate voice name for the language code
    if (!LanguageVoiceMap.TryGetValue(languageCode, out string voiceName))
    {
        Debug.LogWarning($" No voice found for language code: {languageCode}. Using default voice.");
        languageCode = "en-US";
        voiceName = LanguageVoiceMap[languageCode];
    }

    Debug.Log($"🗣️ Using voice: {voiceName} for language: {languageCode}");

    var requestObj = new TTSRequest
    {
        input = new Input { text = text },
        voice = new Voice 
        { 
            languageCode = languageCode,
            name = voiceName,
            ssmlGender = "NEUTRAL"
        },
        audioConfig = new AudioConfig 
        { 
            audioEncoding = "MP3",
            speakingRate = 1.0,
            pitch = 0.0,
            volumeGainDb = 0.0
        }
    };

    string jsonBody = JsonConvert.SerializeObject(requestObj);
    byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);

    string requestUrl = TTS_API_URL + apiKey;
    Debug.Log($"📡 Sending TTS request for text: '{text}' in {languageCode}");

    UnityWebRequest request = new UnityWebRequest(requestUrl, "POST");
    request.uploadHandler = new UploadHandlerRaw(bodyRaw);
    request.downloadHandler = new DownloadHandlerBuffer();
    request.SetRequestHeader("Content-Type", "application/json");

    yield return request.SendWebRequest();

    if (request.result == UnityWebRequest.Result.Success)
    {
        TTSResponse response = null;
        try
        {
            response = JsonConvert.DeserializeObject<TTSResponse>(request.downloadHandler.text);
        }
        catch (Exception ex)
        {
            Debug.LogError($" Error deserializing TTS response: {ex.Message}");
            onComplete?.Invoke(null);
            yield break;
        }

        if (response == null)
        {
            Debug.LogError(" TTS response is null");
            onComplete?.Invoke(null);
            yield break;
        }

        byte[] audioData = Convert.FromBase64String(response.audioContent);
        string path = System.IO.Path.Combine(Application.persistentDataPath, $"temp_speech_{languageCode}.mp3");
        System.IO.File.WriteAllBytes(path, audioData);
        Debug.Log($"💾 Audio file saved to: {path}");

        UnityWebRequest audioRequest = UnityWebRequestMultimedia.GetAudioClip("file://" + path, AudioType.MPEG);
        yield return audioRequest.SendWebRequest();

        if (audioRequest.result == UnityWebRequest.Result.Success)
        {
            AudioClip clip = DownloadHandlerAudioClip.GetContent(audioRequest);
            Debug.Log($" Successfully created audio clip for {languageCode}");
            onComplete?.Invoke(clip);
        }
        else
        {
            Debug.LogError($" Failed to load audio clip: {audioRequest.error}");
            onComplete?.Invoke(null);
        }

        audioRequest.Dispose();
    }
    else
    {
        Debug.LogError($" Google TTS API Error: {request.error}");
        Debug.LogError($" Response: {request.downloadHandler.text}");
        onComplete?.Invoke(null);
    }

    request.Dispose();
}
}