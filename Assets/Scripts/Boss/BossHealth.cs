using UnityEngine;

public class BossHealth : MonoBehaviour, IEnemyScalable
{
    [SerializeField] private int maxHealth = 500;

    [Header("EXP & Gold Reward Settings")]
    [SerializeField] private int expReward = 100;
    [SerializeField] private int goldReward = 15;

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
        if (isDead || damage <= 0) return;

        currentHealth = Mathf.Max(currentHealth - damage, 0);

        if (hitFlash != null)
        {
            hitFlash.TriggerFlash();
        }

        if (EnemyHitSfx.Instance != null)
            EnemyHitSfx.Instance.PlayHitSound();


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
        if (isDead) return;
        isDead = true;

        // 1. Rớt EXP Orb thay vì cộng thẳng EXP
        if (ExpOrbSpawner.Instance != null)
        {
            ExpOrbSpawner.Instance.SpawnOrbs(expReward, transform.position);
        }

        // 2. Rớt Gold Coin
        if (GoldSpawner.Instance != null)
        {
            GoldSpawner.Instance.SpawnGold(goldReward, transform.position);
        }

        // 3. Báo cáo cho EnemySpawner để kích hoạt LevelCleared (Mở Altar + Hút toàn map)
        if (enemySpawner == null)
        {
            enemySpawner = FindFirstObjectByType<EnemySpawner>();
        }
        if (enemySpawner != null)
        {
            enemySpawner.OnBossKilled();
        }

        // 4. Hủy đối tượng Boss
        Destroy(gameObject);
    }
}
