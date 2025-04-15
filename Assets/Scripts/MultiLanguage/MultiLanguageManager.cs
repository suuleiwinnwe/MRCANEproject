using System;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using UnityEngine.Networking;
using System.Collections;

public class MultiLanguageManager : MonoBehaviour
{
    private static MultiLanguageManager _instance;

    public static MultiLanguageManager Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject mlmObject = new GameObject("MultiLanguageManager");
                _instance = mlmObject.AddComponent<MultiLanguageManager>();
                DontDestroyOnLoad(mlmObject);
            }
            return _instance;
        }
    }

    public string CurrentLanguage { get; private set; } = "en";
    public Dictionary<string, string> Translations { get; private set; }

    // REPLACED old googleApiKey with TWO new secure keys
    private string googleTranslateApiKey; // <-- Translate key
    private string googleTTSApiKey;       // <-- Text-to-Speech key

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);

            LoadApiKey(); //  Load both API keys

            CurrentLanguage = PlayerPrefs.GetString("SelectedLanguage", "en");
            Debug.Log($"Language loaded at startup: {CurrentLanguage}");

            LoadTranslations();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void LoadApiKey()
    {
        string path = Path.Combine(Application.dataPath, "../api_config.json");

        if (File.Exists(path))
        {
            try
            {
                string json = File.ReadAllText(path);
                var config = JsonConvert.DeserializeObject<ApiConfig>(json);

                if (config != null)
                {
                    googleTranslateApiKey = config.googleTranslateApiKey; //  Now using new property name
                    googleTTSApiKey = config.googleTTSApiKey;             //  Load TTS key too
                    Debug.Log("✅ Google API keys loaded successfully.");
                }
                else
                {
                    Debug.LogError("❌ API keys missing in config.");
                }
            }
            catch (Exception e)
            {
                Debug.LogError("Failed to read api_config.json: " + e.Message);
            }
        }
        else
        {
            Debug.LogError("api_config.json not found.");
        }
    }

    [Serializable]
    private class ApiConfig
    {
        public string googleTranslateApiKey; // Added for translation
        public string googleTTSApiKey;       // Added for TTS
    }

    // Public getter to safely retrieve TTS key from other scripts
    public string GetTTSApiKey()
    {
        return googleTTSApiKey;
    }

    public void SwitchLanguage(string languageCode)
    {
        if (CurrentLanguage != languageCode)
        {
            CurrentLanguage = languageCode;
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
                        Debug.Log($"✅ Translations loaded for: {CurrentLanguage}");
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"Error loading translations: {e.Message}");
                }
            }
            else
            {
                Debug.LogWarning($"⚠️ Translation file not found for '{CurrentLanguage}'. Using dynamic translation only.");
                Translations = new Dictionary<string, string>();
            }
        }
        else
        {
            Debug.LogWarning($"⚠️ Language '{CurrentLanguage}' not in static file list. Using dynamic translation only.");
            Translations = new Dictionary<string, string>();
        }
    }

    public string GetFilePath(string fileName)
    {
        string path;

#if UNITY_EDITOR
        path = "Assets/Scripts/MultiLanguage/Resources/" + fileName;
#elif UNITY_IOS
        path = Application.persistentDataPath + "/" + fileName;
#elif UNITY_ANDROID
        path = Application.persistentDataPath + "/" + fileName;
#elif UNITY_STANDALONE_WIN
        path = Application.persistentDataPath + "\\" + fileName;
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