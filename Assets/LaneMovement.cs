using UnityEngine;

public class LaneMovement : MonoBehaviour
{
    private int lane = 1; // 0 = Left, 1 = Middle, 2 = Right
    private float laneDistance = 1.5f;
    public float laneSwitchSpeed = 10f;

    void Update()
    {
        // PC Keyboard input
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            MoveLeft();
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            MoveRight();
        }

        // Move smoothly toward the lane
        Vector3 targetPosition = transform.position;
        targetPosition.x = (lane - 1) * laneDistance;
        transform.position = Vector3.Lerp(transform.position, targetPosition, laneSwitchSpeed * Time.deltaTime);
    }

    public void MoveLeft()
    {
        if (lane > 0) lane--;  // lane is 0,1,2
    }

    public void MoveRight()
    {
        if (lane < 2) lane++;
    }
}
