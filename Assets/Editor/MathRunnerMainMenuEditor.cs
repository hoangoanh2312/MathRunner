#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class MathRunnerMainMenuEditor
{
    private const string MenuScene = "Assets/Scenes/MainMenu.unity";

    [MenuItem("Tools/MathRunner/Build Editable Main Menu")]
    public static void BakeMenu()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Scene scene = EditorSceneManager.OpenScene(MenuScene, OpenSceneMode.Single);
        MainMenuController controller = Object.FindAnyObjectByType<MainMenuController>();
        if (controller == null)
        {
            Debug.LogError("[MathRunner Menu] Missing MainMenuController in menu scene.");
            return;
        }
        controller.BakeEditableUI();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("[MathRunner Menu] Saved editable Canvas/Image/Button/Text/Slider objects in MainMenu.unity.");
    }

    [MenuItem("Tools/MathRunner/Audit Main Menu")]
    public static void AuditMenu()
    {
        string[] assets = {
            MenuScene,
            "Assets/Scripts/MainMenuController.cs",
            "Assets/Scripts/MathRunnerAchievementStore.cs",
            "Assets/Scripts/AudioManager.cs",
            "Assets/Resources/MathRunnerMenu/HarborBackdrop.png",
            "Assets/Resources/MathRunnerMenu/PirateCatHero.png",
            "Assets/Resources/MathRunnerMenu/WoodButton.png",
            "Assets/Resources/MathRunnerMenu/MenuPanel.png"
        };
        int passed = 0;
        foreach (string path in assets)
        {
            bool ok = AssetDatabase.LoadMainAssetAtPath(path) != null;
            if (!ok) Debug.LogError("[MathRunner Menu] Missing: " + path);
            else passed++;
        }
        string[] scenes = {"MainMenu", "Level01_PirateIsland", "Level02_PirateCave", "Level03_GhostShip"};
        var built = EditorBuildSettings.scenes;
        for (int i=0; i<scenes.Length; i++)
        {
            bool ok = i < built.Length && built[i].enabled &&
                built[i].path.EndsWith(scenes[i] + ".unity");
            if (!ok) Debug.LogError("[MathRunner Menu] Build Settings slot " + i + " requires " + scenes[i]);
            else passed++;
        }
        Debug.Log("[MathRunner Menu] Editor asset/scene audit " + passed + "/" + (assets.Length + scenes.Length) +
            ". Runtime button interaction and resolution scaling still require Play Mode verification.");
    }
}
#endif
