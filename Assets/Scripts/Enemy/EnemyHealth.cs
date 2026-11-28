using UnityEngine;

public class EnemyHealth : MonoBehaviour, IEnemyScalable
{
    [SerializeField]
    private int maxHealth = 50;

    [Header("EXP & Gold Reward Settings")]
    [SerializeField] private int expReward = 20; // Số EXP nhận được khi tiêu diệt quái này (Boss có thể chỉnh số lớn hơn)
    [SerializeField] private int goldReward = 2;

    [Header("UI Settings")]
    [SerializeField] private EnemyHealthBar healthBar; // Kéo HealthBarCanvas vào đây

    [Header("Audio Settings")]
    [SerializeField] private EnemyHitSfx enemyHitSfx; // Có thể kéo tay hoặc tự lấy trong Awake
     public AudioSource sfxSource;
    public AudioClip[] hitClips;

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

        if (enemyHitSfx == null)
        {
            enemyHitSfx = GetComponent<EnemyHitSfx>();
        }

        if (enemyHitSfx == null)
        {
            enemyHitSfx = GetComponentInChildren<EnemyHitSfx>();
        }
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

        // Phát âm thanh trúng đòn (từ AudioSource của Enemy hoặc Manager)
        if (enemyHitSfx != null)
        {
            enemyHitSfx.PlayHitSound();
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

        // // 1. Cộng EXP cho Player (Depreciated)
        // GameObject player = GameObject.FindGameObjectWithTag("Player");
        // if (player != null)
        // {
        //     PlayerExperience playerExp = player.GetComponent<PlayerExperience>();
        //     if (playerExp != null)
        //     {
        //         playerExp.GainExperience(expReward);
        //     }
        // }

        // 2. Báo cáo về Spawner (để tính tiến độ ra Boss và gọi tiếp con mới)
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

        if (GoldSpawner.Instance != null)
        {
            GoldSpawner.Instance.SpawnGold(goldReward, transform.position);
        }

        // 3. Hủy đối tượng hiện tại
        Destroy(gameObject);
    }
}