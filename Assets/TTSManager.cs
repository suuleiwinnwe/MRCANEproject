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

    public void Speak(string translatedText, string languageCode, string apiKey)
    {
        // Always use the current language from MultiLanguageManager
        string currentLanguage = MultiLanguageManager.Instance.CurrentLanguage;
        
        Debug.Log($"🗣️ TTSManager: Preparing to speak text: '{translatedText}' in language: {currentLanguage}");

        // Stop any currently playing audio
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
            isSpeaking = false;
        }

        isSpeaking = true;

        // Generate speech from the text
        Instance.StartCoroutine(GoogleTextToSpeech.SynthesizeSpeech(translatedText, currentLanguage, apiKey, clip =>
        {
            if (clip != null)
            {
                audioSource.clip = clip;
                audioSource.Play();
                Debug.Log($"🔊 TTSManager: Playback started in {currentLanguage}");
            }
            else
            {
                isSpeaking = false;
                Debug.LogWarning($"⚠️ TTSManager: Failed to load clip for language: {currentLanguage}");
            }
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