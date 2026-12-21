using UnityEngine;

// Soft lighting sprites, no colliders, unaffected by URP lighting configuration.
public static class Map3VisualAccents
{
    private static Sprite glow;
    // Soft round white glow, tinted per use. Shared by V45 boss aura effects.
    public static Sprite GlowSprite
    {
        get
        {
            EnsureGlow();
            return glow;
        }
    }
    private static void EnsureGlow()
    {
        if (glow == null)
        {
            const int n = 64;
            Texture2D texture = new Texture2D(n, n, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(31.5f, 31.5f)) / 31.5f;
                    pixels[y * n + x] = new Color(1f, 1f, 1f, Mathf.Pow(Mathf.Clamp01(1f - d), 2));
                }
            texture.SetPixels(pixels);
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.Apply();
            glow = Sprite.Create(texture, new Rect(0, 0, n, n), new Vector2(.5f, .5f), n);
        }
    }
    public static SpriteRenderer AddGlow(Transform parent, Vector3 position, Vector2 size, Color color, int order)
    {
        EnsureGlow();
        GameObject obj = new GameObject("WarmGlow_VisualOnly");
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = new Vector3(size.x, size.y, 1f);
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = glow;
        sr.color = color;
        sr.sortingLayerName = "Props";
        sr.sortingOrder = order;
        Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        if (shader != null) sr.material = new Material(shader);
        Map3AtmospherePulse pulse = obj.AddComponent<Map3AtmospherePulse>();
        pulse.verticalAmplitude = 0f;
        pulse.alphaAmplitude = .04f;
        pulse.speed = 1.5f;
        return sr;
    }
}
