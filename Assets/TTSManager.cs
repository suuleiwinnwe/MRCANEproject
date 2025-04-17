using UnityEngine;
using System;
using System.Collections;

public class TTSManager : MonoBehaviour
{
    public static TTSManager Instance;

    private AudioSource audioSource;

    private void Awake()
    {
        // Singleton setup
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

    public void Speak(string text, string apiKey)
    {
        Debug.Log($"🗣️ TTSManager: Preparing to speak text: {text}");

        // Translate the text first
        MultiLanguageManager.Instance.StartCoroutine(MultiLanguageManager.Instance.TranslateText(text, MultiLanguageManager.Instance.CurrentLanguage, translatedText =>
        {
            Debug.Log($"🌐 TTSManager: Translated text: {translatedText}");

            // Generate speech from the translated text
            Instance.StartCoroutine(GoogleTextToSpeech.SynthesizeSpeech(translatedText, MultiLanguageManager.Instance.CurrentLanguage, apiKey, clip =>
            {
                if (clip != null)
                {
                    audioSource.clip = clip;
                    audioSource.Play();
                    Debug.Log("🔊 TTSManager: Playback started.");
                }
                else
                {
                    Debug.LogWarning("⚠️ TTSManager: Failed to load clip.");
                }
            }));
        }));
    }

    public void StopSpeaking()
    {
        if (audioSource != null && audioSource.isPlaying)
            audioSource.Stop();
    }

    public bool IsSpeaking()
    {
        return audioSource != null && audioSource.isPlaying;
    }
}

