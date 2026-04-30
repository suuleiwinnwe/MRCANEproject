using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class TactilePadGenerator : MonoBehaviour
{
    [Header("Intersection Settings")]
    public float intersectionSize = 7f;
    public float sidewalkOffset = 1.5f;
    public float padWidth = 2.5f;
    public float padDepth = 1.2f;
    public float padHeight = 0.05f;

    [Header("Material")]
    public Material tactileMaterial;

    [ContextMenu("Generate Tactile Pads")]
    public void GeneratePads()
    {
        // Remove old pads first
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
#if UNITY_EDITOR
            DestroyImmediate(transform.GetChild(i).gameObject);
#else
            Destroy(transform.GetChild(i).gameObject);
#endif
        }

        Vector3[] positions = new Vector3[]
        {
            new Vector3(-intersectionSize - sidewalkOffset, 0f,  intersectionSize + sidewalkOffset),  // NW
            new Vector3( intersectionSize + sidewalkOffset, 0f,  intersectionSize + sidewalkOffset),  // NE
            new Vector3(-intersectionSize - sidewalkOffset, 0f, -intersectionSize - sidewalkOffset),  // SW
            new Vector3( intersectionSize + sidewalkOffset, 0f, -intersectionSize - sidewalkOffset),  // SE
        };

        string[] names = { "TactilePad_NW", "TactilePad_NE", "TactilePad_SW", "TactilePad_SE" };

        for (int i = 0; i < 4; i++)
            CreatePad(names[i], positions[i]);

#if UNITY_EDITOR
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
#endif
    }

    void CreatePad(string padName, Vector3 position)
    {
        GameObject pad = new GameObject(padName);
        pad.transform.SetParent(this.transform);
        pad.transform.position = position;
        pad.tag = "PlasticTactilePaving";

        GameObject outside = GameObject.CreatePrimitive(PrimitiveType.Cube);
        outside.name = "Outside";
        outside.transform.SetParent(pad.transform);
        outside.transform.localPosition = Vector3.zero;
        outside.transform.localScale = new Vector3(padWidth, padHeight, padDepth);

        Renderer r = outside.GetComponent<Renderer>();
        if (tactileMaterial != null)
            r.material = tactileMaterial;
        else
            r.material.color = new Color(1f, 0.8f, 0f);

#if UNITY_EDITOR
        Undo.RegisterCreatedObjectUndo(pad, "Create Tactile Pad");
#endif
        Debug.Log($"Created tactile pad: {padName} at {position}");
    }
}
