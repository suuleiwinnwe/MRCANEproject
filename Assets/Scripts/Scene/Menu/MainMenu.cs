using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Manages the main menu functionality including language translation and scene navigation
/// </summary>
public class MainMenu : MonoBehaviour
{   
    // SerializeField attributes allow setting these references in Unity Inspector
    [SerializeField] private TextMeshProUGUI tutorialsText;
    [SerializeField] private TextMeshProUGUI layoutText;
    [SerializeField] private TextMeshProUGUI touchText;
    [SerializeField] private TextMeshProUGUI swingText;
    [SerializeField] private TextMeshProUGUI settingsText;
    [SerializeField] private TextMeshProUGUI quitText;

    private MultiLanguageManager multiLanguageManager;
    private Dictionary<string, string> menuOptions;
    private Dictionary<string, TextMeshProUGUI> buttonTextComponents;

    // Constant for PlayerPrefs key
    private const string LANGUAGE_PREFS_KEY = "SelectedLanguage";
    private const string DEFAULT_LANGUAGE = "en-US";

    private void Start()
    {
        multiLanguageManager = MultiLanguageManager.Instance;

        InitializeMenuOptions();
        CacheButtonReferences();

        multiLanguageManager.OnLanguageChanged += OnLanguageChanged;
        
        string savedLanguage = PlayerPrefs.GetString(LANGUAGE_PREFS_KEY, DEFAULT_LANGUAGE);
        StartCoroutine(SwitchLanguageAndTranslate(savedLanguage));
    }

    private IEnumerator SwitchLanguageAndTranslate(string language)
    {
        if (multiLanguageManager == null)
        {
            Debug.LogError(" MultiLanguageManager is null");
            yield break;
        }

        multiLanguageManager.SwitchLanguage(language);
        yield return null;

        TranslateMenuOptions();
        TranslateAndSpeak("Welcome to Main Menu");
    }

    private void OnDestroy()
    {
        if (multiLanguageManager != null)
        {
            multiLanguageManager.OnLanguageChanged -= OnLanguageChanged;
        }
    }

    private void OnLanguageChanged(string newLanguage)
    {
        TranslateMenuOptions();
    }

    /// <summary>
    /// Initializes the dictionary of menu option keys and their default English texts
    /// </summary>
    private void InitializeMenuOptions()
    {
        menuOptions = new Dictionary<string, string>
        {
            {"tutorials", "Tutorials"},
            {"layout", "Layout"},
            {"touch", "Touch Method"},
            {"swing", "Swing Method"},
            {"settings", "Settings"},
            {"quit", "Quit"}
        };
    }

    /// <summary>
    /// Caches references to UI text components for better performance
    /// </summary>
    private void CacheButtonReferences()
    {
        buttonTextComponents = new Dictionary<string, TextMeshProUGUI>
        {
            {"tutorials", tutorialsText},
            {"layout", layoutText},
            {"touch", touchText},
            {"swing", swingText},
            {"settings", settingsText},
            {"quit", quitText}
        };

        // Validate all components are properly assigned
        foreach (var component in buttonTextComponents)
        {
            if (component.Value == null)
            {
                Debug.LogError($" Text component not assigned for {component.Key}Button");
            }
        }
    }

    /// <summary>
    /// Translates all menu options to the current language
    /// </summary>
    private void TranslateMenuOptions()
    {
        if (multiLanguageManager == null || menuOptions == null)
        {
            Debug.LogError(" Cannot translate - MultiLanguageManager or menuOptions is null");
            return;
        }

        string currentLanguage = multiLanguageManager.CurrentLanguage;
        Debug.Log($" Starting menu translation to: {currentLanguage}");

        foreach (var option in menuOptions)
        {
            if (!buttonTextComponents.ContainsKey(option.Key))
            {
                Debug.LogError($" No text component found for menu option: {option.Key}");
                continue;
            }

            StartCoroutine(multiLanguageManager.TranslateText(option.Value, currentLanguage, translatedText =>
            {
                if (buttonTextComponents[option.Key] != null)
                {
                    buttonTextComponents[option.Key].text = translatedText;
                    Debug.Log($" Translated '{option.Value}' to '{translatedText}'");
                }
            }));
        }
    }

    /// <summary>
    /// Translates and speaks the given text using the MultiLanguageManager
    /// </summary>
    private void TranslateAndSpeak(string text)
    {
        if (string.IsNullOrEmpty(text) || multiLanguageManager == null)
        {
            Debug.LogError(" Invalid text or MultiLanguageManager is null");
            return;
        }
        
        string currentLanguage = multiLanguageManager.CurrentLanguage;
        multiLanguageManager.TranslateAndSpeak(text, currentLanguage);
    }

    // Scene navigation methods
    public void PlayTutorials()
{
    Debug.Log("Tutorial button clicked");
    SceneManager.LoadScene("TutorialMenu");
}

    public void PlayLayoutLearning() => LoadSceneWithAnnouncement("layout", "LayoutLearning");
    public void PlayTouchMethod() => LoadSceneWithAnnouncement("touch", "TouchMethod");
    public void PlaySwingMethod() => LoadSceneWithAnnouncement("swing", "SwingMethod");
    public void OpenSettings() => LoadSceneWithAnnouncement("settings", "SettingsMenu");

    /// <summary>
    /// Helper method to handle scene loading with speech announcement
    /// </summary>
    private void LoadSceneWithAnnouncement(string optionKey, string sceneName)
    {
        TranslateAndSpeak(menuOptions[optionKey]);
        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        TranslateAndSpeak(menuOptions["quit"]);
        Application.Quit();
    }
}

