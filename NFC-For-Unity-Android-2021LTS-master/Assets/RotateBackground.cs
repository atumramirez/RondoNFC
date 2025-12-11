using UnityEngine;

public class RotateBackground : MonoBehaviour
{
    public float rotationSpeed = 0.2f;
    public Vector3 rotationAxis = Vector3.forward;

    private Vector2 lastTouchPosition;
    private bool isDragging = false;

    void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        HandleMouseInput();
#elif UNITY_ANDROID || UNITY_IOS
        HandleTouchInput();
#endif
    }

    void HandleMouseInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            lastTouchPosition = Input.mousePosition;
            isDragging = true;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }

        if (isDragging)
        {
            Vector2 currentPos = Input.mousePosition;
            float deltaX = currentPos.x - lastTouchPosition.x;
            transform.Rotate(rotationAxis, -deltaX * rotationSpeed, Space.World);
            lastTouchPosition = currentPos;
        }
    }

    void HandleTouchInput()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            switch (touch.phase)
            {
                case TouchPhase.Began:
                    lastTouchPosition = touch.position;
                    isDragging = true;
                    break;
                case TouchPhase.Moved:
                    float deltaX = touch.position.x - lastTouchPosition.x;
                    transform.Rotate(rotationAxis, -deltaX * rotationSpeed, Space.World);
                    lastTouchPosition = touch.position;
                    break;
                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    isDragging = false;
                    break;
            }
        }
    }
}
