using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TutorialMenu : MonoBehaviour
{

    [SerializeField] private TextMeshProUGUI objectTutorialText;
    [SerializeField] private TextMeshProUGUI navigationTutorialText;
    [SerializeField] private TextMeshProUGUI waypointCircleText;
    [SerializeField] private TextMeshProUGUI waypointWalkText;
    [SerializeField] private TextMeshProUGUI shorelineSimpleText;
    [SerializeField] private TextMeshProUGUI trickyScenarioText;
    [SerializeField] private TextMeshProUGUI headNodText;
    [SerializeField] private TextMeshProUGUI scavengerHuntShorelineText;
    [SerializeField] private TextMeshProUGUI scavengerHuntTrainingText;
    [SerializeField] private TextMeshProUGUI shorelineRockText;
    [SerializeField] private TextMeshProUGUI shorelineQuizText;
    [SerializeField] private TextMeshProUGUI gestureAndLaserText;
    [SerializeField] private TextMeshProUGUI mainMenuText;

    private Dictionary<string, string> menuOptions;
    private Dictionary<string, TextMeshProUGUI> buttonTextComponents;

    public void Start()
    {
       InitializeMenuOptions();
        CacheButtonReferences();

        string savedLanguage = PlayerPrefs.GetString("SelectedLanguage", "en-US");
        MultiLanguageManager.Instance.SwitchLanguage(savedLanguage);
        
        // Speak the welcome text
        string welcomeText = "Welcome to Tutorial Menu";
        GetComponent<VerbalManager_General>().Speak(welcomeText);

        TranslateMenuOptions();
    }


    /// <summary>
    /// Function brings user to the interactive question tutorial scene to learn objects
    /// </summary>
    
     private void InitializeMenuOptions()
    {
        menuOptions = new Dictionary<string, string>
        {
            {"object", "Object Tutorial"},
            {"navigation", "Navigation Tutorial"},
            {"waypointCircle", "Waypoint Circle"},
            {"waypointWalk", "Waypoint Walk"},
            {"shorelineSimple", "Shoreline Simple"},
            {"trickyScenario", "Tricky Scenario"},
            {"headNod", "Head Nod Tutorial"},
            {"scavengerHuntShoreline", "Scavenger Hunt Shoreline"},
            {"scavengerHuntTraining", "Scavenger Hunt Training"},
            {"shorelineRock", "Shoreline Rock"},
            {"shorelineQuiz", "Shoreline Quiz"},
            {"gestureAndLaser", "Gesture and Laser"},
            {"mainMenu", "Main Menu"}
        };
    }

    private void CacheButtonReferences()
    {
        buttonTextComponents = new Dictionary<string, TextMeshProUGUI>
        {
            {"object", objectTutorialText},
            {"navigation", navigationTutorialText},
            {"waypointCircle", waypointCircleText},
            {"waypointWalk", waypointWalkText},
            {"shorelineSimple", shorelineSimpleText},
            {"trickyScenario", trickyScenarioText},
            {"headNod", headNodText},
            {"scavengerHuntShoreline", scavengerHuntShorelineText},
            {"scavengerHuntTraining", scavengerHuntTrainingText},
            {"shorelineRock", shorelineRockText},
            {"shorelineQuiz", shorelineQuizText},
            {"gestureAndLaser", gestureAndLaserText},
            {"mainMenu", mainMenuText}
        };
    }

    private void TranslateMenuOptions()
    {
        foreach (var option in menuOptions)
        {
            if (buttonTextComponents.TryGetValue(option.Key, out TextMeshProUGUI textComponent))
            {
                StartCoroutine(MultiLanguageManager.Instance.TranslateText(
                    option.Value,
                    MultiLanguageManager.Instance.CurrentLanguage,
                    translatedText =>
                    {
                        if (textComponent != null)
                        {
                            textComponent.text = translatedText;
                        }
                    }));
            }
        }
    }


        public void ObjectTutorial()
    {
        SceneManager.LoadScene("TutorialPart1_InteractiveQuestionGame");
    }


    /// <summary>
    /// Function brings user to the navigation & exploration tutorial scene
    /// </summary>
    public void NavigationTutorial()
    {
        SceneManager.LoadScene("TutorialPart2_Exploration_NavigationTasks");
    }


    /// <summary>
    /// Function brings user to the way point circle tutorial
    /// </summary>
    public void WayPointCircleTutorial()
    {
        SceneManager.LoadScene("Tutorial_WayPoint_Circle");
    }


    /// <summary>
    /// Function brings user to the way point walk tutorial
    /// </summary>
    public void WayPointWalkTutorial()
    {
        SceneManager.LoadScene("Tutorial_WayPoint_Walk");
    }


    /// <summary>
    /// Function brings user to the shoreline Simple tutorial
    /// </summary>
    public void ShorelineSimpleTutorial()
    {
        SceneManager.LoadScene("Tutorial_Shoreline_Simple");
    }


    /// <summary>
    /// Function brings user to the TrickyScenario training scene
    /// </summary>
    public void PlayTrickyScenario()
    {
        SceneManager.LoadScene("TrickyScenarioWithShoreline");
    }


    /// <summary>
    /// Function brings user to the Head Nod tutorial
    /// </summary>
    public void HeadNodTutorial()
    {
        SceneManager.LoadScene("Tutorial_HeadNod");
    }


    public void PreScavengerHuntShoreline()
    {
        SceneManager.LoadScene("PreScavengerHuntShoreline");
    }


    /// <summary>
    /// Function brings user to the ScavengerHunt training scene
    /// </summary>
    public void PreScavengerHuntTraining()
    {
        SceneManager.LoadScene("PreScavengerHuntTraining");
    }


    /// <summary>
    /// Function brings user to the shoreline Rock tutorial
    /// </summary>
    public void ShorelineRockTutorial()
    {
        SceneManager.LoadScene("Tutorial_Shoreline_Rock");
    }


    /// <summary>
    /// Function brings user to the shoreline Quiz tutorial
    /// </summary>
    public void ShorelineQuizTutorial()
    {
        SceneManager.LoadScene("Tutorial_Shoreline_Quiz");
    }

    /// <summary>
    /// Function brings user to the GestureAndLaser tutorial
    /// </summary>
    public void GestureAndLaserTutorial()
    {
        SceneManager.LoadScene("Tutorial_GestureAndLaser");
    }


    /// <summary>
    /// Function brings user back to the MainMenu
    /// </summary>
    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

}
