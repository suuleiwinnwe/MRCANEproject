using System;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Text; // NEW: Needed for converting string to byte array for POST request body
using Newtonsoft.Json;
using UnityEngine.Networking;
using System.Collections; // NEW: Needed for sending API requests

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

    // Review up to this point 
    public string CurrentLanguage { get; private set; } = "en"; // Default language
    public Dictionary<string, string> Translations { get; private set; }

    // NEW: Google Translate API Key — for testing only. Moving to secure storage later

    // Key will stay in a separate secure file 
    private string googleApiKey; // Loaded from api_config.json


    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);

            LoadApiKey(); // Load the secure API key

            // Load saved language or use default
            CurrentLanguage = PlayerPrefs.GetString("SelectedLanguage", "en");
            Debug.Log($"Language loaded at startup: {CurrentLanguage}");

            LoadTranslations();
        }
        else
        {
            Destroy(gameObject); // Prevent duplicates
        }
    }

    private void LoadApiKey()   //Function to help load the API Key correctly and securely 
    {
        string path = Path.Combine(Application.dataPath, "../api_config.json");

        if (File.Exists(path))
        {
            try
            {
                string json = File.ReadAllText(path);
                var config = JsonConvert.DeserializeObject<ApiConfig>(json);

                if (config != null && !string.IsNullOrEmpty(config.googleApiKey))
                {
                    googleApiKey = config.googleApiKey;
                    Debug.Log("Google API key loaded successfully.");
                }
                else
                {
                    Debug.LogError("Google API key not found in config file.");
                }

                Debug.Log("Google API key loaded successfully.");
            }
            catch (Exception e)
            {
                Debug.LogError("Failed to read api_config.json: " + e.Message);
            }
        }
        else
        {
            Debug.LogError("api_config.json not found. Make sure it’s in your Unity project root.");
        }
    }

    // This class represents the structure of api_config.json
    // It will allow Unity to read the JSON and store the "googleApiKey" value from it

    [Serializable]
    private class ApiConfig
    {
        public string googleApiKey;
    }




    // Review up to this point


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
        //  No need to list "ru" or "tr" here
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


    // Review up to this point

    // Platform-specific file path handling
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


    // ----------------------------------------------------------------------
    // NEW METHOD: Translate text in real-time using Google Translate API
    // This method sends a POST request to Google's API and returns the translation.
    // ----------------------------------------------------------------------
    public IEnumerator TranslateText(string inputText, string targetLanguage, Action<string> onTranslationComplete)
{
    // Construct the API URL using your API key
    string url = $"https://translation.googleapis.com/language/translate/v2?key={googleApiKey}";

    // JSON request data
    var requestData = new
    {
        q = inputText,              // the text to translate
        target = targetLanguage,    // target language code (e.g., "es", "ru", "tr")
        format = "text"
    };

    // Convert request data to JSON string
    string jsonData = JsonConvert.SerializeObject(requestData);

    // 💬 DEBUG: Log the full outgoing request details
    Debug.Log("🌐 Sending translation request...");
    Debug.Log("📡 Request URL: " + url);
    Debug.Log("📤 JSON Body: " + jsonData);
    Debug.Log("🔑 API Key present: " + (!string.IsNullOrEmpty(googleApiKey)));

    // Create UnityWebRequest for POST
    UnityWebRequest request = new UnityWebRequest(url, "POST");
    byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
    request.uploadHandler = new UploadHandlerRaw(bodyRaw);
    request.downloadHandler = new DownloadHandlerBuffer();
    request.SetRequestHeader("Content-Type", "application/json");

    // Wait for response
    yield return request.SendWebRequest();

    if (request.result == UnityWebRequest.Result.Success)
    {
        Debug.Log("✅ Translation API call successful.");
        Debug.Log("📥 Raw response: " + request.downloadHandler.text);

        // ✅ Parse JSON response and get translated text
        var response = JsonConvert.DeserializeObject<GoogleTranslateResponse>(request.downloadHandler.text);
        string translatedText = response.data.translations[0].translatedText;

        // ✅ Pass translated result to callback
        onTranslationComplete?.Invoke(translatedText);
    }
    else
    {
        // Log error if translation fails
        Debug.LogError("❌ Translation API call failed.");
        Debug.LogError("🧱 Error: " + request.error);
        Debug.LogError("📥 Raw response: " + request.downloadHandler.text);
        onTranslationComplete?.Invoke("[Translation Failed]");
    }
}


    // ----------------------------------------------------------------------
    // NEW: Helper Classes to Parse JSON Response from Google API
    // ----------------------------------------------------------------------

    [Serializable]
    public class Translation
    {
        public string translatedText;
    }

    [Serializable]
    public class TranslationData
    {
        public List<Translation> translations;
    }

    [Serializable]
    public class GoogleTranslateResponse
    {
        public TranslationData data;
    }

    // ----------------------------------------------------------------------
    // USAGE EXAMPLE (Put this in another script or button click)
    // StartCoroutine(MultiLanguageManager.Instance.TranslateText("Hello", "es", translated =>
    // {
    //     Debug.Log("Spanish: " + translated);
    // }));
    // ----------------------------------------------------------------------
}

