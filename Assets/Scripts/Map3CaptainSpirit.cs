using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Captain owns movement and attack timing. EnemySlime retains HP/rewards only.
// Body overlap never damages the player; damage exists only in Strike state.
[RequireComponent(typeof(EnemySlime))]
public sealed class Map3CaptainSpirit : MonoBehaviour
{
    public static bool IsDefeated { get; private set; }
    // True while the player is inside the Captain's fight zone. The shop is
    // locked then, so the boss cannot be out-healed by pausing for potions.
    public static bool IsEngaged { get; private set; }
    public static void ResetLevelState() { IsDefeated = false; IsEngaged = false; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => ResetLevelState();
    public enum CombatPhase { Ready, Windup, Strike, Recovery, Cooldown, Defeated, StepWindup, ShadowStep, WaveWindup }
    [SerializeField] private CombatPhase phase = CombatPhase.Ready;
    [SerializeField] private float engageRange = 8f;
    [SerializeField] private float attackRange = 3.15f;
    [SerializeField] private float approachSpeed = 2.1f;
    [SerializeField] private int swordDamage = 1;
    // V45: drawn larger for a more imposing final boss (visual only; hit boxes unchanged).
    [SerializeField] private float visualScale = 1.15f;
    public CombatPhase Phase => phase;
    public bool StrikeActive => phase == CombatPhase.Strike && !IsDefeated;

    private static readonly Vector2 HitSize = new Vector2(2.9f, 1.8f);
    private readonly Collider2D[] nearby = new Collider2D[32];
    private readonly HashSet<PlayerHealth> hitThisStrike = new HashSet<PlayerHealth>();
    private EnemySlime enemy;
    private Transform player;
    private SpriteRenderer bossArt, slashArt, warningArt;
    private Sprite warningSprite;
    private float phaseRemaining, phaseDuration;
    private float minX, maxX;
    private int attackDirection = -1, strikesRemaining;
    private bool introduced, rageAnnounced;
    private float stepCooldown, stepFrom, stepTarget;
    private int patrolDirection = -1;
    private bool Enraged => enemy != null && enemy.CurrentHealth <= enemy.MaxHealth / 2;
    // V46: weightier acting. The sword step really carries the captain forward
    // (blocked by the player's body like any other move); the rest is visual.
    public SpriteRenderer ArtRenderer => bossArt;
    private SpriteRenderer arcArt;
    private Vector3 slashBaseScale = Vector3.one;
    private float strikeFrom, strikeTo, flinchUntil, flinchDirection, lastX, walkSpeed, walkCycle;
    private int lastStep;
    private const float StrikeStep = .85f, FlinchTime = .22f;
    // V46: ranged "spectral sword wave" used when the sword cannot reach the
    // player (other deck, edge of the arena, or blocked), so the captain never
    // just stands and waits.
    private float waveCooldown = 1.2f, stuckTime;
    private bool waveAnnounced;
    private const float WaveRangeY = 4.5f;

    private void Awake()
    {
        enemy = GetComponent<EnemySlime>();
        enemy.ConfigureContactDamage(false);
        enemy.SetMovementPaused(true);
        // Use the whole encounter deck, including the spectral glide over its trap.
        minX = transform.position.x - 7.5f;
        maxX = transform.position.x + 2.7f;
    }

    private void Start()
    {
        foreach (SpriteRenderer candidate in GetComponentsInChildren<SpriteRenderer>(true))
            if (candidate.gameObject.name == "GhostCaptainArt") { bossArt = candidate; break; }
        CreateAttackVisuals();
        enemy.Damaged += OnDamaged;
        lastX = transform.position.x;
        SetPose(0);
        Enter(CombatPhase.Ready, 0f);
    }

    private void CreateAttackVisuals()
    {
        GameObject slash = new GameObject("CaptainSwordArc_VisualOnly");
        slash.transform.SetParent(transform, false);
        slashArt = slash.AddComponent<SpriteRenderer>();
        slashArt.sprite = Resources.Load<Sprite>("MathRunnerUI/BossSlash");
        slashArt.sortingLayerName = "Props";
        slashArt.sortingOrder = 85;
        if (bossArt != null) slashArt.sharedMaterial = bossArt.sharedMaterial;
        if (slashArt.sprite != null)
            slash.transform.localScale = new Vector3(HitSize.x / slashArt.sprite.bounds.size.x,
                HitSize.y / slashArt.sprite.bounds.size.y, 1f);
        slashArt.enabled = false;
        slashBaseScale = slash.transform.localScale;

        arcArt = CombatFx.MakeRenderer("CaptainSwingTrail_VisualOnly", transform, CombatFx.Arc,
            new Color(.55f, 1f, 1f, .85f), slashArt.sortingLayerID, 84);
        arcArt.enabled = false;

        GameObject warning = new GameObject("CaptainAttackWarning_Harmless");
        warning.transform.SetParent(transform, false);
        warningArt = warning.AddComponent<SpriteRenderer>();
        Texture2D white = Texture2D.whiteTexture;
        warningSprite = Sprite.Create(white, new Rect(0, 0, white.width, white.height),
            new Vector2(.5f, .5f), white.width);
        warningArt.sprite = warningSprite;
        warningArt.sortingLayerName = "Props";
        warningArt.sortingOrder = 80;
        if (bossArt != null) warningArt.sharedMaterial = bossArt.sharedMaterial;
        warning.transform.localScale = new Vector3(HitSize.x, .13f, 1f);
        warningArt.enabled = false;
        // No physical attack collider: sword effects cannot be mistaken for
        // the boss's vulnerable body by the player's own sword query.
    }

    // Scene.name allocates a string; only re-read it when the active scene changes.
    private Scene checkedScene;
    private bool checkedSceneIsGhostShip;
    private bool GhostShipSceneActive()
    {
        Scene active = SceneManager.GetActiveScene();
        if (active != checkedScene)
        {
            checkedScene = active;
            checkedSceneIsGhostShip = active.name == "Level03_GhostShip";
        }
        return checkedSceneIsGhostShip;
    }

    private void Update()
    {
        if (IsDefeated || enemy == null || enemy.IsDefeated) return;
        enemy.SetMovementPaused(true);
        if (Time.timeScale <= 0f || !GhostShipSceneActive()) return;
        if (player == null)
        {
            PlayerController actor = FindAnyObjectByType<PlayerController>();
            if (actor != null) player = actor.transform;
        }
        if (player == null) return;
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;
        stepCooldown = Mathf.Max(0f, stepCooldown - Time.deltaTime);
        waveCooldown = Mathf.Max(0f, waveCooldown - Time.deltaTime);
        IsEngaged = Mathf.Abs(player.position.x - transform.position.x) <= engageRange &&
                    Mathf.Abs(player.position.y - transform.position.y) <= 3f;
        if (Enraged && !rageAnnounced)
        {
            rageAnnounced = true;
            HUDController.Instance?.ShowToast("THUYỀN TRƯỞNG NỔI GIẬN! Cẩn thận hai nhát chém liên tiếp.", 2.5f);
        }
        if (phase == CombatPhase.Ready) { ApproachOrAttack(); return; }

        phaseRemaining -= Time.deltaTime;
        float progress = 1f - Mathf.Clamp01(phaseRemaining / Mathf.Max(.01f, phaseDuration));
        if (phase == CombatPhase.StepWindup && bossArt != null)
            bossArt.color = Color.Lerp(Color.white, new Color(.35f, 1f, 1f, .55f), progress);
        if (phase == CombatPhase.ShadowStep)
        {
            float next = Mathf.Lerp(stepFrom, stepTarget, Mathf.SmoothStep(0f, 1f, progress));
            transform.position = new Vector3(enemy.ClampMoveX(next), transform.position.y, transform.position.z);
            if (bossArt != null)
            {
                bossArt.transform.localPosition = new Vector3(0f, -.5f + Mathf.Sin(progress * Mathf.PI) * .7f, 0f);
                bossArt.color = new Color(.5f, 1f, 1f, .6f);
            }
        }
        if (phase == CombatPhase.WaveWindup && bossArt != null)
            bossArt.color = Color.Lerp(Color.white, new Color(.55f, 1f, 1f, 1f), progress * (.7f + .3f * Mathf.Sin(Time.time * 30f)));
        if (phase == CombatPhase.Windup)
        {
            if (warningArt != null) warningArt.color = new Color(1f, .25f, .08f,
                .6f + .35f * Mathf.Abs(Mathf.Sin(Time.time * 13f)));
            if (bossArt != null) bossArt.color = Color.Lerp(Color.white, new Color(1f, .83f, .55f), progress * .65f);
        }
        if (phase == CombatPhase.Strike)
        {
            // The sword step: most of the distance in the first 40% of the swing.
            float step = 1f - Mathf.Pow(1f - Mathf.Clamp01(progress / .4f), 3f);
            float x = Mathf.Lerp(strikeFrom, strikeTo, step);
            transform.position = new Vector3(enemy.ClampMoveX(x), transform.position.y, transform.position.z);
            // Evaluate every active frame, including a player entering mid-swing.
            ResolveSwordHits();
            if (slashArt != null)
            {
                float open = 1f - Mathf.Pow(1f - Mathf.Clamp01(progress / .3f), 2f);
                slashArt.color = new Color(1f, 1f, 1f, 1f - progress * .6f);
                slashArt.transform.localScale = new Vector3(slashBaseScale.x * Mathf.Lerp(.35f, 1.08f, open),
                    slashBaseScale.y * Mathf.Lerp(.75f, 1.05f, open), 1f);
                slashArt.transform.localRotation = Quaternion.Euler(0f, 0f, attackDirection * Mathf.Lerp(28f, -6f, open));
            }
            CombatFx.PlaceArc(arcArt, (Vector2)transform.position + new Vector2(attackDirection * .3f, .75f), 2.6f, .72f,
                attackDirection, progress, Enraged ? new Color(1f, .55f, .35f, .9f) : new Color(.55f, 1f, 1f, .85f));
        }
        if (phaseRemaining > 0f) return;
        switch (phase)
        {
            case CombatPhase.StepWindup:
                stepFrom = transform.position.x;
                Enter(CombatPhase.ShadowStep, .65f);
                break;
            case CombatPhase.ShadowStep:
                stepCooldown = 4f;
                Enter(CombatPhase.Ready, 0f);
                break;
            case CombatPhase.Windup: BeginStrike(); break;
            case CombatPhase.Strike: Enter(CombatPhase.Recovery, .55f); break;
            case CombatPhase.Recovery:
                if (strikesRemaining > 0) BeginWindup(.55f);
                else Enter(CombatPhase.Cooldown, Enraged ? .8f : 1.05f);
                break;
            case CombatPhase.Cooldown: Enter(CombatPhase.Ready, 0f); break;
            case CombatPhase.WaveWindup:
                LaunchWave();
                Enter(CombatPhase.Cooldown, Enraged ? .7f : .95f);
                break;
        }
    }

    private void ApproachOrAttack()
    {
        float dx = player.position.x - transform.position.x;
        float dy = Mathf.Abs(player.position.y - transform.position.y);
        if (introduced && Mathf.Abs(dx) <= engageRange + 1f && dy > 3f && dy <= WaveRangeY && waveCooldown <= 0f)
        {
            BeginWave(dx);
            return;
        }
        if (Mathf.Abs(dx) > engageRange || dy > 3f)
        {
            float x = transform.position.x + patrolDirection * approachSpeed * .35f * Time.deltaTime;
            if (x <= minX + .4f || x >= maxX - .4f) patrolDirection *= -1;
            attackDirection = patrolDirection;
            transform.position = new Vector3(enemy.ClampMoveX(Mathf.Clamp(x, minX + .4f, maxX - .4f)), transform.position.y, transform.position.z);
            SetPose(0);
            return;
        }
        if (!introduced)
        {
            introduced = true;
            HUDController.Instance?.ShowToast("THUYỀN TRƯỞNG MA: thấy giơ kiếm thì lùi hoặc né ra sau!", 2.4f);
        }
        attackDirection = dx >= 0f ? 1 : -1;
        SetPose(0);
        if (Mathf.Abs(dx) > attackRange)
        {
            if (Mathf.Abs(dx) > 4f && stepCooldown <= 0f && player.position.x >= minX - 1f && player.position.x <= maxX + 1f)
            {
                stepTarget = Mathf.Clamp(player.position.x - attackDirection * 2.2f, minX, maxX);
                if (Mathf.Abs(stepTarget - transform.position.x) > 1f)
                {
                    if (warningArt != null)
                    {
                        warningArt.transform.localPosition = new Vector3(stepTarget - transform.position.x, -.43f, 0f);
                        warningArt.color = new Color(.2f, .9f, 1f, .8f);
                    }
                    Enter(CombatPhase.StepWindup, .65f);
                    return;
                }
            }
            float before = transform.position.x;
            float x = Mathf.MoveTowards(transform.position.x, player.position.x,
                (Enraged ? approachSpeed * 1.15f : approachSpeed) * Time.deltaTime);
            transform.position = new Vector3(enemy.ClampMoveX(Mathf.Clamp(x, minX, maxX)), transform.position.y, transform.position.z);
            // Pinned at the edge of its deck or blocked: throw a wave instead of waiting.
            stuckTime = Mathf.Abs(transform.position.x - before) < .001f ? stuckTime + Time.deltaTime : 0f;
            if (stuckTime > .45f && waveCooldown <= 0f) BeginWave(dx);
            return;
        }
        stuckTime = 0f;
        if (dy > 1.9f)
        {
            // Close but on a different level: the sword cannot reach, the wave can.
            if (waveCooldown <= 0f) BeginWave(dx);
            return;
        }
        strikesRemaining = Enraged ? 2 : 1;
        BeginWindup(Enraged ? .7f : .9f);
    }

    private void OnDamaged(int damage)
    {
        flinchUntil = Time.time + FlinchTime;
        flinchDirection = player != null && player.position.x > transform.position.x ? -1f : 1f;
    }

    private void LateUpdate()
    {
        if (bossArt == null || IsDefeated || Time.timeScale <= 0f) return;
        float dt = Mathf.Max(Time.deltaTime, .0001f);
        float vx = (transform.position.x - lastX) / dt;
        lastX = transform.position.x;
        if (phase == CombatPhase.ShadowStep) return;

        float progress = 1f - Mathf.Clamp01(phaseRemaining / Mathf.Max(.01f, phaseDuration));
        float breathing = Mathf.Sin(Time.time * 2.8f);
        int dir = attackDirection;
        // Forward lean is -dir degrees (top of the body tilts towards dir).
        Vector2 offset = new Vector2(0f, breathing * .045f);
        float rotation = breathing * 1.2f;
        Vector2 squash = Vector2.one;

        walkSpeed = Mathf.Lerp(walkSpeed, phase == CombatPhase.Ready ? Mathf.Abs(vx) : 0f, Mathf.Clamp01(8f * dt));
        if (walkSpeed > .15f)
        {
            // Heavy stride: body rises between footfalls and leans into the walk.
            walkCycle += dt * (4.5f + walkSpeed * 1.6f);
            float stride = Mathf.Abs(Mathf.Sin(walkCycle));
            float amount = Mathf.Clamp01(walkSpeed / 2f);
            offset.y += stride * .14f * amount;
            rotation += -Mathf.Sign(vx) * 4f * amount + Mathf.Sin(walkCycle * 2f) * 1.5f * amount;
            squash = new Vector2(1f + (1f - stride) * .03f * amount, 1f - (1f - stride) * .03f * amount);
            int step = Mathf.FloorToInt(walkCycle / Mathf.PI);
            if (step != lastStep)
            {
                lastStep = step;
                CombatFx.Dust(new Vector3(transform.position.x, transform.position.y - .5f, 0f), Mathf.Sign(vx),
                    bossArt.sortingLayerID, bossArt.sortingOrder - 2, .55f * amount, new Color(.55f, .9f, 1f, .35f));
            }
        }

        switch (phase)
        {
            case CombatPhase.WaveWindup:
            case CombatPhase.Windup:
            {
                // Draw back and rise onto the back foot, trembling with effort.
                float p = Mathf.SmoothStep(0f, 1f, progress);
                offset += new Vector2(-dir * .32f * p + Random.Range(-1f, 1f) * .025f * p, .12f * p);
                rotation = dir * 11f * p;
                squash = new Vector2(1f - .05f * p, 1f + .05f * p);
                break;
            }
            case CombatPhase.Strike:
            {
                float k = 1f - Mathf.Pow(1f - Mathf.Clamp01(progress / .35f), 3f);
                offset += new Vector2(dir * .22f * k, -.06f * k);
                rotation = Mathf.Lerp(dir * 11f, -dir * 14f, k);
                squash = new Vector2(1f + .07f * k, 1f - .07f * k);
                break;
            }
            case CombatPhase.Recovery:
            {
                float k = Mathf.SmoothStep(0f, 1f, progress);
                offset += new Vector2(dir * .22f * (1f - k), -.06f * (1f - k));
                rotation = Mathf.Lerp(-dir * 14f, 0f, k);
                break;
            }
        }

        Color tint = bossArt.color;
        if (Time.time < flinchUntil)
        {
            float k = (flinchUntil - Time.time) / FlinchTime;
            offset.x += flinchDirection * .2f * k;
            rotation += flinchDirection * 6f * k;
            squash = Vector2.Lerp(squash, new Vector2(.95f, 1.04f), k);
            tint = Color.Lerp(phase == CombatPhase.Windup ? tint : Color.white, new Color(1f, .5f, .5f, 1f), k);
        }
        else if (phase != CombatPhase.Windup && phase != CombatPhase.StepWindup) tint = Color.white;
        bossArt.color = tint;
        bossArt.transform.localPosition = new Vector3(offset.x, -.5f + offset.y, 0f);
        bossArt.transform.localRotation = Quaternion.Euler(0f, 0f, rotation);
        bossArt.transform.localScale = new Vector3(visualScale * squash.x, visualScale * squash.y, 1f);
    }

    private void BeginWave(float dx)
    {
        attackDirection = dx >= 0f ? 1 : -1;
        stuckTime = 0f;
        waveCooldown = Enraged ? 2.0f : 2.8f;
        if (!waveAnnounced)
        {
            waveAnnounced = true;
            HUDController.Instance?.ShowToast("THUYỀN TRƯỞNG PHÓNG SÓNG KIẾM MA! Nhảy qua hoặc né ra!", 2.4f);
        }
        Enter(CombatPhase.WaveWindup, Enraged ? .55f : .75f);
    }

    private void LaunchWave()
    {
        if (player == null || bossArt == null) return;
        Vector2 from = (Vector2)transform.position + new Vector2(attackDirection * 1.3f, .85f);
        Vector2 aim = (Vector2)player.position + new Vector2(0f, .55f) - from;
        // Mostly horizontal; never steeper than ~40 degrees, never backwards.
        aim.x = attackDirection * Mathf.Max(Mathf.Abs(aim.x), Mathf.Abs(aim.y) * 1.2f, .5f);
        float speed = Enraged ? 9f : 7.5f;
        CaptainSwordWave.Spawn(from, aim.normalized * speed, swordDamage, bossArt.sortingLayerID, bossArt.sortingOrder + 3);
        if (Enraged)
        {
            Vector2 high = Quaternion.Euler(0f, 0f, attackDirection * 14f) * aim.normalized;
            CaptainSwordWave.Spawn(from + Vector2.up * .3f, high * speed * .92f, swordDamage, bossArt.sortingLayerID, bossArt.sortingOrder + 3);
        }
        AudioManager.Instance?.PlayAttack();
        CombatFx.Shake(.12f, .2f);
        CombatFx.HitSpark(from, attackDirection, new Color(.5f, 1f, 1f, 1f), bossArt.sortingLayerID, bossArt.sortingOrder + 4, .8f);
    }

    private void BeginWindup(float seconds)
    {
        // Lock direction for the entire windup/strike so the player can dodge behind.
        attackDirection = player != null && player.position.x >= transform.position.x ? 1 : -1;
        PositionAttackVisuals();
        Enter(CombatPhase.Windup, seconds);
    }

    private void BeginStrike()
    {
        strikesRemaining--;
        hitThisStrike.Clear();
        strikeFrom = transform.position.x;
        strikeTo = Mathf.Clamp(strikeFrom + attackDirection * (Enraged ? StrikeStep * 1.2f : StrikeStep), minX, maxX);
        Enter(CombatPhase.Strike, .4f);
        AudioManager.Instance?.PlayAttack();
        CombatFx.Shake(Enraged ? .2f : .14f, .25f);
        if (bossArt != null)
            CombatFx.Dust(new Vector3(transform.position.x, transform.position.y - .5f, 0f), attackDirection,
                bossArt.sortingLayerID, bossArt.sortingOrder - 2, 1.1f, new Color(.55f, .9f, 1f, .5f));
        ResolveSwordHits();
    }

    private void Enter(CombatPhase next, float seconds)
    {
        phase = next;
        phaseRemaining = phaseDuration = seconds;
        if (warningArt != null) warningArt.enabled = next == CombatPhase.Windup || next == CombatPhase.StepWindup;
        if (slashArt != null) { slashArt.enabled = next == CombatPhase.Strike; slashArt.color = Color.white; }
        if (arcArt != null && next != CombatPhase.Strike) arcArt.enabled = false;
        SetPose(next == CombatPhase.Windup || next == CombatPhase.WaveWindup ? 1 : next == CombatPhase.Strike ? 2 : next == CombatPhase.Recovery ? 3 : 0);
    }

    private void SetPose(int index)
    {
        if (bossArt == null) return;
        Sprite pose = Map3CharacterSprites.CaptainPose(index);
        if (pose != null) bossArt.sprite = pose;
        bossArt.transform.localPosition = new Vector3(0f, -.5f, 0f);
        bossArt.transform.localScale = Vector3.one * visualScale;
        bossArt.transform.localRotation = Quaternion.identity;
        bossArt.flipX = attackDirection > 0;
        bossArt.color = Color.white;
    }

    private Vector2 HitCenter => (Vector2)transform.position + new Vector2(attackDirection * 1.6f, .65f);
    private void PositionAttackVisuals()
    {
        if (slashArt != null)
        {
            slashArt.transform.localPosition = new Vector3(attackDirection * 1.6f, .65f, 0f);
            slashArt.flipX = attackDirection < 0;
        }
        if (warningArt != null)
            warningArt.transform.localPosition = new Vector3(attackDirection * 1.6f, -.43f, 0f);
    }

    private void ResolveSwordHits()
    {
        if (!StrikeActive || enemy == null || enemy.IsDefeated) return;
        Physics2D.SyncTransforms();
        int count = Physics2D.OverlapBox(HitCenter, HitSize, 0f, PhysicsQuery.DefaultFilter(), nearby);
        for (int i = 0; i < count; i++)
        {
            PlayerHealth health = nearby[i] != null ? nearby[i].GetComponentInParent<PlayerHealth>() : null;
            if (health == null || !hitThisStrike.Add(health)) continue;
            health.TakeDamage(swordDamage, transform.position);
        }
    }

    private void OnDisable()
    {
        IsEngaged = false;
        phase = CombatPhase.Defeated;
        if (slashArt != null) slashArt.enabled = false;
        if (warningArt != null) warningArt.enabled = false;
        if (arcArt != null) arcArt.enabled = false;
        hitThisStrike.Clear();
    }
    private void OnDestroy()
    {
        if (warningSprite != null) Destroy(warningSprite);
        if (enemy != null) enemy.Damaged -= OnDamaged;
    }
    public void NotifyDefeated()
    {
        if (IsDefeated) return;
        IsDefeated = true;
        IsEngaged = false;
        Enter(CombatPhase.Defeated, 0f);
        HUDController.Instance?.ShowToast("ĐÃ ĐÁNH BẠI THUYỀN TRƯỞNG MA! +100 VÀNG", 2.8f);
    }
}
