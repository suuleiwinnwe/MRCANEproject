using System.Collections;
using UnityEngine;

public class CrosswalkButton : MonoBehaviour
{
    public bool isPressed = false;

    [Header("Audio")]
    [SerializeField] private VerbalManager_General verbalManager;
    [SerializeField] private AudioSource locatorToneSource;
    public float slowTickInterval = 1.0f;
    public float fastTickInterval = 0.25f;

    private bool walkSignalActive = false;

    private void Start()
    {
        StartCoroutine(PlayLocatorTone());
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "CaneBottom" || collision.gameObject.tag == "Cane")
            Press();
    }

    public void Press()
    {
        if (!isPressed)
        {
            isPressed = true;
            verbalManager?.Speak("Crosswalk button pressed. Wait for the walk signal.");
            Debug.Log("Crosswalk button pressed.");
        }
    }

    public void SetWalkSignalActive(bool active)
    {
        walkSignalActive = active;
    }

    public void Reset()
    {
        isPressed = false;
        walkSignalActive = false;
    }

    IEnumerator PlayLocatorTone()
    {
        while (true)
        {
            if (locatorToneSource != null)
                locatorToneSource.Play();

            float interval = walkSignalActive ? fastTickInterval : slowTickInterval;
            yield return new WaitForSeconds(interval);
        }
    }
}
