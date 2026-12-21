using UnityEngine;
using UnityEngine.UI;

// V46: rounded, bevelled look for flat UI buttons. The sprite is white so the
// Image colour (gold, navy, grey...) still tints it; it has a darker rim, a
// thin top highlight and a slightly shaded lower edge. The corner radius is
// picked from the element's height so small price bars and big buttons both
// look right.
[RequireComponent(typeof(Image))]
public sealed class RoundedCorners : MonoBehaviour
{
    private const int Size = 64, Radius = 18, Border = 22;
    private static Sprite sprite;
    public float maxRadius = 14f;
    public bool pill;   // fully rounded ends (slider tracks, knobs)

    public static Sprite RoundedSprite
    {
        get
        {
            if (sprite != null) return sprite;
            Texture2D texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[Size * Size];
            float half = Size / 2f;
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    // Signed distance to a rounded square (negative inside).
                    float px = Mathf.Abs(x + .5f - half) - (half - Radius);
                    float py = Mathf.Abs(y + .5f - half) - (half - Radius);
                    float outside = new Vector2(Mathf.Max(px, 0f), Mathf.Max(py, 0f)).magnitude;
                    float d = outside + Mathf.Min(Mathf.Max(px, py), 0f) - Radius;
                    float alpha = Mathf.Clamp01(.5f - d);
                    float shade = .93f;
                    if (y < Border) shade = Mathf.Lerp(.80f, .93f, y / (float)Border);      // lower bevel
                    if (y > Size - Border && d < -2.4f && d > -4.4f) shade = 1f;          // top highlight
                    if (d > -2.4f) shade = .58f;                                          // rim
                    pixels[y * Size + x] = new Color(shade, shade, shade, alpha);
                }
            texture.SetPixels(pixels);
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.hideFlags = HideFlags.DontSave;
            texture.Apply();
            sprite = Sprite.Create(texture, new Rect(0, 0, Size, Size), new Vector2(.5f, .5f), 100f, 0,
                SpriteMeshType.FullRect, new Vector4(Border, Border, Border, Border));
            sprite.name = "RoundedButton_V46";
            sprite.hideFlags = HideFlags.DontSave;
            return sprite;
        }
    }

    public static RoundedCorners ApplyPill(Image image)
    {
        RoundedCorners rounded = Apply(image);
        if (rounded != null) { rounded.pill = true; rounded.Refresh(); }
        return rounded;
    }

    public static RoundedCorners Apply(Image image, float maxRadius = 14f)
    {
        if (image == null) return null;
        RoundedCorners rounded = image.GetComponent<RoundedCorners>();
        if (rounded == null) rounded = image.gameObject.AddComponent<RoundedCorners>();
        rounded.maxRadius = maxRadius;
        rounded.Refresh();
        return rounded;
    }

    // Rounds every flat button under root, the flat panels inside it (cell
    // insides, price bars) and a flat frame drawn right behind it.
    public static void StyleButtons(Transform root)
    {
        if (root == null) return;
        foreach (Button button in root.GetComponentsInChildren<Button>(true))
        {
            Image target = button.targetGraphic as Image;
            if (target == null || target.sprite != null) continue;
            Apply(target);
            foreach (Image inner in button.GetComponentsInChildren<Image>(true))
                if (inner != target && inner.sprite == null) Apply(inner, 10f);
            Image frame = button.transform.parent != null ? button.transform.parent.GetComponent<Image>() : null;
            if (frame != null && frame.sprite == null)
            {
                Vector2 a = frame.rectTransform.rect.size, b = target.rectTransform.rect.size;
                if (a.x - b.x >= 0f && a.x - b.x <= 16f && a.y - b.y >= 0f && a.y - b.y <= 16f) Apply(frame);
            }
        }
    }

    private void Start() => Refresh();
    private void OnRectTransformDimensionsChange() { if (isActiveAndEnabled) Refresh(); }

    public void Refresh()
    {
        Image image = GetComponent<Image>();
        if (image == null) return;
        if (image.sprite != null && image.sprite != RoundedSprite) return;   // real artwork wins
        image.sprite = RoundedSprite;
        image.type = Image.Type.Sliced;
        image.fillCenter = true;
        Rect rect = ((RectTransform)transform).rect;
        float shortest = Mathf.Min(rect.width, rect.height);
        float radius = pill && shortest > 1f ? shortest * .5f
            : shortest > 1f ? Mathf.Clamp(shortest * .32f, 4f, maxRadius) : maxRadius;
        image.pixelsPerUnitMultiplier = Border / radius;
    }
}
