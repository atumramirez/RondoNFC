using UnityEngine;
using System;


public class PersistentObject : MonoBehaviour
{
    [Header("Leave empty for auto-generated GUID")]
    public string uniqueID;


    [Header("Prefab ID to allow respawn")]
    public string prefabID;

    private void Awake()
    {
        if (string.IsNullOrWhiteSpace(uniqueID))
            uniqueID = Guid.NewGuid().ToString();
    }


    private void Start()
    {
        if (SceneMemory.savedStates.TryGetValue(uniqueID, out ObjectState state))
        {
            transform.position = state.position;
            transform.rotation = state.rotation;
            transform.localScale = state.scale;
            gameObject.SetActive(state.active);
        }
    }


    private void OnDisable() => SaveState();
    private void OnDestroy() => SaveState();


    private void SaveState()
    {
        SceneMemory.savedStates[uniqueID] = new ObjectState()
        {
            prefabID = prefabID,
            position = transform.position,
            rotation = transform.rotation,
            scale = transform.localScale,
            active = gameObject.activeSelf
        };
    }
}