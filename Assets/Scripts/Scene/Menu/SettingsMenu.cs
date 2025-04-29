using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    Dropdown headRotateModeDrop;                         // The dropdown list that for selecting which mode (Airpod or ARFace) is used to control head rotation in this App
    Slider speechRateSlider;                              // Slider for selecting speech rate
    Text speechRateTextBoard;                            // The text board which show the speech rate to user
    Dropdown measureSystemDrop;                          // The dropdown list that for selecting which measurement system to use in this App
    Toggle useInstructionToggle;                         // Toggle for selecting to use in-game instruction system or not
    Dropdown moveControlModeDrop;                        // Dropdown for selecting movement control mode
    Dropdown languageDropdown;                           // Dropdown for selecting language
    MultiLanguageManager multiLanguageManager;           // Reference to the MultiLanguageManager for handling translations

    public static string headControlChoice = "Airpod";   // [Default = "Airpod"] how to control avatar's head rotation
    public static string measureSystem = "US";           // [Valid value: "US" or "Imperial". Default = US] The default measurement system in this App is "US"
    public static bool useInstruction = false;           // [Default = FALSE] indicates whether to allow using the instruction system or not
    public static string moveControlChoice = "Touch";    // [Default = "Touch"] how to control movement
    public static string languageChoice = "en";
    // [Default = "en"] the default language code

    /* A Dictionary records "speed Thresholds for detecting
     * head nodding". The values are different when user
     * selects different values for "headControlChoice" */
    static Dictionary<string, float> nodSpeedDict = new()
    { { "Airpod", 80f }, { "ARFace", 40f } };

    /* Dynamically provide App speech rate for 
     * different platforms. At the same speech rate
     * number, the speaking speed is actually 
     * different on different platforms. */
#if UNITY_EDITOR
    public static int appSpeechRate = 70;                // [Default = 70] The default speech rate set by our App on Unity Editor. We need this, otherwise when App starts, the speechRate will be set to 70, which is UAP's default value
#endif

#if UNITY_IOS && !UNITY_EDITOR
    public static int appSpeechRate = 60;                // [Default = 60] The default speech rate set by our App on iOS platform.
