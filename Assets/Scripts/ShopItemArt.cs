using UnityEngine;
using UnityEngine.UI;

public sealed class ShopItemArt : MonoBehaviour
{
    // V40: decoded once per session (was re-decoded and pixel-scanned on every
    // map load, adding to the hitch when replaying a map).
    private static Texture2D atlas;
    private static Sprite[] icons;
    public static void Add(Transform parent, int index, Vector2 size, Vector2 position)
    {
        // includeInactive: menu dialogs are decorated while still hidden.
        Canvas canvas = parent.GetComponentInParent<Canvas>(true);
        if (canvas == null) return;
        ShopItemArt cache = canvas.GetComponent<ShopItemArt>();
        if (cache == null) cache = canvas.gameObject.AddComponent<ShopItemArt>();
        cache.Place(parent,index,size,position);
    }
    private void Place(Transform parent, int index, Vector2 size, Vector2 position)
    {
        if (icons == null || atlas == null || icons[0] == null) Load();
        if (icons == null || index < 0 || index >= icons.Length) return;
        GameObject go = new GameObject("ItemIllustration", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Image image = go.GetComponent<Image>();
        image.sprite = icons[index]; image.enabled = image.sprite != null; image.preserveAspect = true; image.raycastTarget = false;
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.sizeDelta = size; rect.anchoredPosition = position;
    }
    private static void Load()
    {
        TextAsset data = Resources.Load<TextAsset>("MathRunnerUI/ShopAtlasV34");
        if (data == null) return;
        atlas = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        if (!ImageConversion.LoadImage(atlas, data.bytes)) return;
        atlas.hideFlags = HideFlags.DontSave;
        atlas.filterMode = FilterMode.Bilinear;
        atlas.wrapMode = TextureWrapMode.Clamp;
        icons = new Sprite[6];
        Color32[] pixels = atlas.GetPixels32();
        for (int i = 0; i < 6; i++)
        {
            int left = (i % 3) * atlas.width / 3, right = (i % 3 + 1) * atlas.width / 3;
            int bottom = (1 - i / 3) * atlas.height / 2, top = (2 - i / 3) * atlas.height / 2;
            int x0 = right, x1 = left, y0 = top, y1 = bottom;
            for (int y = bottom; y < top; y++) for (int x = left; x < right; x++)
                if (pixels[y * atlas.width + x].a > 80)
                { x0 = Mathf.Min(x0,x); x1 = Mathf.Max(x1,x); y0 = Mathf.Min(y0,y); y1 = Mathf.Max(y1,y); }
            Rect region = x1 >= x0 ? new Rect(x0,y0,x1-x0+1,y1-y0+1) : new Rect(left,bottom,right-left,top-bottom);
            icons[i] = Sprite.Create(atlas, region, new Vector2(.5f,.5f), 100f);
            icons[i].hideFlags = HideFlags.DontSave;
        }
    }
}
