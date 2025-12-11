using UnityEngine;

public class CharacterActions : MonoBehaviour
{
    public ChangeCamera _ChangeCamera;
    public void OnTouched()
    {
        Debug.Log(gameObject.name + " was touched!");

        MenuManager.instance.FeedMenu();
        _ChangeCamera.SwitchCamera();
    }
}