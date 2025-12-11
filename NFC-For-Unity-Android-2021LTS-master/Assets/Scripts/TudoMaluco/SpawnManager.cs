using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class SpawnManager : MonoBehaviour
{
    [Header("Register prefabs by prefabID")]
    public List<PrefabEntry> prefabRegistry = new List<PrefabEntry>();


    private Dictionary<string, GameObject> prefabLookup = new Dictionary<string, GameObject>();


    private void Awake()
    {
        foreach (var entry in prefabRegistry)
        {
            if (!prefabLookup.ContainsKey(entry.prefabID))
                prefabLookup.Add(entry.prefabID, entry.prefab);
        }


        SceneManager.sceneLoaded += OnSceneLoaded;
    }


    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }


    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RespawnSavedObjects();
    }


    private void RespawnSavedObjects()
    {
        foreach (var pair in SceneMemory.savedStates)
        {
            var state = pair.Value;


            if (prefabLookup.TryGetValue(state.prefabID, out GameObject prefab))
            {
                Vector3 spawnPosition = state.position;
                Quaternion spawnRotation = state.rotation;


                GameObject parentWrapper = new GameObject($"PersistentParent_{pair.Key}");


                GameObject obj = Instantiate(prefab, spawnPosition, spawnRotation, parentWrapper.transform);
                obj.transform.localScale = state.scale;


                var persistent = obj.GetComponent<PersistentObject>();
                if (persistent != null)
                    persistent.uniqueID = pair.Key;


                obj.SetActive(state.active);
            }
        }
    }
}


[System.Serializable]
public class PrefabEntry
{
    public string prefabID;
    public GameObject prefab;
}