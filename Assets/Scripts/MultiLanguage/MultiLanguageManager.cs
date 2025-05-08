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

    public string CurrentLanguage { get; private set; } = "en-US"; // Default language
    public Dictionary<string, string> Translations { get; private set; }

    private string googleTranslateApiKey;
    private string googleTTSApiKey;

    public event Action<string> OnLanguageChanged;

    private VerbalManager_General verbalManager_General;

    private string instructions;
    private string instructions2;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject); // Persist across scenes
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        

        LoadApiKey(); // Load API keys from the JSON file, very important DO NOT REMOVE IT

#if UNITY_EDITOR
        verbalManager_General = UnityEngine.Object.FindFirstObjectByType<VerbalManager_General>();

#else
    verbalManager_General = FindAnyObjectByType<VerbalManager_General>();
#endif


        if (verbalManager_General == null)
        {
            Debug.LogError("❌ VerbalManager_General not found! Make sure it's in the scene.");
        }

        MultiLanguageManager.Instance.OnLanguageChanged += HandleLanguageChanged;
    }

    private void OnDisable()
    {
        if (MultiLanguageManager.Instance != null)
        {
            MultiLanguageManager.Instance.OnLanguageChanged -= HandleLanguageChanged;
        }
    }

    private void HandleLanguageChanged(string newLanguage)
{
    Debug.Log($"Language changed to {newLanguage} in LayoutLearner.");

    if (verbalManager_General == null)
    {
        Debug.LogError("❌ verbalManager_General is null. Can't speak the translated instructions.");
        return;
    }

    if (string.IsNullOrEmpty(instructions))
    {
        Debug.LogWarning("⚠️ Instructions text is empty, nothing to translate.");
        return;
    }

    // Enable UAP if not already enabled
    if (!UAP_AccessibilityManager.IsEnabled())
    {
        Debug.Log("📢 Enabling UAP accessibility...");
        UAP_AccessibilityManager.EnableAccessibility(true);
    }

    StartCoroutine(MultiLanguageManager.Instance.TranslateText(instructions, newLanguage, translated =>
    {
        if (!string.IsNullOrEmpty(translated))
        {
            instructions2 = translated;
            try
            {
                verbalManager_General.Speak(instructions2);
            }
            catch (Exception ex)
            {
                Debug.LogError($"❌ Error speaking translated text: {ex.Message}");
            }
        }
        else
        {
            Debug.LogError("❌ Translation returned empty result.");
        }
    }));
}
    private void LoadApiKey()
    {
        Debug.Log("📜 LoadApiKey() called...");

        string path = Path.Combine(Application.persistentDataPath, "api_config.json");

        if (File.Exists(path))
        {
            Debug.Log($"📂 Found api_config.json at persistentDataPath: {path}");

            try
            {
                string json = File.ReadAllText(path);
                var config = JsonConvert.DeserializeObject<ApiConfig>(json);

                if (config != null)
                {
                    googleTranslateApiKey = config.googleTranslateApiKey;
                    googleTTSApiKey = config.googleTTSApiKey;

                    if (string.IsNullOrEmpty(googleTranslateApiKey) || string.IsNullOrEmpty(googleTTSApiKey))
                    {
                        Debug.LogError($"❌ PersistentData file loaded but keys are empty! TranslateKey: '{googleTranslateApiKey}', TTSKey: '{googleTTSApiKey}'");
                    }
                    else
                    {
                        Debug.Log($"✅ API keys loaded successfully from persistentDataPath. Translate Key Length: {googleTranslateApiKey.Length}, TTS Key Length: {googleTTSApiKey.Length}");
                    }
                }
                else
                {
                    Debug.LogError("❌ PersistentData api_config.json deserialized to null. Check file formatting.");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"❌ Failed to read or parse persistentDataPath api_config.json: {e.Message}");
            }
        }
        else
        {
            Debug.LogWarning("⚠️ api_config.json not found in persistentDataPath. Attempting to load from Resources folder...");

            TextAsset apiFile = Resources.Load<TextAsset>("api_config");

            if (apiFile != null)
            {
                try
                {
                    var config = JsonConvert.DeserializeObject<ApiConfig>(apiFile.text);

                    if (config != null)
                    {
                        googleTranslateApiKey = config.googleTranslateApiKey;
                        googleTTSApiKey = config.googleTTSApiKey;

                        if (string.IsNullOrEmpty(googleTranslateApiKey) || string.IsNullOrEmpty(googleTTSApiKey))
                        {
                            Debug.LogError($"❌ Resources file loaded but keys are empty! TranslateKey: '{googleTranslateApiKey}', TTSKey: '{googleTTSApiKey}'");
                        }
                        else
                        {
                            Debug.Log($"✅ API keys loaded successfully from Resources. Translate Key Length: {googleTranslateApiKey.Length}, TTS Key Length: {googleTTSApiKey.Length}");
                        }
                    }
                    else
                    {
                        Debug.LogError("❌ Resources api_config.json deserialized to null. Check file formatting.");
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"❌ Failed to parse api_config.json from Resources: {e.Message}");
                }
            }
            else
            {
                Debug.LogError("❌ Could not find api_config.json in Resources folder either. Cannot load API keys!");
            }
        }
    }



    public string GetTTSApiKey()
    {
        return googleTTSApiKey;
    }

    public void SwitchLanguage(string languageCode)
    {

    if (languageCode == "bn" || languageCode == "bn-BD")
        languageCode = "bn-IN";


        languageCode = languageCode switch
        {
            "English" => "en-US",
            "Spanish" => "es-ES",
            "Chinese" => "cmn-CN",
            "Turkish" => "tr-TR",
            "Russian" => "ru-RU",
            "French" => "fr-FR", // ✅ French
            "Bengali" => "bn-IN", // ✅ Bengali
            "Arabic" => "ar-XA", // ✅ Arabic
            _ => languageCode
        };

        if (CurrentLanguage != languageCode)
        {
            TTSManager.Instance.StopSpeaking();
            CurrentLanguage = languageCode;
            PlayerPrefs.SetString("SelectedLanguage", languageCode);
            PlayerPrefs.Save();

            Debug.Log($"Language switched to: {languageCode}");
            OnLanguageChanged?.Invoke(languageCode);
        }
    }

    public void TranslateAndSpeak(string inputText, string targetLanguage)
    {
        StartCoroutine(TranslateText(inputText, targetLanguage, translatedText =>
        {
            if (string.IsNullOrEmpty(translatedText))
            {
                Debug.LogWarning($"⚠️ Translation failed for text: {inputText}. Using fallback.");
                translatedText = inputText;
            }

            Debug.Log($"🔤 Translated text: {translatedText} in language: {targetLanguage}");
            TTSManager.Instance.Speak(translatedText, targetLanguage, googleTTSApiKey);
        }));
    }

    private string NormalizeLanguageCode(string languageCode)
{
    // Strip the country code for translation API
    return languageCode.Split('-')[0] switch
    {
        "en" => "en",
        "es" => "es",
        "cmn" => "zh", // Chinese needs to be "zh"
        "tr" => "tr",
        "ru" => "ru",
        "fr" => "fr",
        "bn" => "bn",
        "ar" => "ar",
        _ => "en" // Default to English if unknown
    };
}


