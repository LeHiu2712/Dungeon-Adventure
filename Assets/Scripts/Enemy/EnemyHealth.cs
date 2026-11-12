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

        // 1. TÌM PLAYER VÀ CỘNG EXP KHI TIÊU DIỆT ENEMY / BOSS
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

        // 2. Gọi spawner để tạo enemy mới (nếu có)
        if (enemySpawner != null)
        {
            enemySpawner.SpawnEnemy();
        }

        // 3. Hủy đối tượng Enemy khỏi Scene
        Destroy(gameObject);
    }
}
