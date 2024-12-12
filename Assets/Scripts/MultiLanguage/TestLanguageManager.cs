using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestLanguageManager : MonoBehaviour
{
    private MultiLanguageManager multiLM;

    void Start()
    {
        // Try to get the MultiLanguageManager component attached to this GameObject
        multiLM = GetComponent<MultiLanguageManager>();

        // Check if multiLM is properly assigned
        if (multiLM == null)
        {
            Debug.LogError("MultiLanguageManager not found on this GameObject.");
            return;
        }


        // Test the default language (English)
        multiLM.SwitchLanguage("en");
        Debug.Log("Current Language: " + multiLM.CurrentLanguage);
        PrintTranslations();

        // Switch to Spanish
        multiLM.SwitchLanguage("es");
        Debug.Log("Current Language: " + multiLM.CurrentLanguage);
        PrintTranslations();

        // Switch to Chinese
        multiLM.SwitchLanguage("zh");
        Debug.Log("Current Language: " + multiLM.CurrentLanguage);
        PrintTranslations();
    }

    void PrintTranslations()
    {
        if (multiLM.Translations != null && multiLM.Translations.Count > 0)
        {
            foreach (var translation in multiLM.Translations)
            {
                Debug.Log(translation.Value);

            }
        }
        else
        {
            Debug.LogError("Translations not loaded or empty.");
        }
    }
}