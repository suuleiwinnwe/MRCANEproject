using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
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
            ClearAndTranslateDropdownOptions();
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

        Dictionary<string, Text> menuTexts = new()
        {
            { "Head Rotation Mode", headRotateModeDrop.transform.parent.GetComponentInChildren<Text>() },
            { "Speech Rate", speechRateSlider.transform.parent.GetComponentInChildren<Text>() },
            { "Measurement System", measureSystemDrop.transform.parent.GetComponentInChildren<Text>() },
            { "Use Instructions", useInstructionToggle.transform.parent.GetComponentInChildren<Text>() },
            { "Movement Mode", moveControlModeDrop.transform.parent.GetComponentInChildren<Text>() },
            { "Language", languageDropdown.transform.parent.GetComponentInChildren<Text>() }
        };

        string currentLanguage = multiLanguageManager.CurrentLanguage;

        foreach (var menuItem in menuTexts)
        {
            StartCoroutine(multiLanguageManager.TranslateText(menuItem.Key, currentLanguage, translatedText =>
            {
                if (menuItem.Value != null)
                {
                    menuItem.Value.text = translatedText;
                    if (UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject == menuItem.Value.gameObject)
                    {
                        multiLanguageManager.TranslateAndSpeak(translatedText, currentLanguage);
                    }
                }
            }));
        }
    }

    private void TranslateDropdownOptions()
{
    if (multiLanguageManager == null) return;

    string currentLanguage = multiLanguageManager.CurrentLanguage;

    // Translate Head Rotation Mode dropdown
    multiLanguageManager.TranslateDropdown(
        headRotateModeDrop,
        new List<string> { "Airpod", "AR Face" },
        currentLanguage
    );

    // Translate Measurement System dropdown
    multiLanguageManager.TranslateDropdown(
        measureSystemDrop,
        new List<string> { "US", "Metric" },
        currentLanguage
    );

    // Translate Movement Mode dropdown
    multiLanguageManager.TranslateDropdown(
        moveControlModeDrop,
        new List<string> { "Touch", "Auto" },
        currentLanguage
    );

    // Translate Language dropdown
    multiLanguageManager.TranslateDropdown(
        languageDropdown,
        new List<string> { "English", "Spanish", "Chinese", "Turkish", "Russian" },
        currentLanguage
    );
}

private void ClearAndTranslateDropdownOptions()
{
    if (multiLanguageManager == null) return;

    string currentLanguage = multiLanguageManager.CurrentLanguage;

    // Clear and translate Head Rotation Mode dropdown
    headRotateModeDrop.ClearOptions();
    multiLanguageManager.TranslateDropdown(
        headRotateModeDrop,
        new List<string> { "Airpod", "AR Face" },
        currentLanguage
    );

    // Clear and translate Measurement System dropdown
    measureSystemDrop.ClearOptions();
    multiLanguageManager.TranslateDropdown(
        measureSystemDrop,
        new List<string> { "US", "Metric" },
        currentLanguage
    );

    // Clear and translate Movement Mode dropdown
    moveControlModeDrop.ClearOptions();
    multiLanguageManager.TranslateDropdown(
        moveControlModeDrop,
        new List<string> { "Touch", "Auto" },
        currentLanguage
    );

    // Clear and translate Language dropdown
    languageDropdown.ClearOptions();
    multiLanguageManager.TranslateDropdown(
        languageDropdown,
        new List<string> { "English", "Spanish", "Chinese", "Turkish", "Russian" },
        currentLanguage
    );
}

    private void OnLanguageChanged(string newLanguage)
{
    Debug.Log($"SettingsMenu: Language changed to {newLanguage}");

    if (multiLanguageManager == null)
    {
        Debug.LogError("MultiLanguageManager is null. Cannot update UI elements.");
        return;
    }

    // Translate dropdown options
    ClearAndTranslateDropdownOptions();

    // Translate other menu options
    TranslateMenuOptions();

    // Update dropdown to reflect the current language
    string selectedLanguage = newLanguage switch
    {
        "en-US" => "English",
        "es-ES" => "Spanish",
        "cmn-CN" => "Chinese",
        "tr-TR" => "Turkish",
        "ru-RU" => "Russian",
        _ => "English"
    };

    for (int i = 0; i < languageDropdown.options.Count; i++)
    {
        if (languageDropdown.options[i].text == selectedLanguage)
        {
            languageDropdown.value = i;
            break;
        }
    }

    // Update and speak the welcome text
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
        multiLanguageManager = FindObjectOfType<MultiLanguageManager>();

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
        _ => "en-US"
    };

    if (multiLanguageManager.CurrentLanguage != languageCode)
    {
        PlayerPrefs.SetString("SelectedLanguage", languageCode);
        PlayerPrefs.Save();
        multiLanguageManager.SwitchLanguage(languageCode);
        Debug.Log($"Language changed to {selectedLanguage} (Code: {languageCode})");

        // Update dropdown to reflect the selected language
        for (int i = 0; i < languageDropdown.options.Count; i++)
        {
            if (languageDropdown.options[i].text == selectedLanguage)
            {
                languageDropdown.value = i;
                break;
            }
        }

        string confirmationText = "Language changed to " + selectedLanguage;
        multiLanguageManager.TranslateAndSpeak(confirmationText, languageCode);
    }
}

    public void OnLanguageDropdownChanged(int index)
    {
        SetLanguage(); // Safer to call SetLanguage() when dropdown changes
    }
}
