using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System;
using UAP;
using UAP.Managers;


public class SettingsMenu : MonoBehaviour
{

    [Header("UI Components")]
    [SerializeField] private TextMeshProUGUI headRotationLabel;
    [SerializeField] private TextMeshProUGUI speechRateLabel;
    [SerializeField] private TextMeshProUGUI measureSystemLabel;
    [SerializeField] private TextMeshProUGUI useInstructionLabel;
    [SerializeField] private TextMeshProUGUI movementModeLabel;
    [SerializeField] private TextMeshProUGUI languageModeLabel;
    [SerializeField] private TextMeshProUGUI backButtonText;
    [SerializeField] private TextMeshProUGUI advancedSettingsText;
    Dropdown headRotateModeDrop;
    Slider speechRateSlider;
    Text speechRateTextBoard;
    Dropdown measureSystemDrop;
    Toggle useInstructionToggle;
    Dropdown moveControlModeDrop;
    Dropdown languageDropdown;
    MultiLanguageManager multiLanguageManager;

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

    private void Start()
    {
        beenActivated = true;
        InitVariables();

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

        var backButton = GameObject.Find("Canvas/SettingsMenu/BackButton/Text (TMP)");
        var advancedButton = GameObject.Find("Canvas/SettingsMenu/AdvancedSettingsButton/Text (TMP)");
    
        Debug.Log($"Back button found: {backButton != null}");
        Debug.Log($"Advanced Settings button found: {advancedButton != null}");
    }

private void TranslateMenuOptions()
{
    if (multiLanguageManager == null)
    {
        Debug.LogError("MultiLanguageManager is null");
        return;
    }

    // Verify all components are assigned
    bool componentsValid = true;
    if (headRotationLabel == null) { Debug.LogError("Head Rotation Label not assigned"); componentsValid = false; }
    if (speechRateLabel == null) { Debug.LogError("Speech Rate Label not assigned"); componentsValid = false; }
    if (measureSystemLabel == null) { Debug.LogError("Measure System Label not assigned"); componentsValid = false; }
    if (useInstructionLabel == null) { Debug.LogError("Use Instruction Label not assigned"); componentsValid = false; }
    if (movementModeLabel == null) { Debug.LogError("Movement Mode Label not assigned"); componentsValid = false; }
    if (languageModeLabel == null) { Debug.LogError("Language Mode Label not assigned"); componentsValid = false; }
    if (backButtonText == null) { Debug.LogError("Back Button Text not assigned"); componentsValid = false; }
    if (advancedSettingsText == null) { Debug.LogError("Advanced Settings Text not assigned"); componentsValid = false; }

    if (!componentsValid) return;

    Dictionary<string, TextMeshProUGUI> menuTexts = new()
    {
        { "Head Rotation Mode:", headRotationLabel },
        { "App Speech Rate:", speechRateLabel },
        { "Measurement System:", measureSystemLabel },
        { "Use Instruction:", useInstructionLabel },
        { "Movement Mode:", movementModeLabel },
        { "Language Mode:", languageModeLabel },
        { "Back", backButtonText },
        { "Advanced Settings", advancedSettingsText }
    };

    string currentLanguage = multiLanguageManager.CurrentLanguage;
    Debug.Log($"Translating menu options to {currentLanguage}");

    foreach (var menuItem in menuTexts)
    {
        StartCoroutine(multiLanguageManager.TranslateText(
            menuItem.Key, 
            currentLanguage, 
            translatedText =>
            {
                if (menuItem.Value != null)
                {
                    menuItem.Value.text = translatedText;
                    Debug.Log($"Translated '{menuItem.Key}' to '{translatedText}'");
                }
            }));
    }

    // Handle dropdown translations
    if (headRotateModeDrop != null) TranslateDropdownOptions(headRotateModeDrop, new[] { "Airpod", "AR Face" });
    if (measureSystemDrop != null) TranslateDropdownOptions(measureSystemDrop, new[] { "US", "Metric" });
    if (moveControlModeDrop != null) TranslateDropdownOptions(moveControlModeDrop, new[] { "Touch", "Swing" });
    if (languageDropdown != null) TranslateDropdownOptions(languageDropdown, new[] { "English", "Spanish", "Chinese" });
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

    public void OnMenuOptionSelected(Text selectedText)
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
        headRotateModeDrop = GameObject.Find("Canvas/SettingsMenu/HeadRotateModeDropdown/Dropdown").GetComponent<Dropdown>();
        speechRateSlider = GameObject.Find("Canvas/SettingsMenu/SpeechRateSlider/Slider").GetComponent<Slider>();
        speechRateTextBoard = GameObject.Find("Canvas/SettingsMenu/SpeechRateSlider/Board").GetComponent<Text>();
        measureSystemDrop = GameObject.Find("Canvas/SettingsMenu/MeasureSystemDropdown/Dropdown").GetComponent<Dropdown>();
        useInstructionToggle = GameObject.Find("Canvas/SettingsMenu/UseInstructionToggle/Toggle").GetComponent<Toggle>();
        moveControlModeDrop = GameObject.Find("Canvas/SettingsMenu/MovementMode/Dropdown").GetComponent<Dropdown>();
        languageDropdown = GameObject.Find("Canvas/SettingsMenu/LanguageModeDropdown/Dropdown").GetComponent<Dropdown>();
        multiLanguageManager = Object.FindFirstObjectByType<MultiLanguageManager>();

        if (multiLanguageManager == null)
        {
            Debug.LogError("MultiLanguageManager not found in the scene.");
        }
    }

    void LoadSavedHeadControlChoice()
    {
        List<Dropdown.OptionData> options = headRotateModeDrop.options;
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
        List<Dropdown.OptionData> options = moveControlModeDrop.options;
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
        List<Dropdown.OptionData> options = measureSystemDrop.options;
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

        for (int i = 0; i < languageDropdown.options.Count; i++)
        {
            string languageCode = languageDropdown.options[i].text switch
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
    if (UAP_AccessibilityManager.Instance == null || !UAP_AccessibilityManager.IsEnabled())
    {
        Debug.LogError("UAP_AccessibilityManager is not initialized or enabled");
        return;
    }

    if (multiLanguageManager == null)
    {
        Debug.LogError("MultiLanguageManager is null");
        return;
    }

    try
    {
        string message = "Sample Sentence: To do shorelining in this app, you must constantly slide your cane from 'right to left' and 'left to right' to identify changes.";
        string lang = multiLanguageManager.CurrentLanguage;
        string apiKey = multiLanguageManager.GetTTSApiKey();

        if (string.IsNullOrEmpty(apiKey))
        {
            Debug.LogError("TTS API key is missing");
            return;
        }

        TTSManager.Instance.Speak(message, lang, apiKey);
        Debug.Log($"Playing sample sentence in {lang}");
    }
    catch (Exception ex)
    {
        Debug.LogError($"Error playing sample sentence: {ex.Message}");
    }
}
    public void SetLanguage()
    {
        if (languageDropdown == null || multiLanguageManager == null)
        {
            Debug.LogError("Dropdown or MultiLanguageManager not initialized.");
            return;
        }

        int selectedIndex = languageDropdown.value;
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
            Debug.Log($"Language changed to {selectedLanguage} (Code: {languageCode})");

            string confirmationText = "Language changed to " + selectedLanguage;
            multiLanguageManager.TranslateAndSpeak(confirmationText, languageCode);
        }
    }

    public void OnLanguageDropdownChanged(int index)
    {
        SetLanguage(); // Safer to call SetLanguage() when dropdown changes
    }
}
