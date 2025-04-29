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

        StartCoroutine(MultiLanguageManager.Instance.TranslateText(instructions, newLanguage, translated =>
        {
            instructions2 = translated;
            verbalManager_General.Speak(instructions2);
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
        languageCode = languageCode switch
        {
            "en" => "en-US",
            "es" => "es-ES",
            "zh" => "cmn-CN",
            "tr" => "tr-TR",
            "ru" => "ru-RU",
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

    public IEnumerator TranslateText(string inputText, string targetLanguage, Action<string> onTranslationComplete)
    {
        if (string.IsNullOrEmpty(googleTranslateApiKey))
        {
            Debug.LogError("❌ Google Translate API key is missing. Cannot perform translation.");
            onTranslationComplete?.Invoke(inputText);
            yield break;
        }

        string url = $"https://translation.googleapis.com/language/translate/v2?key={googleTranslateApiKey}";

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
        else
        {
            Debug.LogError($"❌ Translation API call failed: {request.error}");
            onTranslationComplete?.Invoke(inputText);
        }
    }

   public void TranslateDropdown(Dropdown dropdown, List<string> keys, string targetLanguage)
{
    if (dropdown == null || keys == null || keys.Count == 0) return;

    List<string> translatedOptions = new List<string>();

    foreach (var key in keys)
    {
        StartCoroutine(TranslateText(key, targetLanguage, translatedText =>
        {
            translatedOptions.Add(!string.IsNullOrEmpty(translatedText) ? translatedText : key);

            // Once all translations are done, update the dropdown
            if (translatedOptions.Count == keys.Count)
            {
                dropdown.ClearOptions();
                dropdown.AddOptions(translatedOptions);

                // Force the dropdown to refresh its display
                dropdown.RefreshShownValue();
            }
        }));
    }
}

//     private void ClearAndTranslateDropdowns()
// {
//     if (multiLanguageManager == null) return;

//     string currentLanguage = multiLanguageManager.CurrentLanguage;

//     // Clear and translate Head Rotation Mode dropdown
//     headRotateModeDrop.ClearOptions();
//     multiLanguageManager.TranslateDropdown(
//         headRotateModeDrop,
//         new List<string> { "Airpod", "AR Face" },
//         currentLanguage
//     );

//     // Clear and translate Measurement System dropdown
//     measureSystemDrop.ClearOptions();
//     multiLanguageManager.TranslateDropdown(
//         measureSystemDrop,
//         new List<string> { "US", "Metric" },
//         currentLanguage
//     );

//     // Clear and translate Movement Mode dropdown
//     moveControlModeDrop.ClearOptions();
//     multiLanguageManager.TranslateDropdown(
//         moveControlModeDrop,
//         new List<string> { "Touch", "Auto" },
//         currentLanguage
//     );

//     // Clear and translate Language dropdown
//     languageDropdown.ClearOptions();
//     multiLanguageManager.TranslateDropdown(
//         languageDropdown,
//         new List<string> { "English", "Spanish", "Chinese", "Turkish", "Russian" },
//         currentLanguage
//     );
// }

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