#endif

    /* Variable shows whether the SettingMenu scene has been activated at least once or not. 
     * If it has been activated at least once ===> TRUE. Otherwise ===> FALSE 
     * It will be used in "HeadRotateSetting.cs" script to print the source of "headControlChoice" ===> its value is "Default" or "User choice"
     */
    static public bool beenActivated = false;

    /// <summary>
    /// Function called when the Setting Menu starts.
    /// Setting Menu starts every time when entering the setting menu scene from the main menu
    /// </summary>
    private void Start()
    {
        /* [Note]
        /* When starting Setting Menu scene, the status of toggleGroup will be set to default.
        /* Now the default is: "UseAirpod is checked" and "UseARFace is unchecked" */

        /* Once SettingMenu is activated, update the "beenActivated" variable */
        beenActivated = true;

        /* Initialize important variables */
        InitVariables();

        //Subscribe to language change event

        if (multiLanguageManager != null)
        {
            multiLanguageManager.OnLanguageChanged += OnLanguageChanged;

              // Load saved language
            string savedLanguage = PlayerPrefs.GetString("SelectedLanguage", "en-US");
            multiLanguageManager.SwitchLanguage(savedLanguage);
        }
        else 
        {
            Debug.LogError("MultiLanguageManager not found in the scene.");
        }

        if (!UAP_AccessibilityManager.IsEnabled())
        {
            Debug.LogWarning("⚠️ UAP is not enabled. Enabling now...");     //Adding to test UAP features 
            UAP_AccessibilityManager.EnableAccessibility(true);
        }



        /* Load saved values */
        LoadSavedHeadControlChoice();
        LoadSavedSpeechRateChoice();
        LoadSavedMeasureSystemChoice();
        LoadSavedUseInstructionChoice();
        LoadSaveMoveControlChoice();
        LoadSavedLanguageChoice();


    // Translate and speak buttons
Button[] buttons = FindObjectsByType<Button>(FindObjectsSortMode.None);
foreach (var button in buttons)
{
    TranslateAndSpeakButton(button);
}

// Translate and speak dropdowns
Dropdown[] dropdowns = FindObjectsByType<Dropdown>(FindObjectsSortMode.None);
foreach (var dropdown in dropdowns)
{
    TranslateAndSpeakDropdown(dropdown);
}

        /* Speak the welcome text */
        // Fetch the welcome text dynamically based on the current language
        string welcomeText = multiLanguageManager.GetString("Welcome to the Settings Menu!"); // Replace with the appropriate key for translation
        string lang = multiLanguageManager.CurrentLanguage;
        string apiKey = multiLanguageManager.GetTTSApiKey();
        TTSManager.Instance.Speak(welcomeText, lang, apiKey);
        // Speak the translated welcome text
        Debug.Log(welcomeText);
    }

    private void TranslateMenuOptions() 
    {
    if (multiLanguageManager == null) return;

    // Translate labels
    multiLanguageManager.TranslateUIElement(headRotateModeDrop.transform.parent.GetComponentInChildren<Text>(), "Head Rotation Mode");
    multiLanguageManager.TranslateUIElement(speechRateSlider.transform.parent.GetComponentInChildren<Text>(), "App Speech Rate");
    multiLanguageManager.TranslateUIElement(measureSystemDrop.transform.parent.GetComponentInChildren<Text>(), "Measurement System");
    multiLanguageManager.TranslateUIElement(useInstructionToggle.transform.parent.GetComponentInChildren<Text>(), "Use Instructions");
    multiLanguageManager.TranslateUIElement(moveControlModeDrop.transform.parent.GetComponentInChildren<Text>(), "Movement Mode");
    multiLanguageManager.TranslateUIElement(languageDropdown.transform.parent.GetComponentInChildren<Text>(), "Language");

    // Translate dropdown options
    multiLanguageManager.TranslateDropdown(headRotateModeDrop, new List<string> { "Airpod", "AR Face" });
    multiLanguageManager.TranslateDropdown(measureSystemDrop, new List<string> { "US", "Metric" });
    multiLanguageManager.TranslateDropdown(moveControlModeDrop, new List<string> { "Touch", "Auto" });

    // Language names typically stay in their native form
    languageDropdown.ClearOptions();
    languageDropdown.AddOptions(new List<string> { "English", "Español", "中文", "Türkçe", "Русский" });
}
// {
//     if (multiLanguageManager == null) return;

//     // Dictionary of menu options to translate
//     Dictionary<string, Text> menuTexts = new Dictionary<string, Text>
//     {
//         { "Head Rotation Mode", headRotateModeDrop.transform.parent.GetComponentInChildren<Text>() },
//         { "App Speech Rate", speechRateSlider.transform.parent.GetComponentInChildren<Text>() },
//         { "Measurement System", measureSystemDrop.transform.parent.GetComponentInChildren<Text>() },
//         { "Use Instruction", useInstructionToggle.transform.parent.GetComponentInChildren<Text>() },
//         { "Movement Mode", moveControlModeDrop.transform.parent.GetComponentInChildren<Text>() },
//         { "Language Mode", languageDropdown.transform.parent.GetComponentInChildren<Text>() }
//     };

//     string currentLanguage = multiLanguageManager.CurrentLanguage;

//     foreach (var menuItem in menuTexts)
//     {
//         StartCoroutine(multiLanguageManager.TranslateText(menuItem.Key, currentLanguage, 
//             translatedText =>
//             {
//                 if (menuItem.Value != null)
//                 {
//                     menuItem.Value.text = translatedText;
//                     // Speak the translated text when focused/selected
//                     if (UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject == menuItem.Value.gameObject)
//                     {
//                         multiLanguageManager.TranslateAndSpeak(translatedText, currentLanguage);
//                     }
//                 }
//             }));
//     }
// }
// private void TranslateMenuOptions()
// {
//     if (multiLanguageManager == null) return;

