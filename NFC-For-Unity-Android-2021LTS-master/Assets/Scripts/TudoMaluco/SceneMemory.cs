using System.Collections.Generic;
using UnityEngine;


public static class SceneMemory
{
    public static Dictionary<string, ObjectState> savedStates = new();
}


[System.Serializable]
public class ObjectState
{
    public string prefabID; 
    public Vector3 position;
    public Quaternion rotation;
    public Vector3 scale;
    public bool active;
}