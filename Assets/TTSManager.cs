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

    public void Speak(string text, string languageCode, string apiKey)
{
    if (string.IsNullOrEmpty(languageCode))
    {
        Debug.LogError("❌ TTSManager: Invalid language code. Defaulting to 'en-US'.");
        languageCode = "en-US"; // Fallback to English
    }

    Debug.Log($"🗣️ TTSManager: Speaking in language '{languageCode}' with text: {text}");

    StopSpeaking(); // Optional: clear overlap
    Instance.StartCoroutine(GoogleTextToSpeech.SynthesizeSpeech(text, languageCode, apiKey, clip =>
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

