using System;
using UnityEngine;

public class TranslationHelper : MonoBehaviour
{
    public static TranslationHelper Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Translate text to the current language and speak it aloud.
    /// </summary>
    public void TranslateAndSpeak(string text)
    {
        MultiLanguageManager.Instance.TranslateText(text, MultiLanguageManager.Instance.CurrentLanguage, translated =>
        {
            string fallback = string.IsNullOrEmpty(translated) ? text : translated;
            var verbal = GameObject.Find("SoundBall")?.GetComponent<VerbalManager_General>();
            if (verbal != null)
                verbal.Speak(fallback);
            else
                Debug.LogWarning("🔇 VerbalManager_General not found on SoundBall.");
        });
    }

    /// <summary>
    /// Translate text, speak it aloud, then run a callback when finished.
    /// </summary>
    public void TranslateAndSpeakWithCallback(string text, Action callback)
    {
        MultiLanguageManager.Instance.TranslateText(text, MultiLanguageManager.Instance.CurrentLanguage, translated =>
        {
            string fallback = string.IsNullOrEmpty(translated) ? text : translated;
            var verbal = GameObject.Find("SoundBall")?.GetComponent<VerbalManager_General>();
            if (verbal != null)
                verbal.SpeakWaitAndCallback(fallback, callback);
            else
            {
                Debug.LogWarning("🔇 VerbalManager_General not found. Running callback anyway.");
                callback?.Invoke();
            }
        });
    }

    /// <summary>
    /// Translate only (useful for UI), and return the result through a callback.
    /// </summary>
    public void TranslateTextOnly(string text, Action<string> onTranslated)
    {
        MultiLanguageManager.Instance.TranslateText(text, MultiLanguageManager.Instance.CurrentLanguage, translated =>
        {
            string fallback = string.IsNullOrEmpty(translated) ? text : translated;
            onTranslated?.Invoke(fallback);
        });
    }
}
