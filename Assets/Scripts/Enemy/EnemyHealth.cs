using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField]
    private int maxHealth = 50;

    [Header("EXP Reward Settings")]
    [SerializeField] private int expReward = 20; // Số EXP nhận được khi tiêu diệt quái này (Boss có thể chỉnh số lớn hơn)
    [SerializeField] private int goldReward = 2;

    [Header("UI Settings")]
    [SerializeField] private EnemyHealthBar healthBar; // Kéo HealthBarCanvas vào đây

    private int currentHealth;
    private bool isDead = false;
    private EnemySpawner enemySpawner;
    private HitFlashEffect hitFlash;

    [System.Obsolete]
    private void Awake()
    {
        currentHealth = maxHealth;
        enemySpawner = FindFirstObjectByType<EnemySpawner>();

        // Tự động tìm EnemyHealthBar ở đối tượng con nếu quên kéo thả trên Inspector
        if (healthBar == null)
        {
            healthBar = GetComponentInChildren<EnemyHealthBar>();
        }

        // Khởi tạo giá trị tối đa cho thanh máu
        if (healthBar != null)
        {
            healthBar.SetMaxHealth(maxHealth);
        }
        hitFlash = GetComponent<HitFlashEffect>();
    }

    public void SetSpawner(EnemySpawner spawner)
    {
        enemySpawner = spawner;
    }

    public void TakeDamage(int damage, int critTier = 0)
    {
        if (isDead || damage <= 0)
        {
            return;
        }

        currentHealth = Mathf.Max(currentHealth - damage, 0);
        // Kích hoạt hiệu ứng chớp sáng khi trúng đòn
        if (hitFlash != null)
        {
            hitFlash.TriggerFlash();
        }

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


    private void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;

        // 1. Cộng EXP cho Player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerExperience playerExp = player.GetComponent<PlayerExperience>();
            if (playerExp != null)
            {
                playerExp.GainExperience(expReward);
            }
        }

        // 2. Báo cáo về Spawner (để tính tiến độ ra Boss và gọi tiếp con mới)
        if (enemySpawner != null)
        {
            enemySpawner.OnEnemyKilled(); // Trừ số lượng quái để check Boss
            enemySpawner.SpawnEnemy();    // Gọi sinh con quái tiếp theo
        }
        else
        {
            Debug.LogWarning("EnemyHealth không tìm thấy EnemySpawner!");
        }
        if (ExpOrbSpawner.Instance != null)
        {
            ExpOrbSpawner.Instance.SpawnOrbs(expReward, transform.position);
        }

        if (GoldSpawner.Instance != null)
        {
            GoldSpawner.Instance.SpawnGold(goldReward, transform.position);
        }


        // 3. Hủy đối tượng hiện tại
        Destroy(gameObject);
    }
}
