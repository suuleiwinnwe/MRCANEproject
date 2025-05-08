using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System;

public class SettingsMenu : MonoBehaviour
{

   
    [Header("Text Components")]
    [SerializeField] private TextMeshProUGUI backButtonText;
    [SerializeField] private TextMeshProUGUI advancedSettingsText;
    [SerializeField] private TextMeshProUGUI headRotateModeText;
    [SerializeField] private TextMeshProUGUI speechRateText;
    [SerializeField] private TextMeshProUGUI measureSystemText;
    [SerializeField] private TextMeshProUGUI useInstructionText;
    [SerializeField] private TextMeshProUGUI moveControlText;
    [SerializeField] private TextMeshProUGUI languageText;

  

    private MultiLanguageManager multiLanguageManager;
    private Dictionary<string, string> menuOptions;
    private Dictionary<string, TextMeshProUGUI> buttonTextComponents;

    public static string headControlChoice = "Airpod";
    public static string measureSystem = "US";
    public static bool useInstruction = false;
    public static string moveControlChoice = "Touch";
    public static string languageChoice = "en";

    static Dictionary<string, float> nodSpeedDict = new()
    { { "Airpod", 80f }, { "ARFace", 40f } };

#if UNITY_EDITOR
    public static int appSpeechRate = 70;
#elif UNITY_IOS && !UNITY_EDITOR
    public static int appSpeechRate = 60;
#endif

    static public bool beenActivated = false;

    private void InitializeMenuOptions()
    {
        menuOptions = new Dictionary<string, string>
        {
            {"back", "Back"},
            {"advanced", "Advanced Settings"},
            {"headRotate", "Head Rotation Mode"},
            {"speechRate", "Speech Rate"},
            {"measureSystem", "Measurement System"},
            {"useInstruction", "Use Instructions"},
            {"moveControl", "Movement Control"},
            {"language", "Language"}
        };
    }

     private void CacheButtonReferences()
    {
        buttonTextComponents = new Dictionary<string, TextMeshProUGUI>
        {
            {"back", backButtonText},
            {"advanced", advancedSettingsText},
            {"headRotate", headRotateModeText},
            {"speechRate", speechRateText},
            {"measureSystem", measureSystemText},
            {"useInstruction", useInstructionText},
            {"moveControl", moveControlText},
            {"language", languageText}
        };

        // Validate all components are properly assigned
        foreach (var component in buttonTextComponents)
        {
            if (component.Value == null)
            {
                Debug.LogError($"⚠️ Text component not assigned for {component.Key}");
            }
        }
    }

    private void Start()
    {
        beenActivated = true;
        InitVariables();
        
         if (multiLanguageManager == null)
    {
        multiLanguageManager = MultiLanguageManager.Instance;
        if (multiLanguageManager == null)
        {
            Debug.LogError("❌ Failed to get MultiLanguageManager instance");
            return;
        }
    }

        if (multiLanguageManager != null)
        {
            multiLanguageManager.OnLanguageChanged += OnLanguageChanged;

            string savedLanguage = PlayerPrefs.GetString("SelectedLanguage", "en-US");
            multiLanguageManager.SwitchLanguage(savedLanguage);

            TranslateMenuOptions();
        }
        else
        {
            Debug.LogError("MultiLanguageManager not found in the scene.");
        }

        if (!UAP_AccessibilityManager.IsEnabled())
        {
            Debug.LogWarning("⚠️ UAP not enabled. Enabling now...");
            UAP_AccessibilityManager.EnableAccessibility(true);
        }

        LoadSavedHeadControlChoice();
        LoadSavedSpeechRateChoice();
        LoadSavedMeasureSystemChoice();
        LoadSavedUseInstructionChoice();
        LoadSavedMoveControlChoice();
        LoadSavedLanguageChoice();

        // Speak welcome text
        string welcomeText = "Welcome to the Settings Menu!";
        string lang = multiLanguageManager.CurrentLanguage;
        string apiKey = multiLanguageManager.GetTTSApiKey();
        TTSManager.Instance.Speak(welcomeText, lang, apiKey);
        Debug.Log(welcomeText);
    }

     private void TranslateMenuOptions()
    {
        if (multiLanguageManager == null) return;

        foreach (var option in menuOptions)
        {
            if (!buttonTextComponents.ContainsKey(option.Key))
            {
                Debug.LogError($"⚠️ No text component found for menu option: {option.Key}");
                continue;
            }

            StartCoroutine(multiLanguageManager.TranslateText(option.Value, multiLanguageManager.CurrentLanguage, 
                translatedText =>
            {
                if (buttonTextComponents[option.Key] != null)
                {
                    buttonTextComponents[option.Key].text = translatedText;
                    Debug.Log($"🔤 Translated '{option.Value}' to '{translatedText}'");
                }
            }));
        }
<<<<<<< HEAD
<<<<<<< HEAD

        // Update dropdown options
        UpdateDropdownOptions(headRotateModeDrop, new[] { "Airpod", "ARFace" });
        UpdateDropdownOptions(measureSystemDrop, new[] { "US", "Metric" });
        UpdateDropdownOptions(moveControlModeDrop, new[] { "Touch", "Voice" });
        UpdateDropdownOptions(languageDropdown, new[] { "English", "Spanish", "Chinese", "Turkish", "Russian", "French", "Bengali", "Arabic" });
    }

