using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    private int currentMaxHealth;
    private int currentHealth;
    private float totalHealthBonusPercent = 0f; // Cộng dồn % máu tối đa

    [SerializeField] private HealthBarUI healthBarUI;
    [SerializeField] private GameManager gameManager;

    void Awake()
    {
        currentMaxHealth = maxHealth;
        currentHealth = currentMaxHealth;
    }

    private void Start()
    {
        if (healthBarUI != null)
        {
            healthBarUI.SetMaxHealth(currentMaxHealth);
        }
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || currentHealth == 0)
        {
            return;
        }

        currentHealth = Mathf.Max(currentHealth - damage, 0);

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
    /// Hàm được UpgradeManager gọi khi chọn thẻ Cường Tráng (UGMH1)
    /// </summary>
    public void ApplyMaxHealthUpgrade(float percentBonus)
    {
        int oldMaxHealth = currentMaxHealth;
        totalHealthBonusPercent += percentBonus;

        currentMaxHealth = Mathf.RoundToInt(maxHealth * (1f + totalHealthBonusPercent / 100f));

        // Cộng phần máu tối đa vừa tăng thêm vào máu hiện tại
        int healthGained = currentMaxHealth - oldMaxHealth;
        currentHealth += healthGained;

        if (healthBarUI != null)
        {
            healthBarUI.SetMaxHealth(currentMaxHealth);
            healthBarUI.SetHealth(currentHealth);
        }

        Debug.Log($"[Cường Tráng] +{percentBonus}% (Tổng bonus: +{totalHealthBonusPercent}%) -> HP: {currentHealth}/{currentMaxHealth}");
    }

    public int GetMaxHealth() => currentMaxHealth;
    public int GetCurrentHealth() => currentHealth;

    public int CurrentHealth => currentHealth;

    public void SetHealth(int health)
    {
        currentHealth = Mathf.Clamp(health, 0, maxHealth);

        if (healthBarUI != null)
        {
            healthBarUI.SetHealth(currentHealth);
        }

        if (currentHealth == 0 && gameObject.activeSelf)
        {
            Die();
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
