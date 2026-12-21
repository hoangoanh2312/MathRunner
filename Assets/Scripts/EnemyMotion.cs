using UnityEngine;

// V46: procedural "acting" for ordinary enemies (Map 1/2 slimes, Map 3 ghost
// crew). Visual only: it moves/scales the art, never the enemy root, so hit
// boxes, patrols and damage timing stay exactly as EnemySlime defines them.
//  - slimes hop with squash & stretch, ghosts float and lean into the motion
//  - attack: crouch + tremble while winding up, then a lunge at the player
//  - hit: recoil away from the player with a red flash
[RequireComponent(typeof(EnemySlime))]
public sealed class EnemyMotion : MonoBehaviour
{
    private enum Kind { Slime, Ghost }

    private EnemySlime enemy;
    private SpriteRenderer source, art;
    private Transform artTransform;
    private bool proxy;
    private Kind kind;
    private Vector3 basePosition, baseScale;
    private Color baseColor = Color.white;
    private float pivotFromBottom, artHeight;
    private float lastX, speed, hopPhase, seed;
    private int facing = 1;
    private float hurtUntil, hurtDirection;
    private float lungeStart = -10f;
    private int lungeDirection = 1;
    private bool wasWinding;
    private Transform player;

    private const float HurtTime = .28f, LungeTime = .26f;

    public SpriteRenderer Art => art != null ? art : source;
    public Color Tint => kind == Kind.Ghost ? new Color(.45f, .95f, 1f, 1f) : new Color(1f, .82f, .40f, 1f);

    public void Bind(EnemySlime owner, SpriteRenderer renderer)
    {
        enemy = owner;
        source = renderer;
        if (source == null) { enabled = false; return; }
        kind = name.StartsWith("Ghost") ? Kind.Ghost : Kind.Slime;

        if (source.transform == transform)
        {
            // Map 1: the renderer sits on the root (its collider lives there too),
            // so draw a mirrored child instead of scaling the root.
            proxy = true;
            art = CombatFx.MakeRenderer("MotionArt", transform, source.sprite, source.color, source.sortingLayerID, source.sortingOrder);
            art.sharedMaterial = source.sharedMaterial;
            source.enabled = false;
        }
        else art = source;
        artTransform = art.transform;

        // The old breathing pulse would fight these offsets; this replaces it.
        Map2VisualPulse pulse = artTransform.GetComponent<Map2VisualPulse>();
        if (pulse != null) { pulse.enabled = false; Destroy(pulse); }

        basePosition = artTransform.localPosition;
        baseScale = artTransform.localScale;
        baseColor = new Color(source.color.r, source.color.g, source.color.b, 1f);
        if (art.sprite != null)
        {
            pivotFromBottom = art.sprite.pivot.y / art.sprite.rect.height;
            artHeight = art.sprite.bounds.size.y;   // in the art's local units
        }
        lastX = transform.position.x;
        seed = Random.Range(0f, 10f);
        hopPhase = seed;
        enemy.Damaged += OnDamaged;
    }

    private void OnDestroy()
    {
        if (enemy != null) enemy.Damaged -= OnDamaged;
    }

    private int PlayerSide()
    {
        if (player == null)
        {
            PlayerController actor = FindAnyObjectByType<PlayerController>();
            if (actor != null) player = actor.transform;
        }
        if (player == null) return facing;
        return player.position.x >= transform.position.x ? 1 : -1;
    }

    private void OnDamaged(int damage)
    {
        hurtUntil = Time.time + HurtTime;
        hurtDirection = -PlayerSide();
    }

