using UnityEngine;

public class BossHealth : MonoBehaviour
{
    [SerializeField]
    private int maxHealth = 500; // Máu tối đa của Boss

    [Header("EXP Reward Settings")]
    [SerializeField] private int expReward = 100; // Số EXP nhận được khi tiêu diệt Boss này

    [Header("UI Settings")]
    [SerializeField] private EnemyHealthBar healthBar; // Kéo HealthBarCanvas của Boss vào đây

    private int currentHealth;
    private bool isDead = false;

    [System.Obsolete]
    private void Awake()
    {
        currentHealth = maxHealth;

        // Tự động tìm EnemyHealthBar ở đối tượng con nếu quên kéo thả trên Inspector
        if (healthBar == null)
        {
            healthBar = GetComponentInChildren<EnemyHealthBar>();
        }

        // Khởi tạo giá trị máu tối đa lên thanh máu
        if (healthBar != null)
        {
            healthBar.SetMaxHealth(maxHealth);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
        {
            return;
        }

        currentHealth = Mathf.Max(currentHealth - damage, 0);

        // Cập nhật thanh máu trên đầu Boss
        if (healthBar != null)
        {
            healthBar.UpdateHealth(currentHealth);
        }

        Debug.Log("Boss Health: " + currentHealth);

        if (currentHealth == 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;

        // 1. TÌM PLAYER VÀ CỘNG EXP KHI TIÊU DIỆT BOSS
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerExperience playerExp = player.GetComponent<PlayerExperience>();
            if (playerExp != null)
            {
                playerExp.GainExperience(expReward);
                Debug.Log("Tiêu diệt thành công, nhận được " + expReward + " EXP!");
            }
        }

        // 2. Hủy đối tượng BOSS khỏi Scene
        Destroy(gameObject);
    }
}
