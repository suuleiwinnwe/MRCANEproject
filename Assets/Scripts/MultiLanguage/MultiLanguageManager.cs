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

    // These are the two keys loaded from api_config.json
    private string googleTranslateApiKey;
    private string googleTTSApiKey;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);

            LoadApiKey(); //  Loads both keys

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

                Debug.Log("📥 Raw JSON config: " + json); // This is to attempt to debug why the key is not loading

                if (config != null)
                {
                    googleTranslateApiKey = config.googleTranslateApiKey;
                    googleTTSApiKey = config.googleTTSApiKey;

                    Debug.Log("🔑 Loaded Translate Key: " + googleTranslateApiKey);
                    Debug.Log("✅ Google API keys loaded successfully.");
                }
                else
                {
                    Debug.LogError("❌ API config deserialization failed.");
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

    // Helper class to deserialize your config file
    [Serializable]
    private class ApiConfig
    {
        public string googleTranslateApiKey;
        public string googleTTSApiKey;
    }

    // Getter for use in LayoutLearner.cs , very important, DO NOT MOVE!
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

    public void TranslateAndSpeak(string inputText, string targetLanguage)
    {
        SwitchLanguage(targetLanguage); // Switch to the target language
        StartCoroutine(TranslateText(inputText, targetLanguage, translatedText =>
        {
            TTSManager.Instance.Speak(translatedText, targetLanguage, GetTTSApiKey());
        }));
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

    public IEnumerator TranslateText(string inputText, string targetLanguage, Action<string> onTranslationComplete)
    {
        string url = $"https://translation.googleapis.com/language/translate/v2?key={googleTranslateApiKey}";

        Dictionary<string, string> requestData = new Dictionary<string, string>
        {
            { "q", inputText },
            { "target", targetLanguage },
            { "format", "text" }
        };

        string jsonData = JsonConvert.SerializeObject(requestData);

        Debug.Log("🌐 Sending translation request...");
        Debug.Log("📡 Request URL: " + url);
        Debug.Log("📤 JSON Body: " + jsonData);
        Debug.Log("🔑 Translate API Key present: " + (!string.IsNullOrEmpty(googleTranslateApiKey)));

        UnityWebRequest request = new UnityWebRequest(url, "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("✅ Translation API call successful.");
            Debug.Log("📥 Raw response: " + request.downloadHandler.text);

            var response = JsonConvert.DeserializeObject<GoogleTranslateResponse>(request.downloadHandler.text);
            string translatedText = response.data.translations[0].translatedText;

            onTranslationComplete?.Invoke(translatedText);
        }
        else
        {
            Debug.LogError("❌ Translation API call failed.");
            Debug.LogError("🧱 Error: " + request.error);
            Debug.LogError("📥 Raw response: " + request.downloadHandler.text);
            onTranslationComplete?.Invoke("[Translation Failed]");
        }
    }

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
}