    private void LateUpdate()
    {
        if (art == null || enemy == null || enemy.IsDefeated || Time.timeScale <= 0f) return;
        if (proxy)
        {
            art.sprite = source.sprite;
            art.flipX = source.flipX;
            art.flipY = source.flipY;
            art.sortingLayerID = source.sortingLayerID;
            art.sortingOrder = source.sortingOrder;
        }

        float dt = Mathf.Max(Time.deltaTime, .0001f);
        float vx = (transform.position.x - lastX) / dt;
        lastX = transform.position.x;
        speed = Mathf.Lerp(speed, Mathf.Abs(vx), Mathf.Clamp01(10f * dt));
        if (vx > .05f) facing = 1; else if (vx < -.05f) facing = -1;

        bool winding = enemy.IsWindingUp;
        if (wasWinding && !winding)
        {
            lungeStart = Time.time;
            lungeDirection = PlayerSide();
            CombatFx.Dust(new Vector3(art.bounds.center.x, art.bounds.min.y, 0f), lungeDirection,
                art.sortingLayerID, art.sortingOrder - 1, kind == Kind.Ghost ? .7f : .8f,
                kind == Kind.Ghost ? new Color(.5f, .95f, 1f, .45f) : (Color?)null);
        }
        wasWinding = winding;

        float t = Time.time + seed;
        Vector2 offset = Vector2.zero;      // world units
        Vector2 squash = Vector2.one;
        float rotation = 0f;
        Color color = baseColor;

        if (kind == Kind.Slime)
        {
            hopPhase += dt * (1.5f + speed * 1.2f);
            float air = Mathf.Abs(Mathf.Sin(hopPhase * Mathf.PI));   // 0 = touching down
            float ground = (1f - air) * (1f - air);
            offset.y = air * .16f;
            squash = new Vector2(1f + .11f * ground - .05f * air, 1f - .11f * ground + .07f * air);
            rotation = -facing * Mathf.Min(speed, 2.5f) * 2.5f;
        }
        else
        {
            offset = new Vector2(Mathf.Sin(t * 1.3f) * .03f, Mathf.Sin(t * 2.4f) * .09f);
            rotation = -facing * Mathf.Clamp(speed * 5f, 0f, 12f) + Mathf.Sin(t * 1.7f) * 3f;
            float breathe = Mathf.Sin(t * 2.4f + 1f) * .03f;
            squash = new Vector2(1f + breathe, 1f - breathe);
            color.a = .86f + .12f * Mathf.Sin(t * 3f);
        }

        if (winding)
        {
            float p = enemy.WindupProgress;
            int dir = PlayerSide();
            squash = Vector2.Lerp(squash, kind == Kind.Slime ? new Vector2(1.22f, .76f) : new Vector2(.9f, 1.12f), p);
            offset.x += -dir * .16f * p + Random.Range(-1f, 1f) * .03f * p;
            if (kind == Kind.Ghost) offset.y += .12f * p;
            rotation = dir * 14f * p;
            float flash = .5f + .5f * Mathf.Sin(Time.time * 40f);
            color = Color.Lerp(color, new Color(1f, .42f, .28f, color.a), .45f + .35f * flash);
        }

        float lunge = (Time.time - lungeStart) / LungeTime;
        if (lunge >= 0f && lunge < 1f)
        {
            float k = Mathf.Sin(lunge * Mathf.PI);
            offset.x += lungeDirection * .5f * k;
            if (kind == Kind.Slime) offset.y += .12f * k;
            squash = Vector2.Lerp(squash, new Vector2(1.28f, .84f), k);
            rotation = -lungeDirection * 16f * k;
        }

        if (Time.time < hurtUntil)
        {
            float k = (hurtUntil - Time.time) / HurtTime;
            offset.x += hurtDirection * .24f * k;
            squash = Vector2.Lerp(squash, new Vector2(.84f, 1.16f), k);
            rotation += hurtDirection * 12f * k;
            color = Color.Lerp(color, new Color(1f, .35f, .35f, color.a), k);
        }

        // Slimes squash against the floor, not around their middle.
        if (kind == Kind.Slime) offset.y += (squash.y - 1f) * pivotFromBottom * artHeight * Mathf.Abs(artTransform.lossyScale.y);

        Vector3 parentScale = artTransform.parent != null ? artTransform.parent.lossyScale : Vector3.one;
        artTransform.localPosition = basePosition + new Vector3(offset.x / Mathf.Max(.0001f, Mathf.Abs(parentScale.x)),
            offset.y / Mathf.Max(.0001f, Mathf.Abs(parentScale.y)), 0f);
        artTransform.localScale = new Vector3(baseScale.x * squash.x, baseScale.y * squash.y, baseScale.z);
        artTransform.localRotation = Quaternion.Euler(0f, 0f, rotation);
        art.color = color;
    }
}
