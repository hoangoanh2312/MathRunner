using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    // V26: tuned against the 0.7–1.1 unit steps in all three maps.
    public float moveSpeed = 5.6f;
    public float jumpForce = 8.3f;

    [Header("Ground Check")]
    [SerializeField] private float groundCheckDistance = 0.08f;

    [Header("Fall Respawn")]
    public float fallY = -8.25f;

    [Header("Attack")]
    // Reach is SlashBoxNear/Far below; the slash effect is scaled to that box.
    [SerializeField] private float attackDuration = 0.35f;
    [SerializeField] private float attackCooldown = 0.35f;

    private readonly RaycastHit2D[] groundHits = new RaycastHit2D[6];

    private Rigidbody2D playerBody;
    private Collider2D playerCollider;
    private SpriteRenderer playerSprite;
    private Animator playerAnimator;
    private PlayerSceneVisual sceneVisual;
    private float nextVisualRepairAt;
    private PlayerHealth playerHealth;
    private ContactFilter2D groundFilter;

    private float horizontalInput;
    private bool jumpRequested;
    private float jumpBufferedUntil;
    private float lastGroundedAt;
    private float initialGravity;
    private bool holdJump;
    private float glideBudget;
    private bool isGrounded;
    private bool inputEnabled = true;
    private float hurtUntil;
    private bool facingRight = true;
    private string currentAnimation;
    private float attackUntil;
    private float nextAttackTime;
    private float attackStartedAt;
    private bool attackRequested;
    private readonly HashSet<EnemySlime> enemiesHitThisSwing = new HashSet<EnemySlime>();
    private readonly List<Collider2D> slashHits = new List<Collider2D>();
    private PlayerSceneVisual.Pose visualPose = PlayerSceneVisual.Pose.Idle;
    private float visualPoseSince;

    // V40: the damage box is exactly where the slash effect (PlayerSlashV40)
    // is drawn (see PlayerSceneVisual.PlaceSlash). Measured from the body centre in the
    // facing direction and from the feet upwards, in world units.
    public const float SlashBoxNear = 0.25f, SlashBoxFar = 1.55f;
    public const float SlashBoxBottom = 0.05f, SlashBoxTop = 1.75f;
    public bool FacingRight => facingRight;

    // V47: Wind Boots active skill. SHIFT (or hotbar slot 4) bursts into a
    // wind sprint for 3/4/5 s (boot level 1/2/3), then recharges.
    public const float WindSpeedMultiplier = 1.7f;
    public const float WindCooldownSeconds = 8f;
    private float windUntil = -100f, windReadyAt = -100f, nextWindFx;
    public static float WindDuration(int level) => level <= 0 ? 0f : 2f + Mathf.Min(3, level);
    public bool IsWindSprinting => Time.time < windUntil;
    public float WindRemaining => Mathf.Max(0f, windUntil - Time.time);
    public float WindCooldownRemaining => IsWindSprinting ? 0f : Mathf.Max(0f, windReadyAt - Time.time);

    public bool TryWindSprint(out string message)
    {
        int level = MathRunnerPlayerProfile.SpeedLevel;
        if (level <= 0) { message = "Chưa có Giày Gió, mua ở cửa hàng (B)."; return false; }
        if (IsWindSprinting) { message = "Đang lướt gió: còn " + Mathf.CeilToInt(WindRemaining) + " giây!"; return false; }
        if (Time.time < windReadyAt) { message = "Giày Gió đang nạp gió: còn " + Mathf.CeilToInt(windReadyAt - Time.time) + " giây."; return false; }
        float duration = WindDuration(level);
        windUntil = Time.time + duration;
        windReadyAt = windUntil + WindCooldownSeconds;
        message = "GIÓ LƯỚT! Chạy siêu tốc trong " + duration.ToString("0") + " giây";
        if (playerCollider != null)
        {
            Bounds b = playerCollider.bounds;
            int layer = playerSprite != null ? playerSprite.sortingLayerID : 0;
            int order = playerSprite != null ? playerSprite.sortingOrder : 45;
            CombatFx.HitSpark(b.center, facingRight ? -1f : 1f, new Color(.55f, .95f, 1f, 1f), layer, order + 2, .8f);
            CombatFx.Dust(new Vector3(b.center.x, b.min.y, 0f), facingRight ? 1f : -1f, layer, order - 2, 1.3f,
                new Color(.80f, .97f, 1f, .6f));
        }
        CombatFx.Shake(.05f, .15f);
        AudioManager.Instance?.PlayJump();
        return true;
    }

    private void UpdateWindFx()
    {
        if (!IsWindSprinting || playerCollider == null || Time.time < nextWindFx) return;
        nextWindFx = Time.time + .045f;
        Bounds b = playerCollider.bounds;
        float back = facingRight ? -1f : 1f;
        int layer = playerSprite != null ? playerSprite.sortingLayerID : 0;
        int order = playerSprite != null ? playerSprite.sortingOrder : 45;
        bool moving = Mathf.Abs(horizontalInput) > .1f;
        // Wind streaks blowing off the back of the cat.
        for (int i = 0; i < 2; i++)
        {
            Vector3 at = new Vector3(b.center.x + back * b.extents.x * .6f,
                Random.Range(b.min.y + .1f, b.max.y - .1f), 0f);
            CombatFx.Ember(at, new Vector2(back * Random.Range(3f, 6f), Random.Range(-.3f, .3f)),
                Random.Range(.18f, .32f), new Color(.72f, .96f, 1f, .75f), layer, order - 1, .3f);
        }
        // Afterimage + dust kicks only while actually running.
        if (moving && Random.value < .55f)
            CombatFx.AfterImage(playerSprite, new Color(.45f, .9f, 1f, .45f), .22f);
        if (moving && isGrounded && Random.value < .3f)
            CombatFx.Dust(new Vector3(b.center.x, b.min.y, 0f), facingRight ? 1f : -1f, layer, order - 2, .7f,
                new Color(.85f, .97f, 1f, .45f));
        // Last second: flicker so the player knows it is about to end.
        if (playerSprite != null)
            playerSprite.color = WindRemaining < 1f && Mathf.Repeat(Time.time * 8f, 1f) < .5f
                ? new Color(.75f, .95f, 1f, 1f) : Color.white;
    }

    // Baked from the actual 47-frame PirateCat PNG using alpha > 50%.
    // The source frame rectangles include 3-13 transparent pixels BELOW the
    // painted boots; aligning only SpriteRenderer.bounds caused hovering.
    private static readonly byte[] TransparentBottomPixels =
    {
        5,5,6,6,5,5,5,5,5,5,5,5,5,5,9,5,8,8,9,5,7,5,3,6,
        6,5,5,6,13,9,6,5,7,8,5,5,5,6,6,6,9,7,6,5,5,5,5
    };

    public bool IsGrounded => isGrounded;

    private void Awake()
    {
        playerBody = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
        RepairPlayerVisual();
        playerSprite = FindUsableCatRenderer();
        playerAnimator = playerSprite != null ? playerSprite.GetComponent<Animator>() : null;
        playerHealth = GetComponent<PlayerHealth>();

        playerBody.freezeRotation = true;
        initialGravity = playerBody.gravityScale;
        jumpBufferedUntil = -100f;
        lastGroundedAt = -100f;

        if (playerSprite != null)
        {
            playerSprite.enabled = true;
            playerSprite.color = Color.white;
            playerSprite.sortingLayerName = "Player";
            playerSprite.sortingOrder = 45;
            // Facing is corrected per frame: idle/attack and running use different source directions.
            facingRight = true;
            ApplyVisualFacing();
        }

        groundFilter = new ContactFilter2D
        {
            useTriggers = false
        };
    }

    private void Start()
    {
        // V42 safety net: if the map is already running when this player spawns
        // (retry after a lost life), never start with locked controls.
        if (GameManager.Instance != null && GameManager.Instance.IsPlaying) inputEnabled = true;
        // Start occurs after scene activation; do not keep the disabled fallback
        // Animator chosen in Awake while imported animation bindings were settling.
        ResetSceneAnimation();
        EnsureCatVisible();
        if (playerSprite == null || !IsCatSprite(playerSprite.sprite))
            Debug.LogError("[V27] Pirate Cat sprite missing after repair. Reimport PirateCat_SpriteSheet and PlayerVisual.prefab.");
        AlignVisualFeetToCollider();
    }

    // Prefer a valid animation/sprite rather than the first placeholder in Hierarchy.
    // A disabled, blank SpriteRenderer could previously remain cached after repair,
    // leaving the cat invisible even while physics/HUD continued to work.
    private static Sprite lastCatSprite;   // checked every frame; reading texture.name allocates

    private static bool IsCatSprite(Sprite sprite)
    {
        if (sprite == null) return false;
        if (sprite == lastCatSprite) return true;
        Texture2D texture = sprite.texture;
        if (texture == null) return false;
        string textureName = texture.name;
        if (textureName != "PirateCat_SpriteSheet" && textureName != "PirateCatIdleFallback") return false;
        lastCatSprite = sprite;
        return true;
    }

    private SpriteRenderer FindUsableCatRenderer()
    {
        foreach (SpriteRenderer candidate in GetComponentsInChildren<SpriteRenderer>(true))
            if (candidate != null && IsCatSprite(candidate.sprite) &&
                candidate.transform.IsChildOf(transform)) return candidate;
        return null;
    }

    // Called by map setup after position / prefab setup, not just first Awake.
    public void VerifySpawnVisual()
    {
        RepairPlayerVisual();
        ResetSceneAnimation();
        EnsureCatVisible();
        AlignVisualFeetToCollider();
    }

    private void ResetSceneAnimation()
    {
        if (playerSprite == null) RepairPlayerVisual();
        if (playerSprite == null) return;
        playerAnimator = playerSprite.GetComponent<Animator>();
        if (playerAnimator != null)
        {
            if (playerAnimator.runtimeAnimatorController == null)
            {
                GameObject prefab = Resources.Load<GameObject>("MathRunnerMap2/PlayerVisual");
                Animator source = prefab != null ? prefab.GetComponentInChildren<Animator>(true) : null;
                if (source != null) playerAnimator.runtimeAnimatorController = source.runtimeAnimatorController;
            }
            if (playerAnimator.runtimeAnimatorController != null)
            {
                playerAnimator.enabled = true;
                playerAnimator.Rebind();
                playerAnimator.Play("Player_Idle", 0, 0f);
                playerAnimator.Update(0f);
                currentAnimation = "Player_Idle";
            }
        }
        if (sceneVisual != null) sceneVisual.ApplyFrame();
    }

    private void RepairPlayerVisual()
    {
        SpriteRenderer valid = FindUsableCatRenderer();
        if (valid == null)
        {
            Transform original = transform.Find("PlayerVisual");
            if (original != null)
            {
                valid = original.GetComponent<SpriteRenderer>();
                if (valid == null) valid = original.GetComponentInChildren<SpriteRenderer>(true);
                if (valid != null && !IsCatSprite(valid.sprite))
                {
                    valid.sprite = Resources.Load<Sprite>("MathRunnerUI/PirateCatIdleFallback");
                    Animator originalAnimator = valid.GetComponent<Animator>();
                    if (originalAnimator != null)
                        originalAnimator.enabled = false;
                }
            }
        }
        if (valid == null)
        {
            // Throttle emergency prefab recovery if an imported animation remains broken.
            if (Time.time < nextVisualRepairAt) return;
            nextVisualRepairAt = Time.time + 3f;
            GameObject prefab = Resources.Load<GameObject>("MathRunnerMap2/PlayerVisual");
            if (prefab == null)
            {
                Debug.LogError("[V27] PlayerVisual prefab unavailable: cannot restore cat.");
                return;
            }
            GameObject replacement = Instantiate(prefab, transform);
            replacement.name = "PlayerVisual_V27";
            replacement.transform.localPosition = Vector3.zero;
            replacement.transform.localRotation = Quaternion.identity;
            replacement.transform.localScale = Vector3.one;
            foreach (Collider2D extra in replacement.GetComponentsInChildren<Collider2D>(true))
                extra.enabled = false;
            valid = replacement.GetComponentInChildren<SpriteRenderer>(true);
            Debug.LogWarning("[V27] Restored missing Pirate Cat visual from PlayerVisual prefab.");
        }

        // Only ONE visible cat. Turn off broken placeholder and duplicated copies.
        foreach (SpriteRenderer child in GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (child == valid || child.transform.parent != null && child.transform.parent.name == "DizzyStars") continue;
            child.enabled = false;
        }
        if (valid == null) return;
        if (!IsCatSprite(valid.sprite))
        {
            // Safe fallback uses the game's actual Pirate Cat idle frame, not a placeholder square.
            valid.sprite = Resources.Load<Sprite>("MathRunnerUI/PirateCatIdleFallback");
            Animator brokenAnimator = valid.GetComponent<Animator>();
            if (brokenAnimator != null) brokenAnimator.enabled = false;
            Debug.LogWarning("[V27] Cat sprite import missing. Showing PirateCatIdleFallback (static idle sprite).");
        }
        valid.gameObject.SetActive(true);
        valid.enabled = true;
        valid.color = Color.white;
        valid.sortingLayerName = "Player";
        valid.sortingOrder = 60;
        playerSprite = valid;
        if (sceneVisual == null) sceneVisual = GetComponent<PlayerSceneVisual>();
        if (sceneVisual == null) sceneVisual = gameObject.AddComponent<PlayerSceneVisual>();
        sceneVisual.Bind(valid);
        if (valid.GetComponent<Animator>() != null) playerAnimator = valid.GetComponent<Animator>();
    }

    private void EnsureCatVisible()
    {
        // Animator has evaluated by LateUpdate. Remap the selected frame to
        // the scene-owned cat texture before identity checks and feet alignment.
        if (sceneVisual != null) sceneVisual.ApplyFrame();
        if (playerSprite == null || !IsCatSprite(playerSprite.sprite))
        {
            RepairPlayerVisual();
            playerSprite = FindUsableCatRenderer();
            if (playerSprite != null) playerAnimator = playerSprite.GetComponent<Animator>();
        }
        if (playerSprite == null) return;
        if (!playerSprite.gameObject.activeSelf) playerSprite.gameObject.SetActive(true);
        if (!playerSprite.enabled) playerSprite.enabled = true;
        if (playerSprite.sortingOrder < 60)
        {
            playerSprite.sortingLayerName = "Player";
            playerSprite.sortingOrder = 60;
        }
    }

    private void Update()
    {
        if (transform.position.y < fallY)
        {
            horizontalInput = 0f;
            jumpRequested = false;
            holdJump = false;
            attackRequested = false;
            playerHealth?.HandleFall();
            return;
        }

        if (!inputEnabled || Time.time < hurtUntil || Time.timeScale <= 0f)
        {
            horizontalInput = 0f;
            jumpRequested = false;
            holdJump = false;
            attackRequested = false;
            return;
        }

        ReadKeyboardInput();
        // Resolve facing BEFORE starting the attack so D+J/A+J in one frame
        // always swings in the same direction as the visible sword.
        UpdateFacingDirection();
        if (attackRequested && Time.time >= nextAttackTime)
            BeginAttack();
        if (Time.time < attackUntil)
            ResolveAttackHits();
        UpdateAnimation();
        UpdateWindFx();
        if (!IsWindSprinting && windUntil > 0f && playerSprite != null && playerSprite.color != Color.white &&
            Time.time - windUntil < .2f) playerSprite.color = Color.white;
    }

    private void FixedUpdate()
    {
        if (!inputEnabled || Time.time < hurtUntil) { jumpRequested = false; return; }
        int groundCount = playerCollider.Cast(Vector2.down, groundFilter, groundHits, groundCheckDistance);
        isGrounded = false;
        for (int i = 0; i < groundCount; i++)
            if (groundHits[i].normal.y > .55f && groundHits[i].collider.GetComponentInParent<EnemySlime>() == null)
                isGrounded = true;

        if (isGrounded) { lastGroundedAt = Time.time; glideBudget = 0f; }
        Vector2 velocity = playerBody.linearVelocity;
        // Purchases: +6% speed/level. Math reward: small, capped bonus.
        // Never accelerate so far that three jumps can bypass the whole route.
        float speed = moveSpeed * (1f + .06f * MathRunnerPlayerProfile.SpeedLevel) +
                      .12f * Mathf.Min(2, MathRunnerPlayerProfile.QuizMobilityBoost);
        velocity.x = IsWindSprinting
            ? horizontalInput * Mathf.Min(12.5f, Mathf.Min(7.25f, speed) * WindSpeedMultiplier)
            : horizontalInput * Mathf.Min(7.25f, speed);

        // Input buffering + coyote time make edge jumps consistent at high speeds.
        if (Time.time <= jumpBufferedUntil && Time.time - lastGroundedAt <= .11f)
        {
            float jump = jumpForce * (1f + .065f * MathRunnerPlayerProfile.JumpLevel) +
                         .10f * Mathf.Min(2, MathRunnerPlayerProfile.QuizMobilityBoost);
            velocity.y = Mathf.Min(10.2f, jump);
            glideBudget = .16f;
            lastGroundedAt = -100f;
            jumpBufferedUntil = -100f;
            isGrounded = false;
            AudioManager.Instance?.PlayJump();
        }

        // Math reward: a tiny glide near the apex, never endless air travel.
        bool glide = MathRunnerPlayerProfile.QuizMobilityBoost > 0 && holdJump &&
                     !isGrounded && glideBudget > 0f && velocity.y < -.15f && velocity.y > -5f;
        playerBody.gravityScale = glide ? initialGravity * .88f : initialGravity;
        if (glide) glideBudget = Mathf.Max(0f, glideBudget - Time.fixedDeltaTime);
        playerBody.linearVelocity = velocity;
        jumpRequested = false;
    }

    private void ReadKeyboardInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            holdJump = false;
            horizontalInput = 0f;
            attackRequested = false;
            return;
        }

        bool moveLeft = keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed;
        bool moveRight = keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed;
        horizontalInput = (moveRight ? 1f : 0f) - (moveLeft ? 1f : 0f);

        holdJump = keyboard.spaceKey.isPressed || keyboard.wKey.isPressed ||
                   keyboard.upArrowKey.isPressed;
        if (keyboard.spaceKey.wasPressedThisFrame ||
            keyboard.wKey.wasPressedThisFrame ||
            keyboard.upArrowKey.wasPressedThisFrame)
        {
            jumpRequested = true;
            jumpBufferedUntil = Time.time + .13f;
        }

        attackRequested = keyboard.qKey.wasPressedThisFrame || keyboard.jKey.wasPressedThisFrame || keyboard.kKey.wasPressedThisFrame;
    }

    private void BeginAttack()
    {
        attackStartedAt = Time.time;
        attackUntil = attackStartedAt + attackDuration;
        nextAttackTime = attackStartedAt + attackCooldown;
        enemiesHitThisSwing.Clear();
        currentAnimation = "Player_Attack";
        if (playerAnimator != null && playerAnimator.isActiveAndEnabled) playerAnimator.Play("Player_Attack", 0, 0f);
        AudioManager.Instance?.PlayAttack();
        if (isGrounded && playerCollider != null && playerSprite != null)
            CombatFx.Dust(new Vector3(playerCollider.bounds.center.x, playerCollider.bounds.min.y, 0f), facingRight ? 1f : -1f,
                playerSprite.sortingLayerID, playerSprite.sortingOrder - 1, .5f);
    }

    private void ResolveAttackHits()
    {
        float swingTime = Time.time - attackStartedAt;
        // Damage only while the arc is on screen (slash + follow-through frames).
        if (playerCollider == null || Time.timeScale <= 0f ||
            swingTime < PlayerSceneVisual.WindupEnd || swingTime >= PlayerSceneVisual.FollowEnd)
            return;

        GetSlashBox(out Vector2 center, out Vector2 size);

        // Check on every active animation frame, rather than once on keydown:
        // fast patrolling slimes are no longer missed between frames.
        // Same query as OverlapBoxAll, but into a reused list (no garbage per frame).
        Physics2D.OverlapBox(center, size, 0f, PhysicsQuery.DefaultFilter(), slashHits);
        foreach (Collider2D hit in slashHits)
        {
            EnemySlime slime = hit.GetComponentInParent<EnemySlime>();
            if (slime != null && !slime.IsDefeated && enemiesHitThisSwing.Add(slime))
            {
                if (slime.TakeSwordHit(MathRunnerPlayerProfile.Damage))
                {
                    MathRunnerPlayerProfile.SwordHitConfirmed();
                    PlayHitFeedback(slime, hit.bounds, center, size);
                    string status = slime.IsBoss && !slime.IsDefeated
                        ? "BOSS " + slime.CurrentHealth + "/" + slime.MaxHealth + " HP  •  DAME " + MathRunnerPlayerProfile.Damage
                        : "CHÉM TRÚNG QUÁI! SÁT THƯƠNG: " + MathRunnerPlayerProfile.Damage;
                    HUDController.Instance?.ShowToast(status, 1.0f);
                }
            }
        }
    }

    // V46: sparks where the blade meets the enemy, a damage number, a short
    // hit-stop and a camera kick (longer when the hit defeats the enemy).
    private void PlayHitFeedback(EnemySlime slime, Bounds target, Vector2 center, Vector2 size)
    {
        float facing = facingRight ? 1f : -1f;
        float contactX = Mathf.Clamp(center.x + facing * size.x * .2f, target.min.x, target.max.x);
        float contactY = Mathf.Clamp(center.y, target.min.y + .1f, target.max.y);
        Vector3 at = new Vector3(contactX, contactY, 0f);
        bool boss = slime.IsBoss;
        bool killed = slime.IsDefeated;
        int layer = playerSprite != null ? playerSprite.sortingLayerID : 0;
        int order = (playerSprite != null ? playerSprite.sortingOrder : 60) + 5;
        Color tint = boss ? new Color(.55f, .95f, 1f, 1f) : new Color(1f, .8f, .35f, 1f);
        CombatFx.HitSpark(at, facing, tint, layer, order, boss ? 1.35f : 1f);
        CombatFx.DamageNumber(at + new Vector3(0f, .25f, 0f), MathRunnerPlayerProfile.Damage,
            killed ? new Color(1f, .45f, .3f, 1f) : new Color(1f, .9f, .4f, 1f), layer, order, boss);
        CombatFx.HitStop(killed ? (boss ? .22f : .09f) : .05f);
        CombatFx.Shake(killed ? .16f : boss ? .1f : .07f, killed ? .22f : .14f);
    }

    // Same box the slash art covers; always in FRONT of the cat.
    public void GetSlashBox(out Vector2 center, out Vector2 size)
    {
        Bounds body = playerCollider != null ? playerCollider.bounds : new Bounds(transform.position, Vector3.one);
        float facing = facingRight ? 1f : -1f;
        float feet = body.min.y;
        center = new Vector2(body.center.x + facing * (SlashBoxNear + SlashBoxFar) * .5f,
                             feet + (SlashBoxBottom + SlashBoxTop) * .5f);
        size = new Vector2(SlashBoxFar - SlashBoxNear, SlashBoxTop - SlashBoxBottom);
    }

    private void OnDrawGizmosSelected()
    {
        if (playerCollider == null) playerCollider = GetComponent<Collider2D>();
        GetSlashBox(out Vector2 center, out Vector2 size);
        Gizmos.color = new Color(1f, .3f, .2f, .8f);
        Gizmos.DrawWireCube(center, size);
    }

    private void ApplyVisualFacing()
    {
        if (sceneVisual != null) sceneVisual.ApplyFacing(facingRight);
        else if (playerSprite != null) playerSprite.flipX = !facingRight;
    }

    private void UpdateFacingDirection()
    {
        // V38: facing is LOCKED for the whole swing. Pressing the opposite key
        // mid-attack used to flip the damage box behind the cat.
        if (Time.time < attackUntil) return;
        if (playerSprite != null && !Mathf.Approximately(horizontalInput, 0f))
        {
            facingRight = horizontalInput > 0f;
            ApplyVisualFacing();
        }
    }

    private void LateUpdate()
    {
        // Animator can reset enabled/color or scene overrides on the very first frame.
        EnsureCatVisible();
        UpdateVisualPose();
        if (playerSprite != null) ApplyVisualFacing();
        // Animation frames have different trimmed sprite bounds: realign each frame.
        AlignVisualFeetToCollider();
    }

    // V38: frames are chosen from gameplay state, not from the legacy Animator.
    private void UpdateVisualPose()
    {
        if (sceneVisual == null || !sceneVisual.IsReady) return;
        PlayerSceneVisual.Pose pose;
        if (GameManager.Instance != null && GameManager.Instance.LevelCompleted) pose = PlayerSceneVisual.Pose.Win;
        else if (Time.time < hurtUntil) pose = PlayerSceneVisual.Pose.Hurt;
        else if (Time.time < attackUntil) pose = PlayerSceneVisual.Pose.Attack;
        else if (!isGrounded) pose = playerBody != null && playerBody.linearVelocity.y > .1f
            ? PlayerSceneVisual.Pose.Jump : PlayerSceneVisual.Pose.Fall;
        else if (!Mathf.Approximately(horizontalInput, 0f)) pose = PlayerSceneVisual.Pose.Run;
        else pose = PlayerSceneVisual.Pose.Idle;
        SetVisualPose(pose);
        float t = pose == PlayerSceneVisual.Pose.Attack ? Time.time - attackStartedAt : Time.time - visualPoseSince;
        sceneVisual.ApplyFacing(facingRight);
        sceneVisual.SetPose(pose, t);
        if (pose == PlayerSceneVisual.Pose.Attack)
        {
            // The slash effect is drawn exactly over the damage box.
            GetSlashBox(out Vector2 center, out Vector2 size);
            sceneVisual.PlaceSlash(center, size);
            Bounds body = playerCollider != null ? playerCollider.bounds : new Bounds(transform.position, Vector3.one);
            sceneVisual.PlaceSwingTrail(new Vector2(body.center.x - (facingRight ? .1f : -.1f), body.min.y + .95f),
                SlashBoxFar + .05f, t);
        }
    }

    private void SetVisualPose(PlayerSceneVisual.Pose pose)
    {
        if (pose == visualPose) return;
        visualPose = pose;
        visualPoseSince = Time.time;
    }

    private void UpdateAnimation()
    {
        if (playerAnimator == null || !playerAnimator.isActiveAndEnabled)
        {
            return;
        }

        if (Time.time < attackUntil)
        {
            return;
        }

        string nextAnimation;
        if (!isGrounded)
        {
            nextAnimation = "Player_Jump";
        }
        else if (!Mathf.Approximately(horizontalInput, 0f))
        {
            nextAnimation = "Player_Run";
        }
        else
        {
            nextAnimation = "Player_Idle";
        }

        if (currentAnimation != nextAnimation)
        {
            playerAnimator.Play(nextAnimation);
            currentAnimation = nextAnimation;
        }
    }

    public void SetInputEnabled(bool enabled)
    {
        inputEnabled = enabled;
        if (!enabled)
        {
            horizontalInput = 0f;
            jumpRequested = false;
            holdJump = false;
            jumpBufferedUntil = -100f;
            attackRequested = false;
            if (playerBody != null && Time.time >= hurtUntil)
            {
                Vector2 velocity = playerBody.linearVelocity;
                velocity.x = 0f;
                playerBody.linearVelocity = velocity;
            }
        }
    }

    public void ApplyHurtLock(float seconds)
    {
        hurtUntil = Time.time + Mathf.Max(0f, seconds);
        horizontalInput = 0f;
        jumpRequested = holdJump = attackRequested = false;
        jumpBufferedUntil = -100f;
        attackUntil = 0f;
        enemiesHitThisSwing.Clear();
        if (playerBody != null) playerBody.gravityScale = initialGravity;
    }

    public void ResetAfterRespawn()
    {
        hurtUntil = 0f;
        inputEnabled = GameManager.Instance == null || GameManager.Instance.IsPlaying;
        horizontalInput = 0f;
        jumpRequested = false;
        isGrounded = false;
        jumpBufferedUntil = -100f;
        lastGroundedAt = -100f;
        holdJump = false;
        if (playerBody != null) playerBody.gravityScale = initialGravity;
        glideBudget = 0f;
        attackUntil = 0f;
        attackRequested = false;
        enemiesHitThisSwing.Clear();

        if (playerSprite != null)
        {
            facingRight = true;
            ApplyVisualFacing();
        }

        currentAnimation = "Player_Idle";
        if (playerAnimator != null && playerAnimator.isActiveAndEnabled) playerAnimator.Play("Player_Idle");
        SetVisualPose(PlayerSceneVisual.Pose.Idle);
    }

    private void OnDisable()
    {
        if (playerBody != null) playerBody.gravityScale = initialGravity;
    }

    // Transparent rows under the boots of a sheet frame, in sprite units (0 if unknown).
    // Cached per sprite: reading Sprite.name allocates, and this runs every frame.
    private Sprite cachedFootSprite;
    private float cachedFootOffset;

    private float TransparentBottomUnits(Sprite sprite)
    {
        if (sprite == cachedFootSprite) return cachedFootOffset;
        cachedFootSprite = sprite;
        cachedFootOffset = 0f;
        string spriteName = sprite.name;
        int lastUnderscore = spriteName.LastIndexOf('_');
        if (lastUnderscore >= 0 &&
            int.TryParse(spriteName.Substring(lastUnderscore + 1), out int frame) &&
            frame >= 0 && frame < TransparentBottomPixels.Length)
            cachedFootOffset = TransparentBottomPixels[frame] / sprite.pixelsPerUnit;
        return cachedFootOffset;
    }

    private void AlignVisualFeetToCollider()
    {
        if (playerSprite == null || playerCollider == null) return;
        if (!playerSprite.enabled || !playerCollider.enabled || playerSprite.sprite == null) return;

        float transparentBottom = TransparentBottomUnits(playerSprite.sprite) *
            Mathf.Abs(playerSprite.transform.lossyScale.y);
        // Drawn foot (not the transparent rectangle) lightly overlaps deck top.
        float paintedFeetY = playerSprite.bounds.min.y + transparentBottom;
        float delta = playerCollider.bounds.min.y - 0.045f - paintedFeetY;
        if (Mathf.Abs(delta) > 0.003f)
        {
            playerSprite.transform.position += Vector3.up * delta;
        }
    }
}
