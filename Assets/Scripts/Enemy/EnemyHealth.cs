using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField]
    private int maxHealth = 50;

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

    // Hàm nhận sát thương từ đạn hoặc vũ khí của Player
    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
        {
            return;
        }

        currentHealth = Mathf.Max(currentHealth - damage, 0);

        Debug.Log("Enemy Health: " + currentHealth);

        // Kiểm tra nếu máu về 0 thì gọi hàm Die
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

        // Gọi spawner để tạo enemy mới (nếu có)
        if (enemySpawner != null)
        {
            enemySpawner.SpawnEnemy();
        }

        // Hủy (xóa) GameObject Enemy khỏi Scene ngay lập tức
        Destroy(gameObject);
    }
}
