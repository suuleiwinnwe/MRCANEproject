using System;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using UnityEngine.Networking;
using System.Collections;
using UnityEngine.UI;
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

    public string CurrentLanguage { get; private set; } = "en-US"; // Default language set to "en-US" to match TTS and other files
    public Dictionary<string, string> Translations { get; private set; } // Holds translations if needed (currently unused)

    // These are the two keys loaded from api_config.json
    private string googleTranslateApiKey;
    private string googleTTSApiKey;

    public event Action<string> OnLanguageChanged;


    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);

            LoadApiKey(); // Loads both keys from api_config.json

            // Load the saved language or default to "en-US"
            CurrentLanguage = PlayerPrefs.GetString("SelectedLanguage", "en-US");
            Debug.Log($"Language loaded at startup: {CurrentLanguage}");

            // Commented out static translation loading since JSON files are not used
            // LoadTranslations();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Loads API keys from the api_config.json file.
    /// </summary>
    private void LoadApiKey()
    {
        string path = Path.Combine(Application.dataPath, "../api_config.json");

        if (File.Exists(path))
        {
            try
            {
                string json = File.ReadAllText(path);
                var config = JsonConvert.DeserializeObject<ApiConfig>(json);

                Debug.Log("📥 Raw JSON config: " + json); // Debugging the raw JSON content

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

    /// <summary>
    /// Getter for the TTS API key. Used in other scripts like LayoutLearner.cs.
    /// </summary>
    public string GetTTSApiKey()
    {
        return googleTTSApiKey;
    }

    /// <summary>
    /// Switches the current language and updates PlayerPrefs.
    /// </summary>
    public void SwitchLanguage(string languageCode)
    {
        // Normalize language codes to match TTS and other files
        languageCode = languageCode switch
        {
            "en" => "en-US",
            "es" => "es-ES",
            "zh" => "cmn-CN",
            "tr" => "tr-TR", // Added Turkish
            "ru" => "ru-RU", // Added Russian
            _ => languageCode // Use the provided code if already normalized
        };

        // Stop any ongoing speech when switching languages
        // TTSManager.Instance.StopSpeaking(); // Ensure no overlap with previous language
        if (CurrentLanguage != languageCode)
        {
            TTSManager.Instance.StopSpeaking(); // Ensure no overlap with previous language
            CurrentLanguage = languageCode;
            PlayerPrefs.SetString("SelectedLanguage", languageCode);
            PlayerPrefs.Save();

            // Commented out static translation loading since JSON files are not used
            // LoadTranslations();

            Debug.Log($"Language switched to: {languageCode}");

            //Notify listeners about the language change
            OnLanguageChanged?.Invoke(languageCode);
        }
    }

    /// <summary>
    /// Translates the input text and speaks it using TTS.
    /// </summary>
    // public void TranslateAndSpeak(string inputText, string targetLanguage)
    // {
    //     SwitchLanguage(targetLanguage); // Switch to the target language
    //     StartCoroutine(TranslateText(inputText, targetLanguage, translatedText =>
    //     {
    //         TTSManager.Instance.Speak(translatedText, targetLanguage, googleTTSApiKey);     
    //         // Test Speak function with targetLanguage parameter
    //    }));
    // }
    public void TranslateAndSpeak(string inputText, string targetLanguage)
    {   
    if (string.IsNullOrEmpty(inputText)) return;

    StartCoroutine(TranslateText(inputText, targetLanguage, translatedText =>
    {
        if (!string.IsNullOrEmpty(translatedText))
        {
            TTSManager.Instance?.Speak(translatedText, targetLanguage, googleTTSApiKey);
            Debug.Log($"🗣️ Speaking translated text: '{translatedText}' in {targetLanguage}");
        }
    }));
    }

    /// <summary>
    /// Loads translations from static JSON files (currently unused).
    /// </summary>
    
public void TranslateUIElement(Text textComponent, string originalText)
{
    if (textComponent == null || string.IsNullOrEmpty(originalText)) return;

    StartCoroutine(TranslateText(originalText, CurrentLanguage, translatedText =>
    {
        if (textComponent != null)
        {
            textComponent.text = translatedText;
            Debug.Log($"🔄 Translated UI: '{originalText}' -> '{translatedText}'");
        }
    }));
}

public void TranslateDropdown(Dropdown dropdown, List<string> options)
{
    if (dropdown == null || options == null || options.Count == 0) return;

    int optionsCount = options.Count;
    List<string> translatedOptions = new List<string>();

    foreach (string option in options)
        {
            StartCoroutine(TranslateText(option, CurrentLanguage, translatedText =>
            {
                if (!string.IsNullOrEmpty(translatedText))
                {
                    translatedOptions.Add(translatedText);
                    
                    // When all options are translated, update the dropdown
                    if (translatedOptions.Count == optionsCount)
                    {
                        int currentValue = dropdown.value;
                        dropdown.ClearOptions();
                        dropdown.AddOptions(translatedOptions);
                        dropdown.value = currentValue;
                        dropdown.RefreshShownValue();  // Add this to refresh the dropdown display
                        Debug.Log($"🔄 Translated dropdown options for {dropdown.gameObject.name}");
                    }
                }
            }));
        }
}
    
    
    private void LoadTranslations()
    {
        // Commented out since JSON-based translations are not used
        /*
        var languageFiles = new Dictionary<string, string>
        {
            { "en-US", "English_Strings.json" },
            { "es-ES", "Spanish_Strings.json" },
            { "cmn-CN", "Chinese_Strings.json" },
            { "tr-TR", "Turkish_Strings.json" }, // Added Turkish
            { "ru-RU", "Russian_Strings.json" }  // Added Russian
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
        */
    }

    /// <summary>
    /// Translates text using the Google Translate API.
    /// </summary>
    public IEnumerator TranslateText(string inputText, string targetLanguage, Action<string> onTranslationComplete)
    {
        if (string.IsNullOrEmpty(googleTranslateApiKey))
        {
            Debug.LogError("❌ Google Translate API key is missing. Cannot perform translation.");
            onTranslationComplete?.Invoke(inputText); // Fallback to original text
            yield break;
        }

        string url = $"https://translation.googleapis.com/language/translate/v2?key={googleTranslateApiKey}"; // Use the loaded API key
       

        Dictionary<string, string> requestData = new Dictionary<string, string>
    {
        { "q", inputText },
        { "target", targetLanguage },
        { "format", "text" }
    };

        string jsonData = JsonConvert.SerializeObject(requestData);

        UnityWebRequest request = new UnityWebRequest(url, "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            var response = JsonConvert.DeserializeObject<GoogleTranslateResponse>(request.downloadHandler.text);
            string translatedText = response.data.translations[0].translatedText;
            onTranslationComplete?.Invoke(translatedText);
        }
        else
        {
            Debug.LogError($"❌ Translation API call failed: {request.error}");
            onTranslationComplete?.Invoke(inputText); // Fallback to original text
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


    /// <summary>
    /// Retrieves a translated string based on the provided key.
    /// If translations are not loaded or the key is not found, it returns the key itself as a fallback.
    /// </summary>
    public string GetString(string key)
    {
        // Check if translations are loaded and the key exists
        if (Translations != null && Translations.ContainsKey(key))
        {
            return Translations[key];
        }

        // Fallback: return the key itself if no translation is found
        Debug.LogWarning($"⚠️ Translation for key '{key}' not found. Returning the key as fallback.");
        return key;
    }

}