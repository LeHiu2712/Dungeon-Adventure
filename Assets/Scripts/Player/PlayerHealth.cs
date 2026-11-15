using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100; // Máu tối đa gốc trên Inspector
    private int currentMaxHealth;
    private int currentHealth;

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

        // Tính máu tối đa mới dựa trên máu gốc
        currentMaxHealth = Mathf.RoundToInt(maxHealth * (1f + percentBonus / 100f));

        // Cộng thêm phần máu tối đa vừa tăng vào lượng máu hiện tại
        int healthGained = currentMaxHealth - oldMaxHealth;
        currentHealth += healthGained;

        // Cập nhật lại thanh máu trên giao diện
        if (healthBarUI != null)
        {
            healthBarUI.SetMaxHealth(currentMaxHealth);
            healthBarUI.SetHealth(currentHealth);
        }

        Debug.Log($"[PlayerHealth] Đã nâng cấp Cường Tráng (+{percentBonus}%)! HP: {currentHealth}/{currentMaxHealth}");
    }

    public int GetMaxHealth() => currentMaxHealth;
    public int GetCurrentHealth() => currentHealth;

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