     private void UpdateDropdownOptions(TMP_Dropdown dropdown, string[] options)
    {
        if (dropdown == null) return;

        dropdown.ClearOptions();
        foreach (string option in options)
        {
            StartCoroutine(multiLanguageManager.TranslateText(option, multiLanguageManager.CurrentLanguage, 
                translatedText =>
            {
                dropdown.options.Add(new TMP_Dropdown.OptionData(translatedText));
                dropdown.RefreshShownValue();
            }));
        }
    }

    private void TranslateDropdownOptions(Dropdown dropdown, string[] options)
{
    if (dropdown == null) return;

    string currentLanguage = multiLanguageManager.CurrentLanguage;
    
    for (int i = 0; i < options.Length; i++)
    {
        string optionText = options[i];
        int optionIndex = i; // Capture the index for the callback

        StartCoroutine(multiLanguageManager.TranslateText(optionText, currentLanguage, translatedText =>
        {
            if (optionIndex < dropdown.options.Count)
            {
                dropdown.options[optionIndex].text = translatedText;
                dropdown.RefreshShownValue(); // Update the displayed value
            }
        }));
    }
}

    }

 parent of 1977939 (Merge branch 'Module-1-Ramses-Senanur-and-Daniil' of https://github.com/HongGith/MRCane into Module-1-Ramses-Senanur-and-Daniil)
=======
    }

>>>>>>> parent of 1977939 (Merge branch 'Module-1-Ramses-Senanur-and-Daniil' of https://github.com/HongGith/MRCane into Module-1-Ramses-Senanur-and-Daniil)
=======
    }

