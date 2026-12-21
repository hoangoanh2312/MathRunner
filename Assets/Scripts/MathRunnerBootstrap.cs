using UnityEngine;
using UnityEngine.SceneManagement;

public static class MathRunnerBootstrap
{
    // Unity calls AfterSceneLoad for the initial scene, not reliably on each
    // SceneManager.LoadScene transition. Listen to sceneLoaded for Map 1 -> 2.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RegisterSceneListener()
    {
        // Recover before any scene-authored PlayerHealth.Awake reads equipment.
        MathRunnerPlayerProfile.RollbackUnfinishedMap();
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        InitializeScene(scene.name);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void InitializeCurrentScene()
    {
        InitializeScene(SceneManager.GetActiveScene().name);
    }

    private static void InitializeScene(string sceneName)
    {
        // AudioManager is intentionally DontDestroyOnLoad; every other system
        // is scene-local so coins/HP/math state resets per level.
        if (AudioManager.Instance == null)
            new GameObject("AudioManager").AddComponent<AudioManager>();

        if (sceneName == "Level01_PirateIsland")
        {
            if (GameObject.Find("RuntimeSystems") != null) return;
            MathRunnerJourneyStats.BeginNewJourney();
            MathRunnerPlayerProfile.BeginJourney();
            GameObject systems = new GameObject("RuntimeSystems");
            systems.AddComponent<GameManager>();
            systems.AddComponent<HUDController>();
            systems.AddComponent<QuizManager>();
            systems.AddComponent<Level01RuntimeSetup>();
            return;
        }

        if (sceneName == "Level02_PirateCave")
        {
            Time.timeScale = 1f; // before HUD.Start pauses for its start menu
            if (GameObject.Find("Level02RuntimeSystems") != null) return;
            GameObject systems = new GameObject("Level02RuntimeSystems");
            systems.AddComponent<GameManager>();
            systems.AddComponent<HUDController>();
            systems.AddComponent<QuizManager>();
            systems.AddComponent<Level02RuntimeSetup>();
            return;
        }

        if (sceneName == "Level03_GhostShip")
        {
            Time.timeScale = 1f;
            if (GameObject.Find("Level03RuntimeSystems") != null) return;
            GameObject systems = new GameObject("Level03RuntimeSystems");
            systems.AddComponent<GameManager>();
            systems.AddComponent<HUDController>();
            systems.AddComponent<QuizManager>();
            systems.AddComponent<Level03RuntimeSetup>();
        }
    }
}
