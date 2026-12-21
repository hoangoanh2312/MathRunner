using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

// V47: the Game view was zoomed to "Scale 2x", which upsamples the image and
// makes all UI text and art blurry. Every time Play starts this snaps each
// Game view back to 1:1 pixels and turns off "Low Resolution Aspect Ratios".
// Also available manually: menu MathRunner > Game View: hiển thị nét (1x).
[InitializeOnLoad]
public static class GameViewSharpness
{
    static GameViewSharpness()
    {
        EditorApplication.playModeStateChanged -= OnPlayMode;
        EditorApplication.playModeStateChanged += OnPlayMode;
    }

    private static void OnPlayMode(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredPlayMode) EditorApplication.delayCall += MakeSharp;
    }

    [MenuItem("MathRunner/Game View: hiển thị nét (1x)")]
    public static void MakeSharp()
    {
        try
        {
            Type gameViewType = typeof(Editor).Assembly.GetType("UnityEditor.GameView");
            if (gameViewType == null) return;
            const BindingFlags Any = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            foreach (UnityEngine.Object view in Resources.FindObjectsOfTypeAll(gameViewType))
            {
                PropertyInfo lowRes = gameViewType.GetProperty("lowResolutionForAspectRatios", Any);
                if (lowRes != null && lowRes.CanWrite) lowRes.SetValue(view, false);

                MethodInfo snap = gameViewType.GetMethod("SnapZoom", Any, null, new[] { typeof(float) }, null);
                PropertyInfo minScale = gameViewType.GetProperty("minScale", Any);
                float target = 1f;
                if (minScale != null) target = Mathf.Max(Mathf.Min(1f, (float)minScale.GetValue(view)), .1f);
                if (snap != null) snap.Invoke(view, new object[] { target });
                (view as EditorWindow)?.Repaint();
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("[MathRunner] Không chỉnh được Scale của Game view, hãy kéo thanh Scale về 1x. " + e.Message);
        }
    }
}
