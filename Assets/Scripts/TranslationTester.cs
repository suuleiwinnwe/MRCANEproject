using UnityEngine;
using System.Collections;

public class TranslationTester : MonoBehaviour
{
    void Start()
    {
        string message = "Welcome to the Learning Layout Module!";
        string targetLang = MultiLanguageManager.Instance.CurrentLanguage;

        StartCoroutine(MultiLanguageManager.Instance.TranslateText(message, targetLang, result =>
        {
            Debug.Log("🗣️ Translated Text: " + result);
        }));
    }
}
