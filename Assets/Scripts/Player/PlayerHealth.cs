using UnityEngine;

[RequireComponent(typeof(PlayerStats))]
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private HealthBarUI healthBarUI;
    [SerializeField] private GameManager gameManager;

    private PlayerStats stats;
    private PlayerMovement playerMovement;
    private HitFlashEffect hitFlash;
    private int currentHealth;

    private void Awake()
    {
        stats = GetComponent<PlayerStats>();
        hitFlash = GetComponent<HitFlashEffect>();
        playerMovement = GetComponent<PlayerMovement>();
    }

    private void OnEnable()
    {
        if (stats != null)
            stats.OnMaxHealthChanged += HandleMaxHealthChanged;
    }

    private void OnDisable()
    {
        if (stats != null)
            stats.OnMaxHealthChanged -= HandleMaxHealthChanged;
    }

    private void Start()
    {
        currentHealth = stats.CurrentMaxHealth;

        if (healthBarUI != null)
        {
            healthBarUI.SetMaxHealth(stats.CurrentMaxHealth);
            healthBarUI.SetHealth(currentHealth);
        }
    }

    private void HandleMaxHealthChanged(int oldMaxHealth, int newMaxHealth)
    {
        int healthGained = Mathf.Max(0, newMaxHealth - oldMaxHealth);
        currentHealth = Mathf.Clamp(currentHealth + healthGained, 0, newMaxHealth);

        if (healthBarUI != null)
        {
            healthBarUI.SetMaxHealth(newMaxHealth);
            healthBarUI.SetHealth(currentHealth);
        }
    }

    public void TakeDamage(int damage)
    {
        // Miễn nhiễm sát thương trong lúc đang Dash và trong khoảng InvincibleTime ngay sau khi Dash
        if (playerMovement != null && playerMovement.IsInvincible) return;

        if (damage <= 0 || currentHealth == 0) return;

        currentHealth = Mathf.Max(currentHealth - damage, 0);
        if (hitFlash != null)
        {
            hitFlash.TriggerFlash();
        }

        // Chỉ phát tiếng bị đánh khi Player vẫn còn sống (chết sẽ phát tiếng GameOver)
        if (currentHealth > 0)
        {
            EnemyHitSfx.Instance?.PlayPlayerHitSound();
        }

        if (healthBarUI != null)
        {
            healthBarUI.SetHealth(currentHealth);
        }

        if (currentHealth == 0)
        {
            Die();
        }
    }

    /// <summary>
    /// Hồi một lượng máu cố định (đã nhân với CurrentHealingMultiplier).
    /// </summary>
    public void Heal(int rawAmount)
    {
        if (rawAmount <= 0 || currentHealth <= 0 || currentHealth >= stats.CurrentMaxHealth) return;

        float multiplier = stats != null ? stats.CurrentHealingMultiplier : 1f;
        if (multiplier <= 0f) return;

        int finalHeal = Mathf.Max(1, Mathf.RoundToInt(rawAmount * multiplier));
        int previousHealth = currentHealth;
        currentHealth = Mathf.Clamp(currentHealth + finalHeal, 0, stats.CurrentMaxHealth);

        if (healthBarUI != null)
        {
            healthBarUI.SetHealth(currentHealth);
        }

        int actualHealed = currentHealth - previousHealth;
        Debug.Log($"<color=green>[PlayerHealth]</color> Hồi +{actualHealed} HP (Gốc: {rawAmount}, x{multiplier:F2}) -> HP: {currentHealth}/{stats.CurrentMaxHealth}");
    }

    /// <summary>
    /// Hồi máu theo phần trăm Máu Tối Đa hiện tại (dùng cho Lên cấp, Đá hồi máu...).
    /// </summary>
    public void HealPercent(float maxHealthPercent)
    {
        if (maxHealthPercent <= 0f || stats == null) return;

        int rawHeal = Mathf.Max(1, Mathf.RoundToInt(stats.CurrentMaxHealth * (maxHealthPercent / 100f)));
        Heal(rawHeal);
    }

    /// <summary>
    /// Đồng bộ lại máu đầy theo CurrentMaxHealth mới (gọi sau khi nạp nâng cấp vĩnh viễn đầu trận)
    /// </summary>
    public void SyncFullHealthWithStats()
    {
        if (stats == null) stats = GetComponent<PlayerStats>();

        currentHealth = stats.CurrentMaxHealth;

        if (healthBarUI != null)
        {
            healthBarUI.SetMaxHealth(stats.CurrentMaxHealth);
            healthBarUI.SetHealth(currentHealth);
        }
    }

    public int GetMaxHealth() => stats.CurrentMaxHealth;
    public int GetCurrentHealth() => currentHealth;
    public int CurrentHealth => currentHealth;

    private void Die()
    {
        Debug.Log("Player đã chết!");
        if (gameManager != null)
        {
            gameManager.GameOver();
        }
        else
        {
            Debug.LogWarning("GameManager chưa được gán trong PlayerHealth!");
        }
        Destroy(gameObject);
    }

    public void RestoreRunHealth(int savedHealth)
    {
        if (stats == null) stats = GetComponent<PlayerStats>();

        int maxHp = stats != null ? stats.CurrentMaxHealth : savedHealth;
        currentHealth = Mathf.Clamp(savedHealth, 1, maxHp);

        if (healthBarUI != null)
        {
            healthBarUI.SetMaxHealth(maxHp);
            healthBarUI.SetHealth(currentHealth);
        }
    }
}
