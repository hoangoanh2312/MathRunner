using UnityEngine;

// V46: the Ghost Captain's ranged attack. A glowing crescent that flies in a
// straight line; it damages the player once (shield/invulnerability rules
// are PlayerHealth's own) and passes through scenery like the ghost it is.
public sealed class CaptainSwordWave : MonoBehaviour
{
    private static readonly Vector2 HitSize = new Vector2(.75f, 1.15f);
    private readonly Collider2D[] hits = new Collider2D[16];
    private Vector2 velocity;
    private int damage, layerId, order;
    private float age, nextEmber;
    private SpriteRenderer outer, core, glow;
    private const float Life = 2.3f;

    public static void Spawn(Vector2 at, Vector2 velocity, int damage, int layerId, int order)
    {
        GameObject go = new GameObject("CaptainSwordWave");
        go.transform.position = at;
        CaptainSwordWave wave = go.AddComponent<CaptainSwordWave>();
        wave.velocity = velocity;
        wave.damage = Mathf.Max(1, damage);
        wave.layerId = layerId;
        wave.order = order;
        wave.glow = CombatFx.MakeRenderer("Glow", go.transform, CombatFx.Glow, new Color(.3f, .95f, 1f, .45f), layerId, order);
        wave.glow.transform.localScale = new Vector3(1.9f, 2.4f, 1f);
        wave.outer = CombatFx.MakeRenderer("Outer", go.transform, CombatFx.Arc, new Color(.35f, 1f, 1f, .95f), layerId, order + 1);
        wave.outer.transform.localScale = new Vector3(1.5f, 2.1f, 1f);
        wave.core = CombatFx.MakeRenderer("Core", go.transform, CombatFx.Arc, new Color(1f, 1f, 1f, .95f), layerId, order + 2);
        wave.core.transform.localScale = new Vector3(1.2f, 1.7f, 1f);
        wave.core.transform.localPosition = new Vector3(.08f, 0f, 0f);
        go.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg);
    }

    private void Update()
    {
        if (Time.timeScale <= 0f) return;
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) { Destroy(gameObject); return; }
        age += Time.deltaTime;
        if (age >= Life) { Destroy(gameObject); return; }
        transform.position += (Vector3)(velocity * Time.deltaTime);

        // Flicker like spectral fire, grow in for the first instant, fade at the end.
        float grow = Mathf.Clamp01(age / .12f);
        float fade = 1f - Mathf.Clamp01((age - (Life - .35f)) / .35f);
        float flicker = 1f + .08f * Mathf.Sin(age * 45f);
        transform.localScale = Vector3.one * Mathf.Lerp(.4f, 1f, grow) * flicker;
        SetAlpha(outer, .95f * fade);
        SetAlpha(core, .95f * fade);
        SetAlpha(glow, .45f * fade);

        if (age >= nextEmber)
        {
            nextEmber = age + .025f;
            Vector2 back = -velocity.normalized;
            CombatFx.Ember(transform.position + (Vector3)(back * .3f + Random.insideUnitCircle * .35f),
                back * Random.Range(.5f, 1.5f), Random.Range(.25f, .45f), new Color(.4f, 1f, 1f, .55f * fade), layerId, order - 1);
        }

        float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
        int count = Physics2D.OverlapBox(transform.position, HitSize * transform.localScale.x, angle, PhysicsQuery.DefaultFilter(), hits);
        for (int i = 0; i < count; i++)
        {
            PlayerHealth health = hits[i] != null ? hits[i].GetComponentInParent<PlayerHealth>() : null;
            if (health == null) continue;
            health.TakeDamage(damage, transform.position);
            CombatFx.HitSpark(transform.position, Mathf.Sign(velocity.x), new Color(.5f, 1f, 1f, 1f), layerId, order + 3, 1.1f);
            CombatFx.Shake(.12f, .18f);
            Destroy(gameObject);
            return;
        }
    }

    private static void SetAlpha(SpriteRenderer sr, float alpha)
    {
        if (sr == null) return;
        Color c = sr.color;
        sr.color = new Color(c.r, c.g, c.b, alpha);
    }
}
