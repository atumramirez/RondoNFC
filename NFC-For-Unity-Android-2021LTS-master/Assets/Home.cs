using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Home : MonoBehaviour
{
    public GameObject _camera;
    public void Touch()
    {
        MenuManager.instance.TouchHouse();
        _camera.SetActive(true);
    }
}
