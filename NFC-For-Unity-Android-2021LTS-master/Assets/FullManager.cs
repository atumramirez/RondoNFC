using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class FullManager : MonoBehaviour
{
    public static FullManager Instance;

    [Header("Main Scene Name")]
    public string mainSceneName = "HomeMenu";

    private Scene mainScene;
    private List<GameObject> mainRootObjects = new List<GameObject>();
    private bool mainSceneInitialized = false;

    private void Awake()
    {
        // Singleton
        if (Instance != this && Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Force-load Main Scene only ONCE
        if (!SceneManager.GetSceneByName(mainSceneName).isLoaded)
        {
            SceneManager.LoadScene(mainSceneName, LoadSceneMode.Additive);
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Only initialize the Main Scene ONE time
        if (scene.name == mainSceneName && !mainSceneInitialized)
        {
            mainScene = scene;

            // Record all root objects so we can hide/show them
            mainRootObjects.AddRange(scene.GetRootGameObjects());

            mainSceneInitialized = true;
        }
    }

    // -------------------------------
    // PUBLIC API
    // -------------------------------

    /// <summary>
    /// Load another scene additively. Hides the main scene.
    /// </summary>
    public void LoadScene(string sceneName)
    {
        if (sceneName == mainSceneName)
        {
            // If returning to Main Scene → show it
            SetMainSceneVisible(true);
            return;
        }

        // Hide main scene always before loading another
        SetMainSceneVisible(false);

        // If the scene is not already loaded, load it
        if (!SceneManager.GetSceneByName(sceneName).isLoaded)
        {
            SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);
        }
    }

    /// <summary>
    /// Unload any scene except the main scene.
    /// </summary>
    public void UnloadScene(string sceneName)
    {
        if (sceneName == mainSceneName)
        {
            Debug.LogWarning("Main Scene cannot be unloaded.");
            return;
        }

        if (SceneManager.GetSceneByName(sceneName).isLoaded)
        {
            SceneManager.UnloadSceneAsync(sceneName);
        }
    }

    // -------------------------------
    // PRIVATE HELPERS
    // -------------------------------

    private void SetMainSceneVisible(bool visible)
    {
        if (!mainSceneInitialized)
            return;

        foreach (GameObject go in mainRootObjects)
        {
            go.SetActive(visible);
        }
    }
}