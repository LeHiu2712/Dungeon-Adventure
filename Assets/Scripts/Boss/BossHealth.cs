using UnityEngine;

public class BossHealth : MonoBehaviour
{
    [SerializeField]
    private int maxHealth = 500; // Máu tối đa của Boss

    [Header("EXP Reward Settings")]
    [SerializeField] private int expReward = 100; // Số EXP nhận được khi tiêu diệt Boss này
    [SerializeField] private int goldReward = 2;

    [Header("UI Settings")]
    [SerializeField] private EnemyHealthBar healthBar; // Kéo HealthBarCanvas của Boss vào đây

    private int currentHealth;
    private bool isDead = false;
    private EnemySpawner enemySpawner;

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

    public void TakeDamage(int damage, int critTier = 0)
    {
        if (isDead || damage <= 0)
        {
            return;
        }

        currentHealth = Mathf.Max(currentHealth - damage, 0);

        // Hiển thị con số sát thương nhảy lên tại vị trí của Enemy/Boss
        if (DamagePopupManager.Instance != null)
        {
            DamagePopupManager.Instance.ShowDamage(damage, transform.position, critTier);
        }

        if (healthBar != null)
        {
            healthBar.UpdateHealth(currentHealth);
        }

        if (currentHealth == 0)
        {
            Die();
        }
    }


    public void SetSpawner(EnemySpawner spawner)
    {
        enemySpawner = spawner;
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        // 1. Cộng EXP cho Player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && player.TryGetComponent<PlayerExperience>(out var playerExp))
        {
            playerExp.GainExperience(expReward);
        }

        // 2. Báo cáo cho EnemySpawner để sinh đợt quái tiếp theo
        if (enemySpawner == null)
        {
            enemySpawner = FindFirstObjectByType<EnemySpawner>();
        }
        if (enemySpawner != null)
        {
            enemySpawner.OnBossKilled();
        }
        if (ExpOrbSpawner.Instance != null)
        {
            ExpOrbSpawner.Instance.SpawnOrbs(expReward, transform.position);
        }

        if (GoldSpawner.Instance != null)
        {
            GoldSpawner.Instance.SpawnGold(goldReward, transform.position);
        }


        // 3. Hủy đối tượng Boss
        Destroy(gameObject);
    }
}
