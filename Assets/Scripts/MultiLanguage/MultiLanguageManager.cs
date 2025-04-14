using System;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
//using System.Text.Json;
using Newtonsoft.Json;


public class MultiLanguageManager : MonoBehaviour
{
    private static MultiLanguageManager _instance;

    public static MultiLanguageManager Instance
    {
        get
        {
            if (_instance == null)
            {
                // Create a new GameObject and attach MultiLanguageManager to it
                GameObject mlmObject = new GameObject("MultiLanguageManager");
                _instance = mlmObject.AddComponent<MultiLanguageManager>();

                // Ensure it persists across scenes
                DontDestroyOnLoad(mlmObject);
            }
            return _instance;
        }
    }
    public string CurrentLanguage { get; private set; } = "en"; // Default to English
    public Dictionary<string, string> Translations { get; private set; }


    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);

            // Load the saved language from PlayerPrefs or default to "en"
            CurrentLanguage = PlayerPrefs.GetString("SelectedLanguage", "en");
            Debug.Log($"Language loaded at startup: {CurrentLanguage}");

            LoadTranslations();
        }
        else
        {
            Destroy(gameObject); // Prevent duplicates
        }
    }

    public string GetTraslation(string text)
    {

    }

    public void SwitchLanguage(string languageCode)
    {
        if (CurrentLanguage != languageCode)
        {
            CurrentLanguage = languageCode;

            // Save the selected language to PlayerPrefs
            PlayerPrefs.SetString("SelectedLanguage", languageCode);
            PlayerPrefs.Save();

            LoadTranslations();
            Debug.Log($"Language switched to: {languageCode}");
        }
    }

    private void LoadTranslations()
    {
        var languageFiles = new Dictionary<string, string>
        {
            { "en", "English_Strings.json" },
            { "es", "Spanish_Strings.json" },
            { "zh", "Chinese_Strings.json" }
        };

        if (languageFiles.TryGetValue(CurrentLanguage, out string fileName))
        {
            string filePath = Path.Combine(Application.dataPath, "Scripts/MultiLanguage/Resources", fileName);

            if (File.Exists(filePath))
            {
                try
                {
                    string jsonContent = File.ReadAllText(filePath);
                    Translations = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonContent);

                    if (Translations != null)
                    {
                        Debug.Log($"Translations loaded for: {CurrentLanguage}");
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"Error loading translations: {e.Message}");
                }
            }
            else
            {
                Debug.LogError($"Translation file not found: {filePath}");
            }
        }
        else
        {
            Debug.LogError($"Language code '{CurrentLanguage}' not supported.");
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
        if (Translations != null && Translations.TryGetValue(key, out string value))
        {
            return value;
        }
        return $"[MISSING: {key}]";
    }

}


// This is a test 