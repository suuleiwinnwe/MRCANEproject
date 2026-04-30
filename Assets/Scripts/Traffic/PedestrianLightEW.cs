using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PedestrianLightEW : MonoBehaviour
{
    public TrafficLight trafficLight;

    public bool EWCrossing;
    public bool NSCrossing;

    [Header("Pedestrian Light Meshes")]
    public MeshRenderer eastWestGreen;
    public MeshRenderer eastWestRed;

    [Header("Audio")]
    [SerializeField] private VerbalManager_General verbalManager;
    public string ewStreetName = "Main Street";


    private void Start()
    {
        EWCrossing = false;
        NSCrossing = false;
        LightReset();
        StartCoroutine(CyclePedestrianLights());
    }

    public IEnumerator CyclePedestrianLights()
    {
        while (true)
        {
            yield return new WaitUntil(() => EWCrossing || NSCrossing);

            if (EWCrossing)
            {
                Debug.Log("Pedestrian crossing East-West");
                SetLightColor(eastWestGreen, Color.green);
                SetLightColor(eastWestRed, Color.black);
                verbalManager?.Speak($"Walk signal. Crossing {ewStreetName}, heading East-West.");
                yield return new WaitForSeconds(8f);
                verbalManager?.Speak("5 seconds remaining.");
                yield return new WaitForSeconds(3f);
                verbalManager?.Speak("Warning. Please finish crossing now.");
                yield return new WaitForSeconds(2f);
                SetLightColor(eastWestGreen, Color.black);
                SetLightColor(eastWestRed, Color.red);
                EWCrossing = false;
            }

            if (NSCrossing)
            {
                Debug.Log("Pedestrian crossing North-South");
                SetLightColor(eastWestGreen, Color.black);
                SetLightColor(eastWestRed, Color.red);
                yield return new WaitForSeconds(13f);
                NSCrossing = false;
            }

        }
    }

    void SetLightColor(MeshRenderer meshRenderer, Color color)
    {
        if (meshRenderer != null)
        {
            meshRenderer.sharedMaterial.color = color;
        }
    }

    void LightReset()
    {
        // Reset pedestrian lights to red
        SetLightColor(eastWestGreen, Color.black);
        SetLightColor(eastWestRed, Color.red);
        //SetLightColor(northSouthGreen, Color.black);
        //SetLightColor(northSouthRed, Color.black);
    }
}
