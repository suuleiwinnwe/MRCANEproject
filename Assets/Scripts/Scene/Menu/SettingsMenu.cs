using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsMenu : MonoBehaviour
{
    [Header("UI Labels")]
    [SerializeField] private TextMeshProUGUI headRotationLabel;
    [SerializeField] private TextMeshProUGUI speechRateLabel;
    [SerializeField] private TextMeshProUGUI measureSystemLabel;
    [SerializeField] private TextMeshProUGUI useInstructionLabel;
    [SerializeField] private TextMeshProUGUI movementModeLabel;
    [SerializeField] private TextMeshProUGUI languageModeLabel;
    [SerializeField] private TextMeshProUGUI backButtonText;
    [SerializeField] private TextMeshProUGUI advancedSettingsText;

    [Header("UI Controls")]
    [SerializeField] private TMP_Dropdown headRotateModeDrop;
    [SerializeField] private TMP_Dropdown measureSystemDrop;
    [SerializeField] private TMP_Dropdown moveControlModeDrop;
    [SerializeField] private TMP_Dropdown languageDropdown;
    [SerializeField] private Slider speechRateSlider;
    [SerializeField] private Toggle useInstructionToggle;

    private MultiLanguageManager multiLanguageManager;

    private void Start()
    {
        multiLanguageManager = MultiLanguageManager.Instance;
        if (multiLanguageManager == null)
        {
            Debug.LogError(" MultiLanguageManager not found!");
            return;
        }

        InitializeUI();
        TranslateMenuOptions();
    }

    private void InitializeUI()
    {
        ValidateComponents();
        SetupDropdowns();
        multiLanguageManager.OnLanguageChanged += OnLanguageChanged;
    }

    private void ValidateComponents()
    {
        var components = new Dictionary<string, UnityEngine.Object>
        {
            { "Head Rotation Label", headRotationLabel },
            { "Speech Rate Label", speechRateLabel },
            { "Measure System Label", measureSystemLabel },
            { "Use Instruction Label", useInstructionLabel },
            { "Movement Mode Label", movementModeLabel },
            { "Language Mode Label", languageModeLabel },
            { "Back Button Text", backButtonText },
            { "Advanced Settings Text", advancedSettingsText },
            { "Head Rotate Mode Dropdown", headRotateModeDrop },
            { "Measure System Dropdown", measureSystemDrop },
            { "Move Control Mode Dropdown", moveControlModeDrop },
            { "Language Dropdown", languageDropdown }
        };

        foreach (var component in components)
        {
            if (component.Value == null)
            {
                Debug.LogError($" {component.Key} not assigned!");
            }
        }
    }

    private void TranslateMenuOptions()
    {
        if (multiLanguageManager == null) return;

        var menuTexts = new Dictionary<string, TextMeshProUGUI>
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
        Debug.Log($" Translating menu options to {currentLanguage}");

        foreach (var menuItem in menuTexts)
        {
            if (menuItem.Value == null) continue;

            StartCoroutine(multiLanguageManager.TranslateText(
                menuItem.Key,
                currentLanguage,
                translatedText =>
                {
                    menuItem.Value.text = translatedText;
                    Debug.Log($" Translated '{menuItem.Key}' to '{translatedText}'");
                    
                    if (UnityEngine.EventSystems.EventSystem.current?.currentSelectedGameObject == menuItem.Value.gameObject)
                    {
                        multiLanguageManager.TranslateAndSpeak(translatedText, currentLanguage);
                    }
                }));
        }

        TranslateDropdowns();
    }

    private void TranslateDropdowns()
    {
        if (headRotateModeDrop != null) 
            TranslateDropdownOptions(headRotateModeDrop, new[] { "Airpod", "AR Face" });
        
        if (measureSystemDrop != null) 
            TranslateDropdownOptions(measureSystemDrop, new[] { "US", "Metric" });
        
        if (moveControlModeDrop != null) 
            TranslateDropdownOptions(moveControlModeDrop, new[] { "Touch", "Swing" });
        
        if (languageDropdown != null) 
            TranslateDropdownOptions(languageDropdown, new[] { "English", "Spanish", "Chinese", "Turkish", "Russian" });
    }

    private void TranslateDropdownOptions(TMP_Dropdown dropdown, string[] options)
    {
        var translatedOptions = new List<string>();
        string currentLanguage = multiLanguageManager.CurrentLanguage;

        foreach (var option in options)
        {
            // Skip translation for specific terms
            if (option == "Airpod" || option == "US" || 
                option == "English" || option == "Spanish" || 
                option == "Chinese" || option == "Turkish" || 
                option == "Russian")
            {
                translatedOptions.Add(option);
                continue;
            }

            StartCoroutine(multiLanguageManager.TranslateText(
                option,
                currentLanguage,
                translatedText =>
                {
                    translatedOptions.Add(translatedText);
                    if (translatedOptions.Count == options.Length)
                    {
                        UpdateDropdownOptions(dropdown, translatedOptions);
                    }
                }));
        }
    }

    private void UpdateDropdownOptions(TMP_Dropdown dropdown, List<string> options)
    {
        dropdown.ClearOptions();
        dropdown.AddOptions(options);
    }

    public void PlaySampleSentence()
    {
        if (multiLanguageManager == null)
        {
            Debug.LogError(" MultiLanguageManager is null");
            return;
        }

        try
        {
            string message = "Sample Sentence: To do shorelining in this app, you must constantly slide your cane from 'right to left' and 'left to right' to identify changes.";
            string lang = multiLanguageManager.CurrentLanguage;
            string apiKey = multiLanguageManager.GetTTSApiKey();

            if (string.IsNullOrEmpty(apiKey))
            {
                Debug.LogError(" TTS API key is missing");
                return;
            }

            TTSManager.Instance.Speak(message, lang, apiKey);
            Debug.Log($"🔊 Playing sample sentence in {lang}");
        }
        catch (Exception ex)
        {
            Debug.LogError($" Error playing sample sentence: {ex.Message}");
        }
    }

    private void OnLanguageChanged(string newLanguage)
    {
        TranslateMenuOptions();
    }

    private void OnDestroy()
    {
        if (multiLanguageManager != null)
        {
            multiLanguageManager.OnLanguageChanged -= OnLanguageChanged;
        }
    }
}