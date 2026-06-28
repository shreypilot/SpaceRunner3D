using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float forwardSpeed = 5f;

    void Update()
    {
        // Auto forward movement
        transform.Translate(Vector3.forward * forwardSpeed * Time.deltaTime);
    }
}
