
using UnityEngine;

public class FinishingLineTrigger : MonoBehaviour
{
    [SerializeField] private LapTimer lapTimer;
    [SerializeField] private float minimumLapTime = 5f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.attachedRigidbody)
            return;

        if (!other.attachedRigidbody.CompareTag("Player"))
            return;

        if (lapTimer == null)
            return;

        if (lapTimer.CurrentLapTime < minimumLapTime)
            return;

        lapTimer.CompleteLap();
    }
}
