using System.Collections;
using UnityEngine;

// V46: shared, purely visual combat feedback (no colliders, no gameplay state):
// hit sparks, impact rings, floating damage numbers, death bursts, hit-stop
// and camera shake. Textures are generated once at runtime.
public static class CombatFx
{
    private static Sprite glow, spark, ring, arc;
    private static Material material;
    private static Font font;
    private static Runner runner;

    // ---- shared sprites -------------------------------------------------
    public static Sprite Glow => glow != null ? glow : glow = MakeSprite(64, (u, v) =>
    {
        float d = Mathf.Sqrt(u * u + v * v);
        return Mathf.Pow(Mathf.Clamp01(1f - d), 2.2f);
    });

    // Elongated diamond streak pointing along +X.
    public static Sprite Spark => spark != null ? spark : spark = MakeSprite(64, (u, v) =>
    {
        float d = Mathf.Abs(u) + Mathf.Abs(v) * 5f;
        return Mathf.Clamp01(1f - d) * Mathf.Clamp01(1.2f - Mathf.Abs(u));
    });

    public static Sprite Ring => ring != null ? ring : ring = MakeSprite(128, (u, v) =>
    {
        float d = Mathf.Sqrt(u * u + v * v);
        return Mathf.Clamp01(1f - Mathf.Abs(d - .82f) / .12f);
    });

    // Crescent sword trail facing +X; the pivot is the swing centre.
    // Bright along the outer (leading) edge, fading inwards and at both tips.
    public static Sprite Arc => arc != null ? arc : arc = MakeSprite(256, (u, v) =>
    {
        float d = Mathf.Sqrt(u * u + v * v);
        if (d < .5f || d > 1f) return 0f;
        float angle = Mathf.Atan2(v, u) * Mathf.Rad2Deg;      // -180..180, 0 = forward
        if (Mathf.Abs(angle) > 78f) return 0f;
        float tips = Mathf.SmoothStep(0f, 1f, (78f - Mathf.Abs(angle)) / 30f);
        float band = Mathf.Pow((d - .5f) / .5f, 2.4f);         // brighter outside
        float edge = Mathf.Clamp01((1f - d) / .05f);           // soft outer edge
        return band * edge * tips;
    });

