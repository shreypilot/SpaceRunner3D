using UnityEngine;

public class SwipeControl : MonoBehaviour
{
    private Vector2 startTouchPosition;
    private Vector2 endTouchPosition;
    private LaneMovement laneMovement;

    void Start()
    {
        laneMovement = GetComponent<LaneMovement>();
    }

    void Update()
    {
        // Only run if touch is present
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                startTouchPosition = touch.position;
            }

            if (touch.phase == TouchPhase.Ended)
            {
                endTouchPosition = touch.position;
                DetectSwipe();
            }
        }
    }

    void DetectSwipe()
    {
        float swipeX = endTouchPosition.x - startTouchPosition.x;

        // Minimum swipe distance to detect
        if (Mathf.Abs(swipeX) > 50)
        {
            if (swipeX > 0)
                laneMovement.MoveRight();
            else
                laneMovement.MoveLeft();
        }
    }
}