//     // Translate labels
//     multiLanguageManager.TranslateUIElement(headRotateModeDrop.transform.parent.GetComponentInChildren<Text>(), "Head Rotation Mode");
//     multiLanguageManager.TranslateUIElement(speechRateSlider.transform.parent.GetComponentInChildren<Text>(), "App Speech Rate");
//     multiLanguageManager.TranslateUIElement(measureSystemDrop.transform.parent.GetComponentInChildren<Text>(), "Measurement System");
//     multiLanguageManager.TranslateUIElement(useInstructionToggle.transform.parent.GetComponentInChildren<Text>(), "Use Instructions");
//     multiLanguageManager.TranslateUIElement(moveControlModeDrop.transform.parent.GetComponentInChildren<Text>(), "Movement Mode");
//     multiLanguageManager.TranslateUIElement(languageDropdown.transform.parent.GetComponentInChildren<Text>(), "Language");

//     // Translate dropdown options
//     multiLanguageManager.TranslateDropdown(headRotateModeDrop, new List<string> { "Airpod", "AR Face" });
//     multiLanguageManager.TranslateDropdown(measureSystemDrop, new List<string> { "US", "Metric" });
//     multiLanguageManager.TranslateDropdown(moveControlModeDrop, new List<string> { "Touch", "Auto" });

//     // Language names typically stay in their native form
//     languageDropdown.ClearOptions();
//     languageDropdown.AddOptions(new List<string> { "English", "Español", "中文", "Türkçe", "Русский" });
// }


    // Handle language change event
    private void OnLanguageChanged(string newLanguage)
    {
        // Debug.Log($"SettingsMenu: Language changed to {newLanguage}");

        // if (multiLanguageManager == null)
        // {
        //     Debug.LogError("MultiLanguageManager is null. Cannot update UI elements.");
        //     return;
        // }

        // TranslateMenuOptions();
        // // Update the welcome text based on the new language
        // // Fetch the updated welcome text dynamically based on the new language

        // string updatedWelcomeText = multiLanguageManager.GetString("Welcome to the Settings Menu!");
        // multiLanguageManager.TranslateAndSpeak(updatedWelcomeText, newLanguage);

    // Translate labels
    // multiLanguageManager.TranslateUIElement(headRotateModeDrop.transform.parent.GetComponentInChildren<Text>(), "Head Rotation Mode");
    // multiLanguageManager.TranslateUIElement(speechRateSlider.transform.parent.GetComponentInChildren<Text>(), "App Speech Rate");
    // multiLanguageManager.TranslateUIElement(measureSystemDrop.transform.parent.GetComponentInChildren<Text>(), "Measurement System");
    // multiLanguageManager.TranslateUIElement(useInstructionToggle.transform.parent.GetComponentInChildren<Text>(), "Use Instructions");
    // multiLanguageManager.TranslateUIElement(moveControlModeDrop.transform.parent.GetComponentInChildren<Text>(), "Movement Mode");
    // multiLanguageManager.TranslateUIElement(languageDropdown.transform.parent.GetComponentInChildren<Text>(), "Language");

    // // Translate dropdown options
    // multiLanguageManager.TranslateDropdown(headRotateModeDrop, new List<string> { "Airpod", "AR Face" });
    // multiLanguageManager.TranslateDropdown(measureSystemDrop, new List<string> { "US", "Metric" });
    // multiLanguageManager.TranslateDropdown(moveControlModeDrop, new List<string> { "Touch", "Auto" });

    // // Language names typically stay in their native form
    // languageDropdown.ClearOptions();
    // languageDropdown.AddOptions(new List<string> { "English", "Español", "中文", "Türkçe", "Русский" });
    
    if (multiLanguageManager == null) return;

    // Re-translate and speak buttons
    Button[] buttons = FindObjectsByType<Button>(FindObjectsSortMode.None);
    foreach (var button in buttons)
    {
        if (button == null) continue;
        TranslateAndSpeakButton(button);
    }

    // Re-translate and speak dropdowns
    Dropdown[] dropdowns = FindObjectsByType<Dropdown>(FindObjectsSortMode.None);
    foreach (var dropdown in dropdowns)
    {
        if (dropdown == null) continue;
        TranslateAndSpeakDropdown(dropdown);
    }

    // Update and speak the welcome text
    string updatedWelcomeText = multiLanguageManager.GetString("Welcome to the Settings Menu!");
    multiLanguageManager.TranslateAndSpeak(updatedWelcomeText, newLanguage);

}
    

    // Add this method to handle menu option selection