    private delegate float Shape(float u, float v);
    private static Sprite MakeSprite(int n, Shape shape)
    {
        Texture2D texture = new Texture2D(n, n, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[n * n];
        float half = (n - 1) / 2f;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
                pixels[y * n + x] = new Color(1f, 1f, 1f, shape((x - half) / half, (y - half) / half));
        texture.SetPixels(pixels);
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.hideFlags = HideFlags.DontSave;
        texture.Apply();
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, n, n), new Vector2(.5f, .5f), n);
        sprite.hideFlags = HideFlags.DontSave;
        return sprite;
    }

    public static Material Material
    {
        get
        {
            if (material != null) return material;
            Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            material = new Material(shader) { name = "CombatFx_V46", hideFlags = HideFlags.DontSave };
            return material;
        }
    }

    public static SpriteRenderer MakeRenderer(string name, Transform parent, Sprite sprite, Color color, int layerId, int order)
    {
        GameObject go = new GameObject(name);
        if (parent != null) go.transform.SetParent(parent, false);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sharedMaterial = Material;
        sr.color = color;
        sr.sortingLayerID = layerId;
        sr.sortingOrder = order;
        return sr;
    }

    private static Runner Host
    {
        get
        {
            if (runner != null) return runner;
            GameObject go = new GameObject("CombatFx_Runner");
            go.hideFlags = HideFlags.HideInHierarchy;
            runner = go.AddComponent<Runner>();
            Object.DontDestroyOnLoad(go);   // a scene change must never strand the hit-stop time scale
            return runner;
        }
    }

    // ---- particles ------------------------------------------------------
    private static void Particle(Sprite sprite, Vector3 at, Vector2 velocity, float gravity, float life,
        Vector2 size, Color color, int layerId, int order, bool alignToVelocity, float grow = 0f, float spin = 0f)
    {
        SpriteRenderer sr = MakeRenderer("Fx", null, sprite, color, layerId, order);
        sr.transform.position = at;
        sr.transform.localScale = new Vector3(size.x, size.y, 1f);
        FxParticle p = sr.gameObject.AddComponent<FxParticle>();
        p.Init(velocity, gravity, life, grow, spin, alignToVelocity);
    }

    // Small fading glow left behind moving effects (trails).
    public static void Ember(Vector3 at, Vector2 velocity, float size, Color color, int layerId, int order, float life = .35f)
    {
        Particle(Glow, at, velocity, 0f, life, Vector2.one * size, color, layerId, order, false, -.6f);
    }

    // Sword impact: bright flash, expanding ring and a fan of sparks pushed
    // in the swing direction.
    public static void HitSpark(Vector3 at, float direction, Color tint, int layerId, int order, float power = 1f)
    {
        at.z = 0f;
        Particle(Glow, at, Vector2.zero, 0f, .16f, Vector2.one * 1.5f * power, new Color(1f, 1f, 1f, .95f), layerId, order + 2, false, 3f);
        Particle(Glow, at, Vector2.zero, 0f, .28f, Vector2.one * 1.1f * power, new Color(tint.r, tint.g, tint.b, .8f), layerId, order + 1, false, 2f);
        Particle(Ring, at, Vector2.zero, 0f, .3f, Vector2.one * .5f * power, tint, layerId, order + 1, false, 6f * power);
        int count = Mathf.RoundToInt(9 * Mathf.Clamp(power, .7f, 1.6f));
        for (int i = 0; i < count; i++)
        {
            float a = Random.Range(-70f, 70f) * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(a) * direction, Mathf.Sin(a));
            float speed = Random.Range(3.5f, 8f) * power;
            Color c = i % 3 == 0 ? Color.white : tint;
            Particle(Spark, at, dir * speed, -9f, Random.Range(.18f, .34f),
                new Vector2(Random.Range(.35f, .6f), .16f) * power, c, layerId, order + 3, true);
        }
    }

    // Soft puff at the feet (attacks, landings, boss steps).
    public static void Dust(Vector3 at, float direction, int layerId, int order, float power = 1f, Color? tint = null)
    {
        Color c = tint ?? new Color(.92f, .86f, .72f, .55f);
        for (int i = 0; i < 6; i++)
        {
            Vector2 v = new Vector2((-direction * Random.Range(.6f, 2.2f)) + Random.Range(-.6f, .6f), Random.Range(.3f, 1.2f)) * power;
            Particle(Glow, at + new Vector3(Random.Range(-.2f, .2f), .05f, 0f), v, .5f, Random.Range(.35f, .55f),
                Vector2.one * Random.Range(.35f, .6f) * power, c, layerId, order, false, 1.6f);
        }
    }

    public static void DamageNumber(Vector3 at, int amount, Color color, int layerId, int order, bool big = false)
    {
        if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        GameObject go = new GameObject("DamageNumber");
        go.transform.position = new Vector3(at.x + Random.Range(-.15f, .15f), at.y, 0f);
        for (int layer = 0; layer < 2; layer++)
        {
            GameObject textGo = new GameObject(layer == 0 ? "Shadow" : "Text");
            textGo.transform.SetParent(go.transform, false);
            textGo.transform.localPosition = layer == 0 ? new Vector3(.04f, -.04f, 0f) : Vector3.zero;
            TextMesh text = textGo.AddComponent<TextMesh>();
            text.font = font;
            text.text = "-" + amount;
            text.fontSize = 64;
            text.characterSize = big ? .085f : .065f;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontStyle = FontStyle.Bold;
            text.color = layer == 0 ? new Color(0f, 0f, 0f, .75f) : color;
            MeshRenderer mr = textGo.GetComponent<MeshRenderer>();
            mr.sharedMaterial = font.material;
            mr.sortingLayerID = layerId;
            mr.sortingOrder = order + 10 + layer;
        }
        go.AddComponent<FloatingNumber>();
    }

    // Enemy defeat: the sprite pops, spins away and dissolves into a burst.
    public static void Defeat(SpriteRenderer source, Color tint, float power = 1f)
    {
        if (source == null || source.sprite == null) return;
        SpriteRenderer ghost = MakeRenderer("DefeatFx", null, source.sprite, Color.white, source.sortingLayerID, source.sortingOrder + 1);
        ghost.transform.position = source.transform.position;
        ghost.transform.rotation = source.transform.rotation;
        ghost.transform.localScale = source.transform.lossyScale;
        ghost.flipX = source.flipX;
        ghost.gameObject.AddComponent<DefeatSprite>().Init(tint, power);
        Vector3 center = source.bounds.center;
        HitSpark(center, 1f, tint, source.sortingLayerID, source.sortingOrder + 2, 1.1f * power);
        for (int i = 0; i < Mathf.RoundToInt(14 * power); i++)
        {
            float a = Random.Range(0f, Mathf.PI * 2f);
            Vector2 v = new Vector2(Mathf.Cos(a), Mathf.Sin(a) * .8f + .5f) * Random.Range(1.2f, 3.6f) * power;
            Particle(Glow, center, v, -2f, Random.Range(.45f, .8f), Vector2.one * Random.Range(.25f, .5f) * power,
                new Color(tint.r, tint.g, tint.b, .85f), source.sortingLayerID, source.sortingOrder + 2, false, -.8f);
        }
    }

    // Fading ghost copy of a sprite (wind sprint afterimages).
    public static void AfterImage(SpriteRenderer source, Color tint, float life = .24f)
    {
        if (source == null || source.sprite == null || !source.enabled) return;
        SpriteRenderer sr = MakeRenderer("AfterImage", null, source.sprite, tint, source.sortingLayerID, source.sortingOrder - 1);
        sr.transform.position = source.transform.position;
        sr.transform.rotation = source.transform.rotation;
        sr.transform.localScale = source.transform.lossyScale;
        sr.flipX = source.flipX;
        sr.flipY = source.flipY;
        sr.gameObject.AddComponent<FxParticle>().Init(Vector2.zero, 0f, life, -.08f, 0f, false);
    }

    // Positions a crescent trail (sprite = Arc) for a swing. k runs 0..1 over
    // the swing: the arc sweeps from high-behind to low-front, then fades.
    public static void PlaceArc(SpriteRenderer sr, Vector2 pivot, float radius, float heightScale, int direction,
        float k, Color tint, float fromDeg = 62f, float toDeg = -48f)
    {
        if (sr == null) return;
        if (k < 0f || k >= 1f) { sr.enabled = false; return; }
        sr.enabled = true;
        float sweep = 1f - (1f - Mathf.Clamp01(k / .55f)) * (1f - Mathf.Clamp01(k / .55f));   // ease-out
        float angle = Mathf.Lerp(fromDeg, toDeg, sweep);
        sr.transform.position = new Vector3(pivot.x, pivot.y, 0f);
        Vector3 parentScale = sr.transform.parent != null ? sr.transform.parent.lossyScale : Vector3.one;
        float size = radius * 2f * Mathf.Lerp(.82f, 1.06f, sweep);
        sr.transform.localScale = new Vector3(direction * size / Mathf.Max(.0001f, Mathf.Abs(parentScale.x)),
            size * heightScale / Mathf.Max(.0001f, Mathf.Abs(parentScale.y)), 1f);
        sr.transform.rotation = Quaternion.Euler(0f, 0f, direction * angle * .55f);
        float alpha = k < .12f ? k / .12f : 1f - Mathf.Clamp01((k - .45f) / .55f);
        sr.color = new Color(tint.r, tint.g, tint.b, tint.a * alpha);
    }

    // ---- hit-stop & camera shake ------------------------------------------
    private const float HitStopScale = .06f;
    public static void HitStop(float realSeconds)
    {
        if (Time.timeScale < .99f) return;   // paused, menus or another hit-stop
        Host.StartCoroutine(HitStopRoutine(realSeconds));
    }

    private static IEnumerator HitStopRoutine(float seconds)
    {
        Time.timeScale = HitStopScale;
        yield return new WaitForSecondsRealtime(seconds);
        // Restore only our own value: a pause/quiz may have taken over meanwhile.
        if (Mathf.Approximately(Time.timeScale, HitStopScale)) Time.timeScale = 1f;
    }

    private static float shakeUntil, shakeDuration, shakeAmount;

    // Domain reload is off in this project: statics survive Stop -> Play while
    // Time.unscaledTime restarts at 0, so a stale shakeUntil threw the camera
    // far away from the level. Reset everything each time Play starts.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        shakeUntil = shakeDuration = shakeAmount = 0f;
        runner = null;
    }
    public static void Shake(float amount, float duration)
    {
        float remaining = Mathf.Clamp(shakeUntil - Time.unscaledTime, 0f, shakeDuration);
        float current = remaining > 0f ? shakeAmount * remaining / Mathf.Max(.01f, shakeDuration) : 0f;
        if (amount < current) return;
        shakeAmount = amount;
        shakeDuration = duration;
        shakeUntil = Time.unscaledTime + duration;
    }

    public static Vector3 ShakeOffset
    {
        get
        {
            float remaining = Mathf.Min(shakeUntil - Time.unscaledTime, shakeDuration);
            if (remaining <= 0f || Time.timeScale <= 0f) return Vector3.zero;
            float strength = shakeAmount * remaining / Mathf.Max(.01f, shakeDuration);
            float t = Time.unscaledTime * 55f;
            return new Vector3((Mathf.PerlinNoise(t, 0f) - .5f) * 2f, (Mathf.PerlinNoise(0f, t) - .5f) * 2f, 0f) * strength;
        }
    }

    private sealed class Runner : MonoBehaviour { }

    private sealed class FxParticle : MonoBehaviour
    {
        private Vector2 velocity;
        private float gravity, life, age, grow, spin;
        private bool align;
        private SpriteRenderer sr;
        private Color start;
        private Vector3 baseScale;

        public void Init(Vector2 v, float g, float lifetime, float growth, float spinSpeed, bool alignToVelocity)
        {
            velocity = v; gravity = g; life = lifetime; grow = growth; spin = spinSpeed; align = alignToVelocity;
            sr = GetComponent<SpriteRenderer>();
            start = sr.color;
            baseScale = transform.localScale;
            Orient();
        }

        private void Orient()
        {
            if (align && velocity.sqrMagnitude > .001f)
                transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg);
        }

        private void Update()
        {
            age += Time.deltaTime;
            float k = age / life;
            if (k >= 1f) { Destroy(gameObject); return; }
            velocity.y += gravity * Time.deltaTime;
            velocity *= 1f - Mathf.Min(1f, 2.5f * Time.deltaTime);
            transform.position += (Vector3)(velocity * Time.deltaTime);
            Orient();
            if (spin != 0f) transform.Rotate(0f, 0f, spin * Time.deltaTime);
            transform.localScale = baseScale * Mathf.Max(0f, 1f + grow * k);
            sr.color = new Color(start.r, start.g, start.b, start.a * (1f - k * k));
        }
    }

    private sealed class FloatingNumber : MonoBehaviour
    {
        private float age;
        private TextMesh[] texts;
        private Color[] colors;
        private Vector3 origin;
        private void Start()
        {
            texts = GetComponentsInChildren<TextMesh>();
            colors = new Color[texts.Length];
            for (int i = 0; i < texts.Length; i++) colors[i] = texts[i].color;
            origin = transform.position;
        }
        private void Update()
        {
            age += Time.unscaledDeltaTime * (Time.timeScale <= 0f ? 0f : 1f);
            const float life = .8f;
            if (age >= life) { Destroy(gameObject); return; }
            float k = age / life;
            float pop = k < .15f ? Mathf.Lerp(.4f, 1.25f, k / .15f) : Mathf.Lerp(1.25f, 1f, Mathf.Clamp01((k - .15f) / .2f));
            transform.localScale = Vector3.one * pop;
            transform.position = origin + new Vector3(0f, .35f + Mathf.Sqrt(k) * .9f, 0f);
            float alpha = k < .6f ? 1f : 1f - (k - .6f) / .4f;
            for (int i = 0; i < texts.Length; i++)
                texts[i].color = new Color(colors[i].r, colors[i].g, colors[i].b, colors[i].a * alpha);
        }
    }

    private sealed class DefeatSprite : MonoBehaviour
    {
        private SpriteRenderer sr;
        private Color tint;
        private float age, power;
        private Vector3 scale, origin;
        public void Init(Color color, float strength)
        {
            sr = GetComponent<SpriteRenderer>();
            tint = color; power = strength;
            scale = transform.localScale;
            origin = transform.position;
        }
        private void Update()
        {
            age += Time.deltaTime;
            float life = .55f + .35f * (power - 1f);
            float k = age / life;
            if (k >= 1f) { Destroy(gameObject); return; }
            // Pop up, then squash flat and stretch tall as it dissolves upward.
            float pop = k < .2f ? Mathf.Lerp(1f, 1.18f, k / .2f) : Mathf.Lerp(1.18f, .3f, (k - .2f) / .8f);
            float stretch = 1f + k * .6f;
            transform.localScale = new Vector3(scale.x * pop / stretch, scale.y * pop * stretch, scale.z);
            transform.position = origin + new Vector3(0f, k * .6f * power, 0f);
            Color flash = Color.Lerp(Color.white, tint, Mathf.Clamp01(k * 2.5f));
            sr.color = new Color(flash.r, flash.g, flash.b, 1f - k * k);
        }
    }
}
