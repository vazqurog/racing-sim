
using UnityEngine;

public class FinishingLineTrigger : MonoBehaviour
{
    [SerializeField] private LapTimer lapTimer;
    [SerializeField] private float minimumLapTime = 2f;

    private void OnTriggerEnter(Collider other)
    {
    Debug.Log("Trigger entered by: " + other.name);

    if (!other.attachedRigidbody)
        return;

    if (!other.attachedRigidbody.CompareTag("Player"))
        return;

    if (lapTimer == null)
        return;

    // First crossing: start the race instead of completing a lap
    if (!lapTimer.RaceStarted)
    {
        lapTimer.StartRace();
        return;
    }

    if (lapTimer.CurrentLapTime < minimumLapTime)
        return;

    lapTimer.CompleteLap();
    }
}
