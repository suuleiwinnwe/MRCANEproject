using UnityEngine;
using System;
using System.Collections;

public class TTSManager : MonoBehaviour
{
    public static TTSManager Instance;
    private AudioSource audioSource;
    private bool isSpeaking = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // public void Speak(string translatedText, string languageCode, string apiKey)
    // {
    //     if (isSpeaking)
    //     {
    //         Debug.LogWarning("⚠️ TTSManager: Already speaking, stopping current speech.");
    //         StopSpeaking();
    //     }

    //     // Always use the current language from MultiLanguageManager
    //     string currentLanguage = MultiLanguageManager.Instance.CurrentLanguage;

    //     Debug.Log($"🗣️ TTSManager: Preparing to speak text: '{translatedText}' in language: {currentLanguage}");

    //     isSpeaking = true;

    //     // Generate speech from the text using the current language
    //     Instance.StartCoroutine(GoogleTextToSpeech.SynthesizeSpeech(translatedText, currentLanguage, apiKey, clip =>
    //     {
    //         if (clip != null)
    //         {
    //             if (audioSource != null)
    //             {
    //                 audioSource.clip = clip;
    //                 audioSource.Play();
    //                 Debug.Log($"🔊 TTSManager: Playback started in {currentLanguage}");
    //             }
    //             else
    //             {
    //                 Debug.LogError("❌ TTSManager: AudioSource is null");
    //             }
    //         }
    //         else
    //         {
    //             Debug.LogWarning($"⚠️ TTSManager: Failed to load clip for language: {currentLanguage}");
    //         }
    //         isSpeaking = false;
    //     }));
    // }

    public void Speak(string translatedText, string languageCode, string apiKey)
    {
        if (isSpeaking)
        {
            Debug.LogWarning("⚠️ TTSManager: Already speaking, stopping current speech.");
            StopSpeaking();
        }

        // Always use the current language from MultiLanguageManager
        string currentLanguage = MultiLanguageManager.Instance.CurrentLanguage;

        // 🛠 FIX: Map short language codes to full codes for Google TTS
        if (currentLanguage == "en") currentLanguage = "en-US";
        else if (currentLanguage == "tr") currentLanguage = "tr-TR";
        else if (currentLanguage == "es") currentLanguage = "es-ES";
        else if (currentLanguage == "zh") currentLanguage = "cmn-CN";
        else if (currentLanguage == "ru") currentLanguage = "ru-RU";

        Debug.Log($"🗣️ TTSManager: Preparing to speak text: '{translatedText}' in language: {currentLanguage}");

        isSpeaking = true;

        // Generate speech from the text using the fixed currentLanguage
        Instance.StartCoroutine(GoogleTextToSpeech.SynthesizeSpeech(translatedText, currentLanguage, apiKey, clip =>
        {
            if (clip != null)
            {
                if (audioSource != null)
                {
                    audioSource.clip = clip;
                    audioSource.Play();
                    Debug.Log($"🔊 TTSManager: Playback started in {currentLanguage}");
                }
                else
                {
                    Debug.LogError("❌ TTSManager: AudioSource is null");
                }
            }
            else
            {
                Debug.LogWarning($"⚠️ TTSManager: Failed to load clip for language: {currentLanguage}");
            }
            isSpeaking = false;
        }));
    }


    public void StopSpeaking()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
            isSpeaking = false;
            Debug.Log("🔇 TTSManager: Playback stopped");
        }
    }

    public bool IsSpeaking()
    {
        return isSpeaking && audioSource != null && audioSource.isPlaying;
    }
}