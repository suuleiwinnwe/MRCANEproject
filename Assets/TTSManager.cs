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
<<<<<<< Updated upstream
        Debug.Log($"🗣️ TTSManager: Preparing to speak text: {translatedText} in language: {languageCode}");

        // Ensure the language code is up-to-date
        string currentLanguage = MultiLanguageManager.Instance.CurrentLanguage;

<<<<<<< Updated upstream
=======
        Debug.Log($"🗣️ TTSManager: Preparing to speak text: {translatedText} in language: {currentLanguage}");

=======

        // Ensure the language code is up-to-date
        string currentLanguage = MultiLanguageManager.Instance.CurrentLanguage;

        Debug.Log($"🗣️ TTSManager: Preparing to speak text: {translatedText} in language: {currentLanguage}");

>>>>>>> Stashed changes
        //Stop any currently playing audio
        if (audioSource != null && audioSource.isPlaying) {
            audioSource.Stop(); 
        }

        
<<<<<<< Updated upstream
>>>>>>> Stashed changes
=======
>>>>>>> Stashed changes
        // Generate speech from the text
        Instance.StartCoroutine(GoogleTextToSpeech.SynthesizeSpeech(translatedText, languageCode, apiKey, clip =>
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
=======
            audioSource.clip = clip;
            audioSource.Play();
            Debug.Log($"🔊 TTSManager: Playback started in {currentLanguage}");
        }
        else
        {
            Debug.LogWarning($"⚠️ TTSManager: Failed to load clip for language: {currentLanguage}");
        }
    }));
>>>>>>> Stashed changes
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