using System;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
//using System.Text.Json;
using Newtonsoft.Json;


public class MultiLanguageManager : MonoBehaviour
{
    public string CurrentLanguage { get; set; }
    public Dictionary<string, string> Translations { get; set; }


    void Start()
    {
        CurrentLanguage = "en";

        // Initialize the Translations dictionary & Holds the translation data
        Translations = new Dictionary<string, string>();

        // Start by loading translations
        LoadTranslations();
    }

    public void SwitchLanguage(string languageCode)
    {
        // Set the current language to the passed language code
        CurrentLanguage = languageCode;
        LoadTranslations();  // Reload translations for the new language
    }

    public void LoadTranslations()
    {
        var languageFiles = new Dictionary<string, string>
        {
            { "en", "English_Strings.json" },
            { "es", "Spanish_Strings.json" },
            { "zh", "Chinese_Strings.json" }
        };

        if (languageFiles.ContainsKey(CurrentLanguage))
        {
            string filename = languageFiles[CurrentLanguage];
            string filePath = GetFilePath(filename);

            // Log the path for debugging
            Debug.Log("Trying to load file from: " + filePath);

            if (File.Exists(filePath))
            {
                try
                {
                    string jsonContent = File.ReadAllText(filePath);
                    Debug.Log("File content loaded: " + jsonContent); // Debugging the file content

                    // Deserialize the JSON content into the Translations dictionary
                    Translations = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonContent);

                    if (Translations == null || Translations.Count == 0)
                    {
                        Debug.LogError("Error: The JSON file did not load correctly or is empty.");
                    }
                    else
                    {
                        Debug.Log("Translations loaded successfully.");
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogError($"Error loading translations: {ex.Message}");
                }
            }
            else
            {
                Debug.LogError($"Error: File '{filePath}' not found.");
            }
        }
        else
        {
            Debug.LogError($"Error: Language '{CurrentLanguage}' not supported.");
        }
    }

    // Platform-specific file path handling
    public string GetFilePath(string fileName)
    {
        string path;

#if UNITY_EDITOR
        // In the Unity editor, use a path from the Resources folder for easier testing
        path = "Assets/Scripts/MultiLanguage/Resources/" + fileName;
        // For other platforms (iOS, Android, Windows, etc.), use the persistent data path
#elif UNITY_IOS
    path = Application.persistentDataPath + "/" + fileName;
#elif UNITY_ANDROID
    path = Application.persistentDataPath + "/" + fileName;
#elif UNITY_STANDALONE_WIN
    path = Application.persistentDataPath + "\\" + fileName;  // Corrected backslash for Windows
#else
    path = Application.persistentDataPath + "/" + fileName;
#endif

        return path;
    }

    public string GetString(string key)
    {
        if (Translations == null || Translations.Count == 0)
        {
            Debug.LogWarning("Translations are not loaded.");
            return $"[MISSING TRANSLATION: {key}]"; // Placeholder for missing translations
        }

        if (Translations.TryGetValue(key, out string value))
        {
            return value; // Return the translation if the key exists
        }
        else
        {
            Debug.LogWarning($"Translation key '{key}' not found. Returning placeholder.");
            return $"[MISSING TRANSLATION: {key}]"; // Fallback for missing keys
        }
    }

}
