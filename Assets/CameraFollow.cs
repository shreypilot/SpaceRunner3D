using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;      // Assign your Player here
    public float smoothSpeed = 0.125f;  // How quickly the camera catches up
    public Vector3 offset = new Vector3(0, 5f, -7f); // Adjust for your scene

    void LateUpdate()
    {
        // Desired position = player's position + offset
        Vector3 desiredPosition = target.position + offset;

        // Smoothly move the camera towards the desired position
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // Apply the new position
        transform.position = smoothedPosition;
    }
}
