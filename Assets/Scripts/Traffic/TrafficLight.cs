using System.Collections;
using UnityEngine;

public class TrafficLight : MonoBehaviour
{
    public int lightSignal; // 0 = East/West Green, 1 = North/South Green, 2 = ALL red
    public PedestrianLightEW pedestrianLightEW;
    public PedestrianLightNS pedestrianLightNS;

    [Header("Crosswalk Buttons")]
    public CrosswalkButton ewButton;
    public CrosswalkButton nsButton;

    [Header("East-West Light Meshes")]
    public MeshRenderer eastWestGreen;
    public MeshRenderer eastWestYellow;
    public MeshRenderer eastWestRed;

    [Header("North-South Light Meshes")]
    public MeshRenderer northSouthGreen;
    public MeshRenderer northSouthYellow;
    public MeshRenderer northSouthRed;

    private void Start()
    {
        LightReset();
        //Debug.Log("Traffic Light System Initialized");
        StartCoroutine(CycleTrafficLights());
    }

    public IEnumerator CycleTrafficLights()
    {
        while (true)
        {
            // EAST-WEST GREEN, NORTH-SOUTH RED
            Debug.Log("EAST-WEST GREEN");
            lightSignal = 0;
            SetLightColor(eastWestGreen, Color.green);
            SetLightColor(northSouthRed, Color.red);
            yield return new WaitForSeconds(10f);

            // EAST-WEST YELLOW, NORTH-SOUTH RED
            Debug.Log("EAST-WEST YELLOW");
            SetLightColor(eastWestGreen, Color.black);
            SetLightColor(eastWestYellow, Color.yellow);
            yield return new WaitForSeconds(3f);

            // ALL RED - LPI: wait for button press, then pedestrians get head start
            Debug.Log("ALL RED - LPI EW");
            lightSignal = 2;
            SetLightColor(eastWestYellow, Color.black);
            SetLightColor(eastWestRed, Color.red);
            if (ewButton != null)
                yield return new WaitUntil(() => ewButton.isPressed);
            pedestrianLightEW.NSCrossing = false;
            pedestrianLightNS.NSCrossing = false;
            pedestrianLightEW.EWCrossing = true;
            pedestrianLightNS.EWCrossing = true;
            if (ewButton != null) { ewButton.SetWalkSignalActive(true); ewButton.Reset(); }
            yield return new WaitForSeconds(3f);

            // NORTH-SOUTH GREEN, EAST-WEST RED (cars go green 3 seconds after pedestrians)
            Debug.Log("NORTH-SOUTH GREEN");
            lightSignal = 1;
            SetLightColor(northSouthRed, Color.black);
            SetLightColor(northSouthGreen, Color.green);
            yield return new WaitForSeconds(10f);

            // NORTH-SOUTH YELLOW, EAST-WEST RED
            Debug.Log("NORTH-SOUTH YELLOW");
            SetLightColor(northSouthGreen, Color.black);
            SetLightColor(northSouthYellow, Color.yellow);
            yield return new WaitForSeconds(3f);

            // ALL RED - LPI: wait for button press, then pedestrians get head start
            Debug.Log("ALL RED - LPI NS");
            lightSignal = 2;
            SetLightColor(northSouthYellow, Color.black);
            SetLightColor(northSouthRed, Color.red);
            if (nsButton != null)
                yield return new WaitUntil(() => nsButton.isPressed);
            pedestrianLightEW.EWCrossing = false;
            pedestrianLightNS.EWCrossing = false;
            pedestrianLightEW.NSCrossing = true;
            pedestrianLightNS.NSCrossing = true;
            if (nsButton != null) { nsButton.SetWalkSignalActive(true); nsButton.Reset(); }
            yield return new WaitForSeconds(3f);
            
            LightReset();
        }
    }

    void LightReset()
    {
        SetLightColor(eastWestGreen, Color.black);
        SetLightColor(eastWestYellow, Color.black);
        SetLightColor(eastWestRed, Color.black);
        SetLightColor(northSouthGreen, Color.black);
        SetLightColor(northSouthYellow, Color.black);
        SetLightColor(northSouthRed, Color.black);
    }

    void SetLightColor(MeshRenderer renderer, Color color)
    {
        if (renderer != null)
        {
            renderer.sharedMaterial.color = color;
        }
    }

    public bool ShouldGo(int directionOfApproach)
    {
        if (lightSignal == 2)
        {
            return false; // All red, no cars should go
        }
        else if (lightSignal == 0 && (directionOfApproach == 0 || directionOfApproach == 2))
        {
            return true; // East/West green
        }
        else if (lightSignal == 1 && (directionOfApproach == 1 || directionOfApproach == 3))
        {
            return true; // North/South green
        }
        return false;
    }
}
