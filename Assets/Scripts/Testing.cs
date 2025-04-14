using UnityEngine;
using System.Collections;

public class TranslationTester : MonoBehaviour
{
    private void Start()
    {
        // Test translation: English to Spanish
        StartCoroutine(MultiLanguageManager.Instance.TranslateText("Hello, how are you?", "es", result =>
        {
            Debug.Log("🌐 Translated text (Spanish): " + result);
        }));
    }
}