public IEnumerator TranslateText(string inputText, string targetLanguage, Action<string> onTranslationComplete)
{
    if (string.IsNullOrEmpty(googleTranslateApiKey))
    {
        Debug.LogError("❌ Google Translate API key is missing. Cannot perform translation.");
        onTranslationComplete?.Invoke(inputText);
        yield break;
    }

    if (string.IsNullOrEmpty(inputText))
    {
        Debug.LogWarning("⚠️ Empty input text, skipping translation.");
        onTranslationComplete?.Invoke(inputText);
        yield break;
    }

    string normalizedTargetLang = NormalizeLanguageCode(targetLanguage);
    string url = $"https://translation.googleapis.com/language/translate/v2?key={googleTranslateApiKey}";

    var requestData = new Dictionary<string, object>
    {
        { "q", inputText },
        { "target", normalizedTargetLang },
        { "format", "text" }
    };

    string jsonData = JsonConvert.SerializeObject(requestData);
    Debug.Log($"🔄 Sending translation request for language: {normalizedTargetLang}");

    using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
    {
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("Accept", "application/json");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            try
            {
                var response = JsonConvert.DeserializeObject<GoogleTranslateResponse>(request.downloadHandler.text);
                if (response?.data?.translations != null && response.data.translations.Count > 0)
                {
                    string translatedText = response.data.translations[0].translatedText;
                    onTranslationComplete?.Invoke(translatedText);
                }
                else
                {
                    Debug.LogError("❌ Translation API response is invalid or empty.");
                    onTranslationComplete?.Invoke(inputText);
                }
            }
            catch (JsonException ex)
            {
                Debug.LogError($"❌ Failed to parse translation response: {ex.Message}");
                onTranslationComplete?.Invoke(inputText);
            }
        }
        else
        {
            Debug.LogError($"❌ Translation API call failed: {request.error}\nResponse: {request.downloadHandler?.text}");
            onTranslationComplete?.Invoke(inputText);
        }
    }
}

    [Serializable]
    private class ApiConfig
    {
        public string googleTranslateApiKey;
        public string googleTTSApiKey;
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
