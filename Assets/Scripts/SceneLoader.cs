using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// V40: every scene change goes through here.
//
// Before, SceneManager.LoadScene froze the last frame while the next map was
// loaded and (for Map 2/3) built entirely by code, so replaying Map 3 looked
// like the game had hung. Now a loading screen appears immediately, the scene
// loads asynchronously with a progress bar, and the screen only fades out
// after the new map has finished its Start() setup.
public sealed class SceneLoader : MonoBehaviour
{
    private static SceneLoader instance;
    public static bool IsLoading { get; private set; }

    private CanvasGroup group;
    private Text title;
    private Text detail;
    private RectTransform barFill;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() { instance = null; IsLoading = false; }

    public static void Load(string sceneName, string message = null)
    {
        if (IsLoading) return;
        if (instance == null)
        {
            GameObject go = new GameObject("SceneLoader_V40");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<SceneLoader>();
            instance.Build();
        }
        instance.StartCoroutine(instance.Run(sceneName, message));
    }

    private static string FriendlyName(string scene)
    {
        switch (scene)
        {
            case "Level01_PirateIsland": return "MAP 1 • ĐẢO HẢI TẶC";
            case "Level02_PirateCave": return "MAP 2 • HANG HẢI TẶC";
            case "Level03_GhostShip": return "MAP 3 • TÀU MA";
            case "MainMenu": return "MENU CHÍNH";
            default: return scene;
        }
    }

    private IEnumerator Run(string sceneName, string message)
    {
        IsLoading = true;
        // Freeze the old scene while the new one loads in the background.
        Time.timeScale = 0f;
        title.text = "ĐANG TẢI " + FriendlyName(sceneName) + "...";
        detail.text = string.IsNullOrEmpty(message) ? "Chuẩn bị hành trình..." : message;
        SetProgress(0f);
        group.alpha = 1f;
        group.blocksRaycasts = true;
        gameObject.SetActive(true);
        // Draw the loading screen before any heavy work starts.
        yield return null;
        yield return new WaitForEndOfFrame();

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        if (op == null)
        {
            Debug.LogError("[SceneLoader] Cannot load scene " + sceneName);
            Time.timeScale = 1f;
            Hide();
            yield break;
        }
        op.allowSceneActivation = false;
        while (op.progress < .9f)
        {
            SetProgress(Mathf.Clamp01(op.progress / .9f) * .85f);
            yield return null;
        }
        // New scene's Awake/Start decide whether to pause (start panel etc.).
        Time.timeScale = 1f;
        op.allowSceneActivation = true;
        while (!op.isDone)
        {
            SetProgress(.9f);
            yield return null;
        }
        // Map 2/3 build their world in Start(): wait for it, then reveal.
        SetProgress(.95f);
        yield return null;
        yield return null;
        SetProgress(1f);
        for (float t = 0f; t < .25f; t += Time.unscaledDeltaTime)
        {
            group.alpha = 1f - t / .25f;
            yield return null;
        }
        Hide();
    }

    private void Hide()
    {
        group.alpha = 0f;
        group.blocksRaycasts = false;
        IsLoading = false;
    }

    private void SetProgress(float value)
    {
        if (barFill != null) barFill.anchorMax = new Vector2(Mathf.Clamp01(value), 1f);
    }

    private void Build()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32000;
        CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = .5f;
        gameObject.AddComponent<GraphicRaycaster>();
        group = gameObject.AddComponent<CanvasGroup>();

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        Image back = NewImage("Background", transform, new Color(.05f, .07f, .12f, .96f));
        Stretch(back.rectTransform, Vector2.zero, Vector2.one);

        title = NewText("Title", back.transform, font, 54, new Color(1f, .82f, .3f));
        Place(title.rectTransform, new Vector2(0f, 60f), new Vector2(1400f, 90f));
        detail = NewText("Detail", back.transform, font, 30, new Color(.85f, .9f, 1f));
        Place(detail.rectTransform, new Vector2(0f, -10f), new Vector2(1400f, 60f));

        Image barBack = NewImage("BarBack", back.transform, new Color(1f, 1f, 1f, .15f));
        Place(barBack.rectTransform, new Vector2(0f, -90f), new Vector2(760f, 22f));
        Image fill = NewImage("BarFill", barBack.transform, new Color(1f, .75f, .25f, 1f));
        barFill = fill.rectTransform;
        barFill.anchorMin = Vector2.zero; barFill.anchorMax = new Vector2(0f, 1f);
        barFill.offsetMin = barFill.offsetMax = Vector2.zero;
        Hide();
    }

    private static Image NewImage(string name, Transform parent, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Image image = go.GetComponent<Image>();
        image.color = color;
        return image;
    }

    private static Text NewText(string name, Transform parent, Font font, int size, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        Text text = go.GetComponent<Text>();
        text.font = font; text.fontSize = size; text.color = color;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.raycastTarget = false;
        return text;
    }

    private static void Stretch(RectTransform rect, Vector2 min, Vector2 max)
    {
        rect.anchorMin = min; rect.anchorMax = max;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private static void Place(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = position; rect.sizeDelta = size;
    }
}
