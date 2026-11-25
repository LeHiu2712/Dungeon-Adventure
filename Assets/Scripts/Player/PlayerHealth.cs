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
        if (playerMovement != null && playerMovement.IsDashing) return;
        
        if (damage <= 0 || currentHealth == 0) return;

        currentHealth = Mathf.Max(currentHealth - damage, 0);

        if (hitFlash != null)
        {
            hitFlash.TriggerFlash();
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

    public int GetMaxHealth() => stats.CurrentMaxHealth;
    public int GetCurrentHealth() => currentHealth;
    public int CurrentHealth => currentHealth;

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
}
