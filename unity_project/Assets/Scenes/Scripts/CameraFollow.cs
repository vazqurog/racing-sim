using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public float moveSmoothness = 8f;
    public float rotSmoothness = 8f;

    public Vector3 moveOffset = new Vector3(0f, 2f, -5f);
    public Vector3 rotOffset = new Vector3(0f, 1f, 0f);

    public float maxLagDistance = 1.5f;

    public Transform carTarget;

    bool hasSnapped = false;

    // FixedUpdate runs every 0.02 seconds and scans for physic changes.
    void FixedUpdate()
    {
        if (carTarget == null)
            return;

        // jump straight to the car on the first frame instead of flying across the map
        if (!hasSnapped)
        {
            SnapToCar();
            hasSnapped = true;
            return;
        }

        FollowCar();
    }

    public void SnapToCar()
    {
        if (carTarget == null)
            return;

        transform.position = carTarget.TransformPoint(moveOffset);
        transform.rotation = GetTargetRotation();
    }

    // FollowCar() calls on HandleMovement() & HandleRotation() to update the cameras position & rotation
    void FollowCar()
    {
        HandleMovement();
        HandleRotation();
    }

    // HandleMovement() updates the cameras position as the car moves, without falling too far behind
    void HandleMovement()
    {
        Vector3 targetPos = carTarget.TransformPoint(moveOffset);
        Vector3 newPos = Vector3.Lerp(transform.position, targetPos, moveSmoothness * Time.deltaTime);

        Vector3 lag = newPos - targetPos;
        if (lag.magnitude > maxLagDistance)
        {
            newPos = targetPos + lag.normalized * maxLagDistance;
        }

        transform.position = newPos;
    }

    // HandleRotation() updates the cameras rotation based on the position of the car
    void HandleRotation()
    {
        transform.rotation = Quaternion.Lerp(transform.rotation, GetTargetRotation(), rotSmoothness * Time.deltaTime);
    }

    Quaternion GetTargetRotation()
    {
        Vector3 direction = carTarget.position - transform.position;
        return Quaternion.LookRotation(direction + rotOffset, Vector3.up);
    }
}
