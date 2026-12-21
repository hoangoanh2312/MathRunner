#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Linq;

// Accessible in Unity Editor via Tools > MathRunner > Audit Final Map 3.
public static class MathRunnerMap3Audit
{
    [MenuItem("Tools/MathRunner/Audit Final Map 3")]
    public static void Check()
    {
        int pass = 0, fail = 0;
        string[] sceneNames = {"Level01_PirateIsland", "Level02_PirateCave", "Level03_GhostShip"};
        foreach (string scene in sceneNames)
        {
            string path = "Assets/Scenes/" + scene + ".unity";
            bool available = AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null &&
                EditorBuildSettings.scenes.Any(s => s.enabled && s.path == path);
            if (available) pass++;
            else { fail++; Debug.LogError("[Map3 Unity Audit] Missing scene/Build Settings: " + path); }
        }
        string[] resources = {"GhostShip_NightBackground", "GhostDeck_Platform", "GhostMast_TatteredSails",
            "GhostCoin", "GhostCrew_Specter", "GhostCaptain_Specter", "GhostCheckpoint",
            "GhostMathAltar", "GhostSpikes", "GhostLegendChest", "GhostLegendChestOpen",
            "GhostGoldPile", "GhostGem", "GhostPirateCrown", "GhostKnowledgeOrb",
            "GhostLantern_2026", "GhostShipRailing_2026", "GhostPirateBanner_2026",
            "GhostSeaMist_2026", "GhostHelmWheel_2026", "MoonlitSeaV30", "CaptainV30", "DeckV30", "HauntedGalleonV45"};
        foreach (string resource in resources)
        {
            string path = "Assets/Resources/MathRunnerMap3/" + resource + ".png";
            if (AssetDatabase.LoadAssetAtPath<Sprite>(path) != null) pass++;
            else { fail++; Debug.LogError("[Map3 Unity Audit] Sprite import missing: " + path); }
        }
        string[] scripts = { "CameraFollow", "PlayerController", "MathRunnerPlayerProfile",
            "Level03RuntimeSetup", "EnemyHealthBar2D", "Map3AtmospherePulse",
            "Map3GuideDialogue", "Map3VisualAccents", "Map3CaptainSpirit", "Map3FinalChest" };
        foreach (string script in scripts)
        {
            if (AssetDatabase.LoadAssetAtPath<MonoScript>("Assets/Scripts/" + script + ".cs") != null) pass++;
            else { fail++; Debug.LogError("[Map3 Unity Audit] Script missing: " + script); }
        }
        if (fail == 0) Debug.Log("[Map3 Unity Audit] OK: " + pass + "/" + pass +
            " scenes and sprites import. This does NOT replace Play Mode gameplay testing.");
        else Debug.LogError("[Map3 Unity Audit] " + pass + " passes, " + fail + " missing resources.");
    }
}
#endif
