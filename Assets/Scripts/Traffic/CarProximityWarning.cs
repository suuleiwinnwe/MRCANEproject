using System.Collections;
using UnityEngine;

public class CarProximityWarning : MonoBehaviour
{
    public Transform player;
    public float warningDistance = 5f;
    public float cooldown = 3f;

    [SerializeField] private VerbalManager_General verbalManager;

    private bool onCooldown = false;

    void Update()
    {
        if (player == null || onCooldown) return;

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist < warningDistance)
        {
            StartCoroutine(Warn());
        }
    }

    IEnumerator Warn()
    {
        onCooldown = true;
        verbalManager?.Speak("Warning. Car nearby.");
        yield return new WaitForSeconds(cooldown);
        onCooldown = false;
    }
}