public void OnMenuOptionSelected(Text selectedText)
{
    if (multiLanguageManager != null)
    {
        multiLanguageManager.TranslateAndSpeak(selectedText.text, multiLanguageManager.CurrentLanguage);
    }
}
    // Speak 

    // Update UI elements or re-fetch translated strings if needed
    //     VerbalManager_General verbalManager = GetComponent<VerbalManager_General>();
        
        
    //     if (verbalManager != null)
    //     {
    //         verbalManager.Speak(updatedWelcomeText);
    //     }
    //     else
    //     {
    //         Debug.LogError("VerbalManager_General component not found.");
    //     }
    //     //List of labels to re-translate and speak
    //     List<string> labelsToTranslateAndSpeak = new List<string>
    //     {
    //         "Head Rotation Mode",
    //         "App Speech Rate",
    //         "Measurement System",
    //         "Use Instruction",
    //         "Movement Mode",
    //         "Language Mode",
    //         "Welcome to the Settings Menu!"
    //     };

    //     foreach (string label in labelsToTranslateAndSpeak)
    //     {
    //         StartCoroutine(multiLanguageManager.TranslateText(label, newLanguage, translatedText =>
    //         {
    //             string fallback = string.IsNullOrEmpty(translatedText) ? label : translatedText;

    //             if (TTSManager.Instance != null)
    //             {
    //                 TTSManager.Instance.Speak(fallback, newLanguage, multiLanguageManager.GetTTSApiKey());
    //             }
    //             else
    //             {
    //                 Debug.LogError("TTSManager is not initialized.");
    //             }

    //         }));
    //     } 

    // }   

    //Unsubscribe from the event when the object is destroyed 
    private void OnDestroy()
    {
        if (multiLanguageManager != null)
        {
            multiLanguageManager.OnLanguageChanged -= OnLanguageChanged;
            Debug.Log("Unsubscribed from OnLanguageChanged event.");
        }
    }
    /// <summary>
    /// Function enables immediately applying new speech rate when user updates the rate in settingsMenu scene
    /// </summary>
    // Place these methods outside of any other method or block in the SettingsMenu class
private void TranslateAndSpeakButton(Button button)
{
    if (button == null || multiLanguageManager == null) return;

    Text buttonText = button.GetComponentInChildren<Text>();
    if (buttonText == null)
    {
        Debug.LogWarning($"Button '{button.name}' does not have a Text component.");
        return;
    }

    string originalText = buttonText.text;

    // Translate the button text
    multiLanguageManager.TranslateText(originalText, multiLanguageManager.CurrentLanguage, translatedText =>
    {
        if (!string.IsNullOrEmpty(translatedText))
        {
            buttonText.text = translatedText;

            // Speak the translated text
            multiLanguageManager.TranslateAndSpeak(translatedText, multiLanguageManager.CurrentLanguage);
        }
    });
}

