using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerHealth : MonoBehaviour
{
    public event Action<int, int> HealthChanged;
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float invulnerabilitySeconds = 1.2f;
    [SerializeField] private float dizzySeconds = .28f;
    [SerializeField] private float knockbackX = 4.2f;
    [SerializeField] private float knockbackY = 3.2f;
    public int MaxHealth => maxHealth;
    public int CurrentHealth { get; private set; }
    private Rigidbody2D body;
    private Animator animator;
    private PlayerController controller;
    private DizzyEffect dizzyEffect;
    private float invulnerableUntil;

    private void Awake()
    {
        // Older prefabs contain long stun values. Use the V36 combat tuning.
        invulnerabilitySeconds = 1.2f; dizzySeconds = .28f;
        knockbackX = 4.2f; knockbackY = 3.2f;
        body = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        controller = GetComponent<PlayerController>();
        dizzyEffect = GetComponent<DizzyEffect>();
        if (dizzyEffect == null) dizzyEffect = gameObject.AddComponent<DizzyEffect>();
        if (MathRunnerPlayerProfile.ArmorOwned) maxHealth++;
        CurrentHealth = maxHealth;
    }

    private void Start()
    {
        controller = GetComponent<PlayerController>();
        PublishHealth();
    }

    private void PublishHealth()
    {
        HealthChanged?.Invoke(CurrentHealth, maxHealth);
        HUDController.Instance?.SetHealth(CurrentHealth, maxHealth);
    }

    public void EquipArmor()
    {
        maxHealth++;
        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + 1);
        PublishHealth();
    }

    public void Heal(int points)
    {
        if (GameManager.Instance != null && GameManager.Instance.LevelFailed) return;
        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + Mathf.Max(0, points));
        PublishHealth();
    }

    public bool TakeDamage(int amount, Vector2 sourcePosition)
    {
        if (amount <= 0 || CurrentHealth <= 0 || Time.time < invulnerableUntil ||
            GameManager.Instance == null || !GameManager.Instance.IsPlaying) return false;
        if (DemoMode.Invincible) return false;   // V46 demo: immune to enemies, boss and traps
        invulnerableUntil = Time.time + invulnerabilitySeconds;
        if (MathRunnerPlayerProfile.TryBlockWithShield())
        {
            HUDController.Instance?.ShowToast("KHIÊN ĐỠ ĐÒN! Còn "+MathRunnerPlayerProfile.ShieldCharges+" lượt",1.3f);
            // Full knockback so a blocked spike hit carries the player OFF the trap;
            // the old weak push left them standing in it, draining all 3 charges.
            controller=GetComponent<PlayerController>(); controller?.ApplyHurtLock(dizzySeconds);
            if(body!=null) body.linearVelocity=new Vector2(transform.position.x>=sourcePosition.x ? knockbackX : -knockbackX,knockbackY);
            return true;
        }
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        AudioManager.Instance?.PlayHurt();
        if (animator != null) animator.Play("Player_Hurt");
        if (CurrentHealth == 0)
        {
            ResolveDeath();
            return true;
        }
        // Hurt input lock preserves physical knockback; UI pause is a separate lock.
        controller = GetComponent<PlayerController>();
        controller?.ApplyHurtLock(dizzySeconds);
        if (body != null)
        {
            float direction = transform.position.x >= sourcePosition.x ? 1f : -1f;
            body.linearVelocity = new Vector2(direction * knockbackX, knockbackY);
        }
        dizzyEffect?.Play(dizzySeconds, invulnerabilitySeconds);
        PublishHealth();
        HUDController.Instance?.ShowToast("BỊ ĐÁNH! Lùi lại hoặc chém để phản công", 1.8f);
        return true;
    }

    // Returns true if the current quiz must close because HP reached zero.
    public bool TakeQuizDamage()
    {
        if (CurrentHealth <= 0 || GameManager.Instance == null || GameManager.Instance.LevelFailed) return true;
        if (DemoMode.Invincible) return false;   // V46 demo: wrong/timed-out answers cost no heart
        CurrentHealth = Mathf.Max(0, CurrentHealth - 1);
        AudioManager.Instance?.PlayHurt();
        if (CurrentHealth == 0)
        {
            ResolveDeath();
            return true;
        }
        PublishHealth();
        return false;
    }

    public void HandleFall()
    {
        // Falling is handled even during post-hit invulnerability; otherwise a player
        // knocked into a pit kept falling off-screen until the timer expired.
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;
        if (DemoMode.Invincible)
        {
            // V46 demo: back to the checkpoint without losing a heart.
            Respawn();
            HUDController.Instance?.ShowToast("DEMO: rơi khỏi đường đi, trở về checkpoint (không mất tim).", 1.6f);
            return;
        }
        CurrentHealth = Mathf.Max(0, CurrentHealth - 1);
        AudioManager.Instance?.PlayHurt();
        if (CurrentHealth == 0) { ResolveDeath(); return; }
        Respawn();
        PublishHealth();
        HUDController.Instance?.ShowToast("Rơi khỏi đường đi: mất 1 tim, trở về checkpoint.", 2f);
    }

    private void ResolveDeath()
    {
        GameManager gm = GameManager.Instance;
        if (gm != null && !gm.ConsumeLife()) { PublishHealth(); return; }
        PublishHealth();
        if(gm!=null) gm.ReloadAfterLifeLoss();
    }

    public void Respawn()
    {
        dizzyEffect?.StopEffect();
        if (GameManager.Instance != null) GameManager.Instance.RespawnPlayer(transform, body);
        if (body != null) { body.linearVelocity = Vector2.zero; body.angularVelocity = 0f; }
        invulnerableUntil = Time.time + invulnerabilitySeconds;
        controller = GetComponent<PlayerController>();
        controller?.ResetAfterRespawn();
    }
}
