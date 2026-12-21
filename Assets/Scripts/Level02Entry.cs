using UnityEngine;
using UnityEngine.UI;

public class Level02Entry : MonoBehaviour
{
    private readonly Color navy = new Color(0.025f, 0.07f, 0.12f, 0.92f);
    private readonly Color gold = new Color(0.95f, 0.66f, 0.16f, 1f);

    private void Start()
    {
        Time.timeScale = 1f;
        SetupCameraAndBackground();
        BuildTransitionUI();
    }

    private void SetupCameraAndBackground()
    {
        Camera camera = Camera.main;
        if (camera == null) return;

        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.transform.position = new Vector3(0f, 0f, -10f);
        camera.backgroundColor = new Color(0.015f, 0.035f, 0.06f, 1f);

        Sprite sprite = Resources.Load<Sprite>("MathRunnerMap2/Map2_CaveBackground_V16");
        if (sprite == null) sprite = Resources.Load<Sprite>("MathRunnerMap2/PirateCaveBackground");
        if (sprite == null) sprite = Resources.Load<Sprite>("MathRunner/Level02Background");
        if (sprite == null) return;

        GameObject background = new GameObject("Map2_Background", typeof(SpriteRenderer));
        SpriteRenderer renderer = background.GetComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = -100;
        renderer.color = Color.white;
        background.transform.position = new Vector3(0f, 0f, 5f);

        float worldHeight = camera.orthographicSize * 2f;
        float worldWidth = worldHeight * camera.aspect;
        Vector2 source = sprite.bounds.size;
        float scale = Mathf.Max(worldWidth / source.x, worldHeight / source.y);
        background.transform.localScale = new Vector3(scale, scale, 1f);
    }

    private void BuildTransitionUI()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        GameObject canvasObject = new GameObject("Map2UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 200;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject shade = new GameObject("Shade", typeof(RectTransform), typeof(Image));
        shade.transform.SetParent(canvasObject.transform, false);
        RectTransform shadeRect = shade.GetComponent<RectTransform>();
        shadeRect.anchorMin = Vector2.zero;
        shadeRect.anchorMax = Vector2.one;
        shadeRect.offsetMin = Vector2.zero;
        shadeRect.offsetMax = Vector2.zero;
        shade.GetComponent<Image>().color = new Color(0f, 0.02f, 0.05f, 0.34f);

        GameObject frame = CreatePanel("Map2Frame", shade.transform, gold, new Vector2(780f, 330f));
        GameObject card = CreatePanel("Map2Card", frame.transform, navy, new Vector2(764f, 314f));

        Text unlocked = CreateText("Unlocked", card.transform, "MAP 2 ĐÃ MỞ KHÓA", 34, font);
        SetRect(unlocked.rectTransform, new Vector2(0.5f, 0.78f), new Vector2(660f, 60f));
        unlocked.color = gold;
        unlocked.fontStyle = FontStyle.Bold;

        Text title = CreateText("Title", card.transform, "HANG ĐỘNG HẢI TẶC", 48, font);
        SetRect(title.rectTransform, new Vector2(0.5f, 0.53f), new Vector2(700f, 85f));
        title.fontStyle = FontStyle.Bold;

        Text subtitle = CreateText("Subtitle", card.transform,
            "Bạn đã hoàn thành Đảo Hải Tặc.\nHành trình tiếp theo sẽ bắt đầu tại đây.", 25, font);
        SetRect(subtitle.rectTransform, new Vector2(0.5f, 0.25f), new Vector2(680f, 100f));
        subtitle.color = new Color(0.9f, 0.96f, 1f, 1f);
    }

    private static GameObject CreatePanel(string name, Transform parent, Color color, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.zero;
        go.GetComponent<Image>().color = color;
        return go;
    }

    private static Text CreateText(string name, Transform parent, string value, int size, Font font)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        Text text = go.GetComponent<Text>();
        text.font = font;
        text.text = value;
        text.fontSize = size;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    private static void SetRect(RectTransform rect, Vector2 anchor, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.zero;
    }
}