public void TranslateAndSpeakDropdown(Dropdown dropdown)
{
    if (dropdown == null || multiLanguageManager == null) return;

    List<string> originalOptions = new List<string>();
    foreach (var option in dropdown.options)
    {
        originalOptions.Add(option.text);
    }

    // Translate dropdown options
    multiLanguageManager.TranslateDropdown(dropdown, originalOptions);

    // Add a listener to speak the selected option when changed
    dropdown.onValueChanged.AddListener(index =>
    {
        string selectedOption = dropdown.options[index].text;
        multiLanguageManager.TranslateAndSpeak(selectedOption, multiLanguageManager.CurrentLanguage);
    });
}
    private void Update()
    {
        /* Modify UAP's speech rate if the speech rate in SettingsMenu.cs is changed */

        // Speech rate adjustment for Google TTS is currently not dynamic. Skipped here.

        //if (UAP_AccessibilityManager.GetSpeechRate() != appSpeechRate)
        //    UAP_AccessibilityManager.SetSpeechRate(appSpeechRate);
    }

    /// <summary>
    /// Function initializes member variables of this class as preparation
    /// </summary>
    void InitVariables()
    {
        headRotateModeDrop = GameObject.Find("Canvas/SettingsMenu/HeadRotateModeDropdown/Dropdown").GetComponent<Dropdown>();
        speechRateSlider = GameObject.Find("Canvas/SettingsMenu/SpeechRateSlider/Slider").GetComponent<Slider>();
        speechRateTextBoard = GameObject.Find("Canvas/SettingsMenu/SpeechRateSlider/Board").GetComponent<Text>();
        measureSystemDrop = GameObject.Find("Canvas/SettingsMenu/MeasureSystemDropdown/Dropdown").GetComponent<Dropdown>();
        useInstructionToggle = GameObject.Find("Canvas/SettingsMenu/UseInstructionToggle/Toggle").GetComponent<Toggle>();
        moveControlModeDrop = GameObject.Find("Canvas/SettingsMenu/MovementMode/Dropdown").GetComponent<Dropdown>();
        languageDropdown = GameObject.Find("Canvas/SettingsMenu/LanguageModeDropdown/Dropdown").GetComponent<Dropdown>();
        multiLanguageManager = FindFirstObjectByType<MultiLanguageManager>();

        if (multiLanguageManager == null)
        {
            Debug.LogError("MultiLanguageManager not found in the scene.");
        }
    }

    /// <summary>
    /// Function sets the saved "headControlChoice" value to the dropdown list
    /// </summary>
    void LoadSavedHeadControlChoice()
    {
        /* Assign the value */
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

    /// <summary>
    /// Function sets the saved "moveControlChoice" value to the dropdown list
    /// </summary>
    void LoadSaveMoveControlChoice()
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

    /// <summary>
    /// Function sets the saved "appSpeechRate" value to the slider on UI to reflect the previous user's choice
    /// </summary>
    void LoadSavedSpeechRateChoice()
    {
        /* Set the slider to the saved value */
        speechRateSlider.value = appSpeechRate;

        /* Also set the text board to reflect the saved value */
        speechRateTextBoard.text = appSpeechRate.ToString();
    }

    /// <summary>
    /// Function sets the saved "MeasureSystem" value to the dropdown list
    /// </summary>
    void LoadSavedMeasureSystemChoice()
    {
        /* Assign the value */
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

    /// <summary>
    /// Function sets the saved "useInstruction" value to the toggle
    /// </summary>
    void LoadSavedUseInstructionChoice()
    {
        useInstructionToggle.isOn = useInstruction;
    }

    /// <summary>
    /// Function sets the saved "languageChoice" value to the dropdown list
    /// </summary>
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

    /// <summary>
    /// Function brings user back to the MainMenu
    /// </summary>
    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    /// <summary>
    /// Function brings user to the Advanced Settings Menu
    /// </summary>
    public void AvancedSettingsMenu()
    {
        SceneManager.LoadScene("AdvancedSettingsMenu");
    }

    /// <summary>
    /// Function uses the value in the HeadRotateModeDropdown to set the "headControlChoice" value in this class
    /// </summary>
    public void SetHeadControl()
    {
        int choiceIdx = headRotateModeDrop.value;
        string newChoice = headRotateModeDrop.options[choiceIdx].text;
        bool isSame = headControlChoice == newChoice;
        headControlChoice = newChoice;

        if (!isSame)
            AdvancedSettingsMenu.nodSpeedThreshold = nodSpeedDict[headControlChoice];

        Debug.Log($"User chooses to use {headControlChoice} to control head rotation!");
    }

    /// <summary>
    /// Function uses the value in the MoveControlModeDropdown to set the "moveControlChoice" value in this class
    /// </summary>
    public void SetMoveControl()
    {
        int choiceIdx = moveControlModeDrop.value;
        moveControlChoice = moveControlModeDrop.options[choiceIdx].text;
        PlayerPrefs.SetString("MoveControlMode", moveControlChoice);

        Debug.Log($"User chooses to use {moveControlChoice} to control Movement!");
    }

    /// <summary>
    /// Function uses the value on the SpeechRateSlider to set the "appSpeechRate" variable in this class 
    /// </summary>
    public void SetSpeechRate()
    {
        appSpeechRate = (int)speechRateSlider.value;
        speechRateTextBoard.text = appSpeechRate.ToString();

        Debug.Log($"User chooses to set App Speech Rate to {appSpeechRate}.");
    }

    /// <summary>
    /// Function uses the value in the MeasureSystemDropdown to set the "measureSystem" value in this class
    /// </summary>
    public void SetMeasureSystem()
    {
        int choiceIdx = measureSystemDrop.value;
        measureSystem = measureSystemDrop.options[choiceIdx].text;

        Debug.Log($"User chooses to use '{measureSystem}' measurement system.");
    }

    /// <summary>
    /// Function uses the value in the UseInstructionToggle to set the "useInstruction" variable in this class
    /// </summary>
    public void SetUseInstruction()
    {
        useInstruction = useInstructionToggle.isOn;
    }

    /// <summary>
    /// Function plays a sample sentence after user changes the UAP speech rate
    /// Will be called as a callback function under the "Accessible Slider"
    /// </summary>
    public void PlaySampleSentence()
    {
        string message = "Sample Sentence: To do shorelining in this app, you also need to constantly slide your cane from 'right to left' and 'left to right' to identify the change of sliding pattern.";
        string lang = multiLanguageManager.CurrentLanguage;
        string apiKey = multiLanguageManager.GetTTSApiKey();
        TTSManager.Instance.Speak(message, lang, apiKey);

    }

    /// <summary>
    /// Function uses the value in the LanguageDropdown to set the "languageChoice" value in this class
    /// </summary>
    /// 
    private bool isSwitchingLanguage = false;
    
public void SetLanguage()
{
    if (isSwitchingLanguage) return; // Prevent multiple calls during switching
    isSwitchingLanguage = true;

    if (languageDropdown == null || multiLanguageManager == null)
    {
        Debug.LogError("Dropdown or MultiLanguageManager not initialized.");
        isSwitchingLanguage = false;
        return;
    }

    int selectedIndex = languageDropdown.value;
    if (selectedIndex < 0 || selectedIndex >= languageDropdown.options.Count)
    {
        Debug.LogError("Invalid language dropdown selection.");
        isSwitchingLanguage = false;
        return;
    }

    string selectedLanguage = languageDropdown.options[selectedIndex].text;

    // Map dropdown text to language codes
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
        multiLanguageManager.SwitchLanguage(languageCode);
        PlayerPrefs.SetString("SelectedLanguage", languageCode);
        PlayerPrefs.Save();
    }

    isSwitchingLanguage = false;
}
}