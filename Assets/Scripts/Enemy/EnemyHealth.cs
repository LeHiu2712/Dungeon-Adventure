using UnityEngine;

public class EnemyHealth : MonoBehaviour, IEnemyScalable
{
    [SerializeField]
    private int maxHealth = 50;

    [Header("EXP & Gold Reward Settings")]
    [SerializeField] private int expReward = 20;
    [SerializeField] private int goldReward = 2;
    [Tooltip("Tỉ lệ rơi vàng khi quái chết (1 = 100%, 0.55 = 55%). Dùng để cân bằng tổng vàng khi mật độ quái Swarm cao.")]
    [Range(0f, 1f)]
    [SerializeField] private float goldDropChance = 1f;

    [Header("UI Settings")]
    [SerializeField] private EnemyHealthBar healthBar;

    private int baseMaxHealth;
    private int baseExpReward;
    private int baseGoldReward;

    private int currentHealth;
    private bool isDead = false;
    private EnemySpawner enemySpawner;
    private HitFlashEffect hitFlash;

    private void Awake()
    {
        baseMaxHealth = maxHealth;
        baseExpReward = expReward;
        baseGoldReward = goldReward;

        currentHealth = maxHealth;
        enemySpawner = FindFirstObjectByType<EnemySpawner>();

        if (healthBar == null)
        {
            healthBar = GetComponentInChildren<EnemyHealthBar>();
        }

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

    /// <summary>
    /// Nhận hệ số scaling từ EnemySpawner ngay sau khi Instantiate
    /// </summary>
    public void ApplyDifficultyScaling(float hpMult, float damageMult, float speedMult, float expMult, float goldMult)
    {
        maxHealth = Mathf.Max(1, Mathf.RoundToInt(baseMaxHealth * hpMult));
        currentHealth = maxHealth;

        expReward = Mathf.Max(1, Mathf.RoundToInt(baseExpReward * expMult));
        goldReward = Mathf.Max(0, Mathf.RoundToInt(baseGoldReward * goldMult));

        if (healthBar != null)
        {
            healthBar.SetMaxHealth(maxHealth);
            healthBar.UpdateHealth(currentHealth);
        }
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

        // Phát âm thanh trúng đòn qua Singleton tập trung
        if (EnemyHitSfx.Instance != null)
        {
            EnemyHitSfx.Instance.PlayHitSound();
        }

        // Hiển thị con số sát thương nhảy lên tại vị trí của Enemy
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

        if (enemySpawner != null)
        {
            enemySpawner.OnEnemyKilled();
            enemySpawner.SpawnEnemy();
        }
        else
        {
            Debug.LogWarning("EnemyHealth không tìm thấy EnemySpawner!");
        }

        if (ExpOrbSpawner.Instance != null)
        {
            ExpOrbSpawner.Instance.SpawnOrbs(expReward, transform.position);
        }

        if (GoldSpawner.Instance != null && goldReward > 0 && Random.value <= goldDropChance)
        {
            GoldSpawner.Instance.SpawnGold(goldReward, transform.position);
        }

        Destroy(gameObject);
    }
}
