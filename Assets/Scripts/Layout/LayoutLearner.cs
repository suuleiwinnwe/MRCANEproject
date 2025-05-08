using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using MoreMountains.NiceVibrations;
using UnityEngine.SceneManagement;

public class LayoutLearner : MonoBehaviour
{
    private GameObject lastSelectedObject;
    private AudioSource source;
    private VerbalManager_General verbalManager_General;
    private VibrationManager_Feedback vibrationManagerFb;

    private string objName;

    private string instructions = "Welcome to the Learning Layout Module! This guide will help you build a mental map of the layout through simple touch interactions. Explore and learn room layouts by touching the screen and moving the touchscreen from top to bottom, left to right.";
    private string instructions2 = ""; // Store the translated version

    private List<string> ignoreLst = new List<string>() { "Window", "Floor" };
    string mainMenu; // Stores the main menu scene name

    public float doubleClickTime = 0.2f; // Double-click interval (seconds)
    private float lastClickTime = 0f;    // Track last click time

    private void Start()
    {
        mainMenu = "MainMenu"; // Initialize the main menu scene name
        string savedLanguage = PlayerPrefs.GetString("SelectedLanguage", "en-US");
        MultiLanguageManager.Instance.SwitchLanguage(savedLanguage);

        StartCoroutine(MultiLanguageManager.Instance.TranslateText(instructions, MultiLanguageManager.Instance.CurrentLanguage, translated =>
        {
            instructions2 = translated;
            verbalManager_General.Speak(instructions2);
        }));
    }

    private void Update()
    {
#if UNITY_IOS && !UNITY_EDITOR
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            DetectTouchDoubleTap();

            if (touch.phase == TouchPhase.Began || touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
            {
                Ray ray = Camera.main.ScreenPointToRay(touch.position);
                RaycastHit hit;

                if (Physics.Raycast(ray, out hit))
                {
                    GameObject selectedObject = hit.collider.gameObject;
                    Debug.Log("Tapped on: " + selectedObject.name);

                    if (selectedObject == lastSelectedObject)
                        return;

                    if (lastSelectedObject != null)
                    {
                        source = lastSelectedObject.GetComponent<AudioSource>();
                        if (source)
                            source.Stop();
                        MMVibrationManager.StopAllHaptics();
                        Renderer lastRenderer = lastSelectedObject.GetComponent<Renderer>();
                        if (lastRenderer != null)
                            lastRenderer.material.color = Color.white;
                    }

                    // 🎯 [COMMENTED OUT]
                    // This block plays any attached AudioSource clip, causing unwanted piano sounds.
                    // We want to ONLY hear the translated spoken name (via TTS), so we disable it.
                    //
                    // source = selectedObject.GetComponent<AudioSource>();
                    // if (source)
                    //     source.Play();

                    string name = selectedObject.transform.parent.name;
                    if (!ignoreLst.Contains(name))
                    {
                        objName = name;

                        StartCoroutine(MultiLanguageManager.Instance.TranslateText(name, MultiLanguageManager.Instance.CurrentLanguage, translated =>
                        {
                            string fallback = string.IsNullOrEmpty(translated) ? name : translated;
                            SpeakFeedbackVerbal(fallback);
                        }));

                        MMVibrationManager.ContinuousHaptic(1f, 1f, 0.1f, HapticTypes.Failure, this, true);
                    }

                    Renderer objectRenderer = selectedObject.GetComponent<Renderer>();
                    if (objectRenderer != null)
                        objectRenderer.material.color = Color.red;

                    lastSelectedObject = selectedObject;
                }
            }
        }
        else
        {
            if (lastSelectedObject != null)
            {
                source = lastSelectedObject.GetComponent<AudioSource>();
                if (source)
                    source.Stop();
            }
        }
#endif

#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                GameObject selectedObject = hit.collider.gameObject;
                Debug.Log("Clicked on: " + selectedObject.name);

                if (lastSelectedObject != null)
                {
                    source = lastSelectedObject.GetComponent<AudioSource>();
                    if (source)
                        source.Stop();
                    Renderer lastRenderer = lastSelectedObject.GetComponent<Renderer>();
                    if (lastRenderer != null)
                        lastRenderer.material.color = Color.white;
                }

                // [COMMENTED OUT]
                // This block plays any attached AudioSource clip, causing unwanted piano sounds.
                // We want to ONLY hear the translated spoken name (via TTS), so we disable it.
                //
                // source = selectedObject.GetComponent<AudioSource>();
                // if (source)
                //     source.Play();

                string editorName = selectedObject.transform.parent.name;

                StartCoroutine(MultiLanguageManager.Instance.TranslateText(editorName, MultiLanguageManager.Instance.CurrentLanguage, translated =>
                {
                    string fallback = string.IsNullOrEmpty(translated) ? editorName : translated;
                    SpeakFeedbackVerbal(fallback);
                }));

                Renderer objectRenderer = selectedObject.GetComponent<Renderer>();
                if (objectRenderer != null)
                    objectRenderer.material.color = Color.red;

                lastSelectedObject = selectedObject;
            }
        }
#endif
    }

    public void SpeakFeedbackVerbal(string finalText)
    {
        Debug.Log("🔊 SpeakFeedbackVerbal() called with: " + finalText);

        string languageCode = MultiLanguageManager.Instance.CurrentLanguage;
        string apiKey = MultiLanguageManager.Instance.GetTTSApiKey();

        if (TTSManager.Instance != null)
        {
            TTSManager.Instance.Speak(finalText, languageCode, apiKey);
        }
        else
        {
            Debug.LogError("TTSManager.Instance is null. Ensure TTSManager is properly initialized.");
        }
    }

    public void StopVerbalFeedback()
    {
        if (UAP_AccessibilityManager.IsSpeaking())
            UAP_AccessibilityManager.StopSpeaking();
    }

    private void DetectMouseDoubleClick()
    {
        if (Input.GetMouseButtonDown(0))
        {
            float currentTime = Time.time;

            if (currentTime - lastClickTime <= doubleClickTime)
            {
                SceneJumpHelper.ResetThenSwitchScene(mainMenu);
            }

            lastClickTime = currentTime;
        }
    }

    private void DetectTouchDoubleTap()
    {
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                float currentTime = Time.time;

                if (currentTime - lastClickTime <= doubleClickTime)
                {
                    SceneManager.LoadScene(mainMenu);
                }

                lastClickTime = currentTime;
            }
        }
    }
}