>>>>>>> parent of 1977939 (Merge branch 'Module-1-Ramses-Senanur-and-Daniil' of https://github.com/HongGith/MRCane into Module-1-Ramses-Senanur-and-Daniil)
    private void OnLanguageChanged(string newLanguage)
    {
        Debug.Log($"SettingsMenu: Language changed to {newLanguage}");

        if (multiLanguageManager == null)
        {
            Debug.LogError("MultiLanguageManager is null. Cannot update UI elements.");
            return;
        }

        TranslateMenuOptions();

        string updatedWelcomeText = "Welcome to the Settings Menu!";
        multiLanguageManager.TranslateAndSpeak(updatedWelcomeText, newLanguage);
    }

    public void OnMenuOptionSelected(TextMeshProUGUI selectedText)
{
    if (multiLanguageManager != null)
    {
        multiLanguageManager.TranslateAndSpeak(selectedText.text, multiLanguageManager.CurrentLanguage);
    }
}

    private void OnDestroy()
    {
        if (multiLanguageManager != null)
        {
            multiLanguageManager.OnLanguageChanged -= OnLanguageChanged;
            Debug.Log("Unsubscribed from OnLanguageChanged event.");
        }
    }

    private void Update()
    {
        // Speech rate adjustment for Google TTS is currently not dynamic. Skipped here.
    }

   void InitVariables()
{
    multiLanguageManager = UnityEngine.Object.FindFirstObjectByType<MultiLanguageManager>();

    if (multiLanguageManager == null)
    {
        Debug.LogError("MultiLanguageManager not found in the scene.");
    }

    // Initialize the menu options and cache references
    InitializeMenuOptions();
    CacheButtonReferences();
}

    void LoadSavedHeadControlChoice()
{
    List<TMP_Dropdown.OptionData> options = headRotateModeDrop.options;
    for (int i = 0; i < options.Count; ++i)
    {
        if (options[i].text == headControlChoice)
        {
            headRotateModeDrop.value = i;
            break;
        }
    }
}

    void LoadSavedMoveControlChoice()
{
    moveControlChoice = PlayerPrefs.GetString("MoveControlMode", "Touch");
    List<TMP_Dropdown.OptionData> options = moveControlModeDrop.options;
    for (int i = 0; i < options.Count; ++i)
    {
        if (options[i].text == moveControlChoice)
        {
            moveControlModeDrop.value = i;
            break;
        }
    }
}
    void LoadSavedSpeechRateChoice()
{
    speechRateSlider.value = appSpeechRate;
    speechRateTextBoard.text = appSpeechRate.ToString();
}

    void LoadSavedMeasureSystemChoice()
{
    List<TMP_Dropdown.OptionData> options = measureSystemDrop.options;
    for (int i = 0; i < options.Count; ++i)
    {
        if (options[i].text == measureSystem)
        {
            measureSystemDrop.value = i;
            break;
        }
    }
}

    void LoadSavedUseInstructionChoice()
{
    useInstructionToggle.isOn = useInstruction;
}

    void LoadSavedLanguageChoice()
{
    string savedLanguageCode = PlayerPrefs.GetString("SelectedLanguage", "en-US");
    List<TMP_Dropdown.OptionData> options = languageDropdown.options;
    
    for (int i = 0; i < options.Count; i++)
    {
        string languageCode = options[i].text switch
        {
            "English" => "en-US",
            "Spanish" => "es-ES",
            "Chinese" => "cmn-CN",
            "Turkish" => "tr-TR",
            "Russian" => "ru-RU",
            "French" => "fr-FR",
            "Bengali" => "bn-IN", 
            "Arabic" => "ar-XA",
            _ => "en-US"
        };

        if (languageCode == savedLanguageCode)
        {
            languageDropdown.value = i;
            break;
        }
    }

    multiLanguageManager.SwitchLanguage(savedLanguageCode);
    Debug.Log($"Language dropdown set to: {savedLanguageCode}");
}

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void AvancedSettingsMenu()
    {
        SceneManager.LoadScene("AdvancedSettingsMenu");
    }

    public void SetHeadControl()
    {
        int choiceIdx = headRotateModeDrop.value;
        string newChoice = headRotateModeDrop.options[choiceIdx].text;
        bool isSame = headControlChoice == newChoice;
        headControlChoice = newChoice;

        if (!isSame)
            AdvancedSettingsMenu.nodSpeedThreshold = nodSpeedDict[headControlChoice];

        Debug.Log($"User chooses {headControlChoice} for head rotation.");
    }

    public void SetMoveControl()
    {
        int choiceIdx = moveControlModeDrop.value;
        moveControlChoice = moveControlModeDrop.options[choiceIdx].text;
        PlayerPrefs.SetString("MoveControlMode", moveControlChoice);
        Debug.Log($"User chooses {moveControlChoice} for movement control.");
    }

    public void SetSpeechRate()
    {
        appSpeechRate = (int)speechRateSlider.value;
        speechRateTextBoard.text = appSpeechRate.ToString();
        Debug.Log($"App Speech Rate set to {appSpeechRate}.");
    }

    public void SetMeasureSystem()
    {
        int choiceIdx = measureSystemDrop.value;
        measureSystem = measureSystemDrop.options[choiceIdx].text;
        Debug.Log($"Measurement system set to {measureSystem}.");
    }

    public void SetUseInstruction()
    {
        useInstruction = useInstructionToggle.isOn;
    }

    public void PlaySampleSentence()
    {
        string message = "Sample Sentence: To do shorelining in this app, you must constantly slide your cane from 'right to left' and 'left to right' to identify changes.";
        string lang = multiLanguageManager.CurrentLanguage;
        string apiKey = multiLanguageManager.GetTTSApiKey();
        TTSManager.Instance.Speak(message, lang, apiKey);
    }


public void SetLanguage()
{
    if (languageDropdown == null)
    {
        Debug.LogError("❌ Language dropdown is not assigned. Check Inspector references.");
        return;
    }

    if (multiLanguageManager == null)
    {
        multiLanguageManager = MultiLanguageManager.Instance;
        if (multiLanguageManager == null)
        {
            Debug.LogError("❌ Could not find MultiLanguageManager instance.");
            return;
        }
    }

    try
    {
        int selectedIndex = languageDropdown.value;
        if (selectedIndex < 0 || selectedIndex >= languageDropdown.options.Count)
        {
            Debug.LogError($"❌ Invalid dropdown index: {selectedIndex}");
            return;
        }

        string selectedLanguage = languageDropdown.options[selectedIndex].text;
        
        string languageCode = selectedLanguage switch
        {
            "English" => "en-US",
            "Spanish" => "es-ES",
            "Chinese" => "cmn-CN",
            "Turkish" => "tr-TR",
            "Russian" => "ru-RU",
            "French" => "fr-FR",
            "Bengali" => "bn-IN",
            "Arabic" => "ar-XA",
            _ => "en-US"
        };

        if (multiLanguageManager.CurrentLanguage != languageCode)
        {
            PlayerPrefs.SetString("SelectedLanguage", languageCode);
            PlayerPrefs.Save();
            multiLanguageManager.SwitchLanguage(languageCode);
            Debug.Log($"✅ Language changed to {selectedLanguage} (Code: {languageCode})");

            string confirmationText = $"Language changed to {selectedLanguage}";
            multiLanguageManager.TranslateAndSpeak(confirmationText, languageCode);
        }
    }
    catch (Exception ex)
    {
        Debug.LogError($"❌ Error in SetLanguage: {ex.Message}\n{ex.StackTrace}");
    }
}

    public void OnLanguageDropdownChanged(int index)
    {
        SetLanguage(); // Safer to call SetLanguage() when dropdown changes
    }
}
