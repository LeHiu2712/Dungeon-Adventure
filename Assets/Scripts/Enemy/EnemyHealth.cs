using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField]
    private int maxHealth = 50;

    [Header("EXP Reward Settings")]
    [SerializeField] private int expReward = 20; // Số EXP nhận được khi tiêu diệt quái này (Boss có thể chỉnh số lớn hơn)

    private int currentHealth;
    private bool isDead = false;
    private EnemySpawner enemySpawner;

    [System.Obsolete]
    private void Awake()
    {
        currentHealth = maxHealth;
        enemySpawner = FindFirstObjectByType<EnemySpawner>();
    }

    public void SetSpawner(EnemySpawner spawner)
    {
        enemySpawner = spawner;
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
        {
            return;
        }

        currentHealth = Mathf.Max(currentHealth - damage, 0);

        Debug.Log("Enemy Health: " + currentHealth);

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

        // 3. Hủy đối tượng hiện tại
        Destroy(gameObject);
    }
}
