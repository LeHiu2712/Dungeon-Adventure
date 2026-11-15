using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;

    [SerializeField]
    private HealthBarUI healthBarUI;
    [SerializeField]
    private GameManager gameManager;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    private void Start()
    {
        if (healthBarUI != null)
        {
            healthBarUI.SetMaxHealth(maxHealth);
        }
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || currentHealth == 0)
        {
            return;
        }

        currentHealth =
        Mathf.Max(currentHealth - damage, 0);

        // Debug.Log("Player Health: " + currentHealth);
        if (healthBarUI != null)
        {
            healthBarUI.SetHealth(currentHealth);
        }

        if (currentHealth == 0)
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
        // Thêm xử lý Game Over ở đây nếu cần
        Destroy(gameObject);
    }
}
