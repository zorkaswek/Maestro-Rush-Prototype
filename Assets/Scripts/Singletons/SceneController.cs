using System.Collections.Generic;
using System;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public static SceneController Instance { get; private set; }

    [SerializeField] private List<TuningSectionSO> allTuningScenes;

    private EventInstance backgroundMusicEvent;
    private int currentTuningScene = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        backgroundMusicEvent = RuntimeManager.CreateInstance("event:/Background music");

        if(backgroundMusicEvent.isValid())
        {
            backgroundMusicEvent.start();
        }
        else
        {
            Debug.LogError("Failed to start background music: EventInstance is not valid.");
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public TuningSectionSO GetCurrentTuningSectionSO()
    {
        if (currentTuningScene >= allTuningScenes.Count)
        {
            Debug.LogWarning($"Current tuning scene index {currentTuningScene} exceeds available SOs. Returning the last one.");
            return allTuningScenes[allTuningScenes.Count - 1];
        }
        return allTuningScenes[currentTuningScene];
    }

    public static void QuitGame()
    {
        Application.Quit();

        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    public static void StartGame()
    {
        LoadSceneSafely("Tutorial");
    }

    public static void BackToMainMenu()
    {
        LoadSceneSafely("Main Menu");
    }

    // Load the tuning scene, called from BossSection.cs
    public static void SwitchToTuningScene()
    {
        Instance.backgroundMusicEvent.start();
        Instance.backgroundMusicEvent.setParameterByName("Section", 1);
        LoadSceneSafely("Tuning");
    }

    // Load a boss scene, called from TuningSection.cs
    public static void LoadBoss(int bossIndex)
    {
        string sceneName = "level" + bossIndex.ToString();
        
        // ++Instance.currentTuningScene;

        // print("currentTuningScene: " + Instance.currentTuningScene);

        Instance.backgroundMusicEvent.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);

        LoadSceneSafely(sceneName);
    }

    public static void BossDefeated()
    {
        ++Instance.currentTuningScene;
        SwitchToTuningScene();
    }

    // Load the scene only if it exists
    private static void LoadSceneSafely(string sceneName)
    {
        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError($"Scene '{sceneName}' not found in build settings");
        }
    }
}
