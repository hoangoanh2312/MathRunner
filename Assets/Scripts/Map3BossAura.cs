using System.Collections.Generic;
using UnityEngine;

// V45: visual-only presence for the Ghost Captain. Adds a ground shadow, a
// breathing spectral aura, a cyan "ghost echo" of the body, rising soul wisps
// and after-images during the shadow step. No colliders; gameplay untouched.
[RequireComponent(typeof(Map3CaptainSpirit))]
public sealed class Map3BossAura : MonoBehaviour
{
    private const int WispCount = 12;
    private Map3CaptainSpirit captain;
    private SpriteRenderer art, shadow, auraPurple, auraCyan, echo;
    private readonly SpriteRenderer[] wisps = new SpriteRenderer[WispCount];
    private readonly float[] wispAge = new float[WispCount];
    private readonly float[] wispLife = new float[WispCount];
    private readonly Vector2[] wispDrift = new Vector2[WispCount];
    private readonly List<SpriteRenderer> afterimages = new List<SpriteRenderer>();
    private readonly List<float> afterimageAge = new List<float>();
    private float afterimageTimer;

    private void Start()
    {
        captain = GetComponent<Map3CaptainSpirit>();
        foreach (SpriteRenderer candidate in GetComponentsInChildren<SpriteRenderer>(true))
            if (candidate.gameObject.name == "GhostCaptainArt") { art = candidate; break; }
        if (art == null) return;
        int order = art.sortingOrder;
        Sprite glow = Map3VisualAccents.GlowSprite;

        shadow = Layer("GroundShadow", transform, glow, new Vector3(0f, -.47f, 0f), new Vector3(3.0f, .55f, 1f),
            new Color(0f, 0f, .02f, .75f), order - 3);
        auraPurple = Layer("SpectralAura", transform, glow, new Vector3(0f, 1.35f, 0f), new Vector3(4.6f, 5.4f, 1f),
            new Color(.55f, .2f, 1f, .30f), order - 2);
        auraCyan = Layer("SoulAura", transform, glow, new Vector3(.1f, 2.2f, 0f), new Vector3(2.4f, 2.6f, 1f),
            new Color(.3f, 1f, .95f, .22f), order - 2);

        // Echo follows the art's pose, flip and rotation as its child.
        echo = Layer("GhostEcho", art.transform, art.sprite, Vector3.zero, Vector3.one * 1.035f,
            new Color(.35f, 1f, 1f, .22f), order - 1);

        for (int i = 0; i < WispCount; i++)
        {
            wisps[i] = Layer("SoulWisp_" + i, transform, glow, Vector3.zero, Vector3.one * .3f,
                Color.clear, i % 3 == 0 ? order + 1 : order - 1);
            Respawn(i, Random.Range(0f, 1f));
        }
    }

    private SpriteRenderer Layer(string name, Transform parent, Sprite sprite, Vector3 local, Vector3 scale, Color color, int order)
    {
        GameObject go = new GameObject(name + "_VisualOnly");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = local;
        go.transform.localScale = scale;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingLayerName = art.sortingLayerName;
        sr.sortingOrder = order;
        sr.sharedMaterial = art.sharedMaterial;
        return sr;
    }

    private void Respawn(int i, float startAge)
    {
        wispLife[i] = Random.Range(1.4f, 2.4f);
        wispAge[i] = startAge * wispLife[i];
        wispDrift[i] = new Vector2(Random.Range(-.25f, .25f), Random.Range(.9f, 1.5f));
        wisps[i].transform.localPosition = new Vector3(Random.Range(-1.0f, 1.0f), Random.Range(-.2f, 2.6f), 0f);
    }

    private void LateUpdate()
    {
        if (art == null || Time.timeScale <= 0f) return;
        float t = Time.time;
        bool stepping = captain != null && captain.Phase == Map3CaptainSpirit.CombatPhase.ShadowStep;
        bool windup = captain != null && captain.Phase == Map3CaptainSpirit.CombatPhase.Windup;

        float breath = .5f + .5f * Mathf.Sin(t * 2.2f);
        auraPurple.color = windup ? new Color(1f, .3f, .2f, .32f + .18f * breath) : new Color(.55f, .2f, 1f, .22f + .14f * breath);
        auraPurple.transform.localScale = new Vector3(4.6f + .3f * breath, 5.4f + .35f * breath, 1f);
        auraCyan.color = new Color(.3f, 1f, .95f, .14f + .12f * breath);
        auraCyan.transform.localPosition = new Vector3(art.flipX ? -.1f : .1f, 2.2f + art.transform.localPosition.y + .5f, 0f);
        // Shadow shrinks while the captain floats during the shadow step.
        float lift = Mathf.Max(0f, art.transform.localPosition.y + .5f);
        shadow.transform.localScale = new Vector3(3.0f - lift * 1.2f, .55f - lift * .2f, 1f);
        shadow.color = new Color(0f, 0f, .02f, .75f - lift * .5f);

        echo.sprite = art.sprite;
        echo.flipX = art.flipX;
        echo.transform.localPosition = new Vector3(Mathf.Sin(t * 7.3f) * .03f, Mathf.Cos(t * 5.1f) * .025f, 0f);
        echo.color = new Color(.35f, 1f, 1f, (stepping ? .45f : .16f) + .08f * Mathf.Sin(t * 9f));

        for (int i = 0; i < WispCount; i++)
        {
            wispAge[i] += Time.deltaTime;
            if (wispAge[i] >= wispLife[i]) { Respawn(i, 0f); continue; }
            float k = wispAge[i] / wispLife[i];
            Transform w = wisps[i].transform;
            w.localPosition += (Vector3)(wispDrift[i] * Time.deltaTime) + Vector3.right * Mathf.Sin(t * 3f + i) * .004f;
            float size = Mathf.Lerp(.32f, .08f, k);
            w.localScale = new Vector3(size, size * 1.4f, 1f);
            Color c = i % 2 == 0 ? new Color(.4f, 1f, .95f, 1f) : new Color(.75f, .45f, 1f, 1f);
            c.a = Mathf.Sin(k * Mathf.PI) * .75f;
            wisps[i].color = c;
        }

        afterimageTimer -= Time.deltaTime;
        if (stepping && afterimageTimer <= 0f)
        {
            afterimageTimer = .05f;
            SpriteRenderer ghost = Layer("ShadowStepAfterimage", null, art.sprite, Vector3.zero, Vector3.one,
                new Color(.3f, .9f, 1f, .5f), art.sortingOrder - 1);
            ghost.transform.position = art.transform.position;
            ghost.transform.rotation = art.transform.rotation;
            ghost.transform.localScale = art.transform.lossyScale;
            ghost.flipX = art.flipX;
            afterimages.Add(ghost);
            afterimageAge.Add(0f);
        }
        for (int i = afterimages.Count - 1; i >= 0; i--)
        {
            afterimageAge[i] += Time.deltaTime;
            float a = .5f * (1f - afterimageAge[i] / .4f);
            if (afterimages[i] == null || a <= 0f)
            {
                if (afterimages[i] != null) Destroy(afterimages[i].gameObject);
                afterimages.RemoveAt(i); afterimageAge.RemoveAt(i);
                continue;
            }
            afterimages[i].color = new Color(.3f, .9f, 1f, a);
        }
    }

    private void OnDisable()
    {
        foreach (SpriteRenderer ghost in afterimages) if (ghost != null) Destroy(ghost.gameObject);
        afterimages.Clear(); afterimageAge.Clear();
    }
}
