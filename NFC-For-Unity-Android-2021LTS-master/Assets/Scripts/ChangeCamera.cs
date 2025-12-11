using UnityEngine;

public class ChangeCamera : MonoBehaviour
{
    [Header("Assign your two cameras here")]
    public Camera camera1;
    public Camera camera2;

    public SwipeRotate swipeRotate;

    private bool isCamera1Active = true;

    void Start()
    {
        if (camera1 != null && camera2 != null)
        {
            camera1.enabled = true;
            camera2.enabled = false;
        }
    }

    public void SwitchCamera()
    {
        if (camera1 == null || camera2 == null) return;

        isCamera1Active = !isCamera1Active;
        camera1.enabled = isCamera1Active;
        camera2.enabled = !isCamera1Active;

        if (camera1.enabled == true)
        {
            swipeRotate.canRotate = true;
        }
        else
        {
            swipeRotate.canRotate = false;
        }

        Debug.Log("Switched to " + (isCamera1Active ? camera1.name : camera2.name));
    }
}