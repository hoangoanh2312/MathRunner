using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class EnemySlime : MonoBehaviour
{
    [SerializeField] private float patrolDistance = 2.2f;
    [SerializeField] private float moveSpeed = 1.6f;
    [SerializeField] private int contactDamage = 1;
    [SerializeField] private int defeatScore = 50;

    private BoxCollider2D solidBody;
    private Collider2D playerBody;
    private float nextBodyAttack;
    private float bodyWindupUntil;
    private PlayerHealth pendingTarget;
    private float startX;
    private int direction = 1;
    private SpriteRenderer spriteRenderer;
    private bool defeated;
    private bool movementPaused;
    private bool sourceFacesLeft;
    public void ConfigureVisualFacing(bool facesLeft) { sourceFacesLeft = facesLeft; }
    private bool contactDamageEnabled = true;
    [SerializeField] private int maxHealth = 1;
    private int currentHealth;
    public bool IsDefeated => defeated;
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    // V46: hooks for the visual acting (EnemyMotion / captain flinch).
    public event System.Action<int> Damaged;
    private const float BodyWindupSeconds = .3f;
    public bool IsWindingUp => pendingTarget != null && !defeated;
    public float WindupProgress => pendingTarget == null ? 0f :
        Mathf.Clamp01(1f - (bodyWindupUntil - Time.time) / BodyWindupSeconds);
    public SpriteRenderer Art => motion != null ? motion.Art : spriteRenderer;
    private EnemyMotion motion;

    // Map 3 adds Map3CaptainSpirit right after this component, so the lookup is
    // cached from Start on (before that it is resolved on demand).
    private Map3CaptainSpirit captain;
    private bool captainResolved;
    private Map3CaptainSpirit Captain => captainResolved ? captain : GetComponent<Map3CaptainSpirit>();
    public bool IsBoss => Captain != null;

    // Bosses have attacks with a real hit window; their body cannot deal contact damage.
    public void ConfigureContactDamage(bool enabled) { contactDamageEnabled = enabled; }
    public void SetMovementPaused(bool paused) { movementPaused = paused; }

    // The same enemy script remains usable by existing Map 1/Map 2 prefabs.
    // Map 3's Captain is configured with additional HP at creation time.
    public void ConfigureCombat(int health, int rewardScore)
    {
        maxHealth = Mathf.Max(1, health);
        currentHealth = maxHealth;
        defeatScore = Mathf.Max(0, rewardScore);
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        EnemyHealthBar2D bar = GetComponent<EnemyHealthBar2D>();
        if (bar != null) bar.UpdateHealth(currentHealth, maxHealth);
    }

    public bool TakeSwordHit(int damage)
    {
        if (defeated || damage <= 0 || Time.timeScale <= 0f) return false;
        currentHealth = Mathf.Max(0, currentHealth - damage);
        UpdateHealthBar();
        Damaged?.Invoke(damage);
        if (currentHealth == 0) Defeat();
        return true;
    }

    // Runtime Map 2 tuning only. Map 1 keeps its prefab defaults unchanged.
    public void ConfigurePatrol(float halfWidth, float unitsPerSecond)
    {
        patrolDistance = Mathf.Clamp(halfWidth, 0.5f, 3f);
        moveSpeed = Mathf.Clamp(unitsPerSecond, 0.5f, 2.5f);
    }

    private void Awake()
    {
        startX = transform.position.x;
        currentHealth = Mathf.Max(1, maxHealth);
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        Collider2D hitbox = GetComponent<Collider2D>();
        hitbox.isTrigger = true;
    }

    private void Start()
    {
        Collider2D source = GetComponent<Collider2D>();
        GameObject body = new GameObject("LivingEnemyBody");
        body.transform.SetParent(transform, false);
        body.layer = gameObject.layer;
        solidBody = body.AddComponent<BoxCollider2D>();
        captain = GetComponent<Map3CaptainSpirit>();
        captainResolved = true;
        bool boss = captain != null;
        Vector3 scale = transform.lossyScale;
        // Feet match the encounter deck. Tall boss body prevents walking through its torso.
        solidBody.size = boss ? new Vector2(1.8f, 3.35f) :
            new Vector2(source.bounds.size.x / Mathf.Abs(scale.x), source.bounds.size.y / Mathf.Abs(scale.y));
        solidBody.offset = boss ? new Vector2(0f, 1.175f) : source.offset;
        solidBody.isTrigger = false;
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        if (!boss && spriteRenderer != null)
        {
            motion = gameObject.AddComponent<EnemyMotion>();
            motion.Bind(this, spriteRenderer);
        }
    }

    public float ClampMoveX(float proposed)
    {
        if (solidBody == null) return proposed;
        if (playerBody == null)
        {
            PlayerController actor = FindAnyObjectByType<PlayerController>();
            if (actor != null) playerBody = actor.GetComponent<Collider2D>();
        }
        if (playerBody == null) return proposed;
        Bounds a = solidBody.bounds, b = playerBody.bounds;
        if (a.max.y <= b.min.y || b.max.y <= a.min.y) return proposed;
        float dx = proposed - transform.position.x;
        if (dx > 0f && b.center.x > a.center.x)
            dx = Mathf.Min(dx, Mathf.Max(0f, b.min.x - a.max.x - .025f));
        if (dx < 0f && b.center.x < a.center.x)
            dx = Mathf.Max(dx, Mathf.Min(0f, b.max.x - a.min.x + .025f));
        return transform.position.x + dx;
    }

    private void Update()
    {
        if (defeated || Time.timeScale <= 0f)
        {
            return;
        }

        if (!IsBoss && HandleBodyAttack()) return;
        if (movementPaused) return;

        float nextX = transform.position.x + direction * moveSpeed * Time.deltaTime;
        if (nextX > startX + patrolDistance)
        {
            nextX = startX + patrolDistance;
            direction = -1;
        }
        else if (nextX < startX - patrolDistance)
        {
            nextX = startX - patrolDistance;
            direction = 1;
        }

        transform.position = new Vector3(ClampMoveX(nextX), transform.position.y, transform.position.z);
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = sourceFacesLeft ? direction > 0 : direction < 0;
        }
    }

    private bool HandleBodyAttack()
    {
        if (!contactDamageEnabled || solidBody == null) return false;
        ClampMoveX(transform.position.x); // acquire the current player collider
        if (pendingTarget != null)
        {
            if (Time.time < bodyWindupUntil) return true;
            Bounds a = solidBody.bounds;
            Bounds b = playerBody != null ? playerBody.bounds : new Bounds();
            if (playerBody != null && a.max.y > b.min.y && b.max.y > a.min.y &&
                Mathf.Abs(a.center.x-b.center.x) <= a.extents.x+b.extents.x+.35f)
                pendingTarget.TakeDamage(contactDamage, transform.position);
            pendingTarget = null;
            direction *= -1; // step away after the swing instead of pinning the player
            return false;
        }
        if (Time.time < nextBodyAttack || playerBody == null) return false;
        Bounds own = solidBody.bounds, target = playerBody.bounds;
        if (own.max.y > target.min.y && target.max.y > own.min.y &&
            Mathf.Abs(own.center.x-target.center.x) <= own.extents.x+target.extents.x+.15f)
        {
            pendingTarget = playerBody.GetComponentInParent<PlayerHealth>();
            if (pendingTarget == null) return false;
            bodyWindupUntil = Time.time + BodyWindupSeconds;
            nextBodyAttack = Time.time + 1.1f;
            return true;
        }
        return false;
    }

    private void LateUpdate()
    {
        if (motion != null && motion.enabled) return;   // EnemyMotion tints the art itself
        if (pendingTarget != null && spriteRenderer != null)
            spriteRenderer.color = new Color(1f,.53f,.34f,1f);
        else if (spriteRenderer != null && !IsBoss)
            spriteRenderer.color = Color.white;
    }

    public void Defeat()
    {
        if (defeated)
        {
            return;
        }

        defeated = true;
        GameManager.Instance?.AddScore(defeatScore);
        Map3CaptainSpirit boss = Captain;
        MathRunnerPlayerProfile.EnemyDefeated(boss != null);
        if (boss != null)
        {
            boss.NotifyDefeated();
            CombatFx.Defeat(boss.ArtRenderer, new Color(.55f, .95f, 1f, 1f), 2f);
        }
        else CombatFx.Defeat(Art, motion != null ? motion.Tint : new Color(1f, .82f, .4f, 1f), 1f);
        CombatFx.Shake(boss != null ? .45f : .12f, boss != null ? .6f : .18f);
        gameObject.SetActive(false);
    }
}
