#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class MathRunnerV32PlayAudit
{
    [MenuItem("Tools/MathRunner/Check V32 Player and Camera (Play Mode)")]
    public static void Check()
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("[V32] Start MainMenu, enter Map 1, then run this check during Play Mode.");
            return;
        }
        PlayerController player = Object.FindAnyObjectByType<PlayerController>();
        if (player == null)
        {
            Debug.LogError("[V32] No player in current scene.");
            return;
        }
        PlayerSceneVisual binding = player.GetComponent<PlayerSceneVisual>();
        if (binding == null || !binding.OwnsCurrentFrame)
            Debug.LogError("[V32] Player is not displaying a frame from its own cat texture.", player);
        else
            Debug.Log("[V32] Player frame uses scene-owned cat texture.", player);

        // V38: frames are driven by PlayerController; the legacy Animator must stay OFF.
        Animator animator = player.GetComponentInChildren<Animator>();
        if (animator != null && animator.enabled)
            Debug.LogError("[V38] Legacy player Animator is still enabled and may override the V38 frames.", player);
        else
            Debug.Log("[V38] Player frame " + (binding != null ? binding.CurrentFrame : -1) + " chosen by code.", player);
        int visible = 0;
        foreach (SpriteRenderer sr in player.GetComponentsInChildren<SpriteRenderer>())
            if (sr.enabled && sr.sprite != null && sr.sprite.name.StartsWith("PirateCat_SpriteSheet_")) visible++;
        if (visible != 1) Debug.LogError("[V32] Expected one visible cat, found " + visible, player);

        if (SceneManager.GetActiveScene().name == "Level03_GhostShip")
        {
            CameraFollow camera = Camera.main != null ? Camera.main.GetComponent<CameraFollow>() : null;
            if (camera == null || camera.followY || camera.target != player.transform ||
                Mathf.Abs(camera.transform.position.y) > .001f)
                Debug.LogError("[V32] Map 3 must follow the player horizontally at Y=0.");
            else Debug.Log("[V32] Map 3 camera: player target, horizontal only, Y=0.");
        }
        Debug.Log("[V32] Also visually test running/jumping/attacking and Menu → Map 1 twice; this audit does not replace those checks.");
    }
}
#endif