/// <summary>
/// Throwback code for reference, not used in the current implementation
/// </summary>
// Uncomment the following code if you want to keep the old implementation for reference

// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using UnityEngine.SceneManagement;
// using UnityEngine.UI;
// using TMPro;

// public class MainMenu : MonoBehaviour
// {   
//     [SerializeField] private TextMeshProUGUI tutorialsText;
//     [SerializeField] private TextMeshProUGUI layoutText;
//     [SerializeField] private TextMeshProUGUI touchText;
//     [SerializeField] private TextMeshProUGUI swingText;
//     [SerializeField] private TextMeshProUGUI settingsText;
//     [SerializeField] private TextMeshProUGUI quitText;

//     private MultiLanguageManager multiLanguageManager;
//     private Dictionary<string, string> menuOptions;
//     private Dictionary<string, TextMeshProUGUI> buttonTextComponents;

//     public void Start()
//     {
//         multiLanguageManager = MultiLanguageManager.Instance;

//         InitializeMenuOptions();
//         CacheButtonReferences();

//         multiLanguageManager.OnLanguageChanged += OnLanguageChanged;
        
//         string savedLanguage = PlayerPrefs.GetString("SelectedLanguage", "en-US");
//         StartCoroutine(SwitchLanguageAndTranslate(savedLanguage));
//     }

//     private IEnumerator SwitchLanguageAndTranslate(string language)
//     {
//         if (multiLanguageManager == null)
//         {
//             Debug.LogError("❌ MultiLanguageManager is null");
//             yield break;
//         }

//         multiLanguageManager.SwitchLanguage(language);
//         yield return null;

//         TranslateMenuOptions();

//         string welcomeText = "Welcome to Main Menu";
//         if (!string.IsNullOrEmpty(welcomeText))
//         {
//             TranslateAndSpeak(welcomeText);
//         }
//     }

//     private void OnDestroy()
//     {
//         if (multiLanguageManager != null)
//         {
//             multiLanguageManager.OnLanguageChanged -= OnLanguageChanged;
//         }
//     }

//     private void OnLanguageChanged(string newLanguage)
//     {
//         TranslateMenuOptions();
//     }

//     private void InitializeMenuOptions()
//     {
//         menuOptions = new Dictionary<string, string>
//         {
//             {"tutorials", "Tutorials"},
//             {"layout", "Layout"},
//             {"touch", "Touch Method"},
//             {"swing", "Swing Method"},
//             {"settings", "Settings"},
//             {"quit", "Quit"}
//         };
//     }

//    private void CacheButtonReferences()
//     {
//         buttonTextComponents = new Dictionary<string, TextMeshProUGUI>
//         {
//             {"tutorials", tutorialsText},
//             {"layout", layoutText},
//             {"touch", touchText},
//             {"swing", swingText},
//             {"settings", settingsText},
//             {"quit", quitText}
//         };

//         foreach (var component in buttonTextComponents)
//         {
//             if (component.Value == null)
//             {
//                 Debug.LogError($" Text component not assigned for {component.Key}Button");
//             }
//         }
//     }

//     private void TranslateMenuOptions()
// {
//     if (multiLanguageManager == null || menuOptions == null)
//     {
//         Debug.LogError(" Cannot translate - MultiLanguageManager or menuOptions is null");
//         return;
//     }

//     // Validate all text components are assigned
//     foreach (var textComp in buttonTextComponents)
//     {
//         if (textComp.Value == null)
//         {
//             Debug.LogError($" Text component for {textComp.Key} is null!");
//             return;
//         }
//     }

//     string currentLanguage = multiLanguageManager.CurrentLanguage;
//     Debug.Log($" Starting menu translation to: {currentLanguage}");

//     foreach (var option in menuOptions)
//     {
//         if (!buttonTextComponents.ContainsKey(option.Key))
//         {
//             Debug.LogError($" No text component found for menu option: {option.Key}");
//             continue;
//         }

//         StartCoroutine(multiLanguageManager.TranslateText(option.Value, currentLanguage, translatedText =>
//         {
//             if (buttonTextComponents[option.Key] != null)
//             {
//                 buttonTextComponents[option.Key].text = translatedText;
//                 Debug.Log($" Translated '{option.Value}' to '{translatedText}'");
//             }
//         }));
//     }
// }

//     private void TranslateAndSpeak(string text)
//     {
//         if (string.IsNullOrEmpty(text) || multiLanguageManager == null)
//         {
//             Debug.LogError(" Invalid text or MultiLanguageManager is null");
//             return;
//         }
        
//         string currentLanguage = multiLanguageManager.CurrentLanguage;
//         multiLanguageManager.TranslateAndSpeak(text, currentLanguage);
//     }

//     public void PlayTutorials()
//     {
//         TranslateAndSpeak(menuOptions["tutorials"]);
//         SceneManager.LoadScene("TutorialScene");
//     }

//     public void PlayLayoutLearning()
//     {
//         TranslateAndSpeak(menuOptions["layout"]);
//         SceneManager.LoadScene("LayoutLearning");
//     }

//     public void PlayTouchMethod()
//     {
//         TranslateAndSpeak(menuOptions["touch"]);
//         SceneManager.LoadScene("TouchMethod");
//     }

//     public void PlaySwingMethod()
//     {
//         TranslateAndSpeak(menuOptions["swing"]);
//         SceneManager.LoadScene("SwingMethod");
//     }

//     public void OpenSettings()
//     {
//         TranslateAndSpeak(menuOptions["settings"]);
//         SceneManager.LoadScene("SettingsMenu");
//     }

//     public void QuitGame()
//     {
//         TranslateAndSpeak(menuOptions["quit"]);
//         Application.Quit();
//     }
// }