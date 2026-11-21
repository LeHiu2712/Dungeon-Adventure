using UnityEngine;

public class PlayerAreaAttack : MonoBehaviour
{
    [Header("Area Attack Settings")]
    [SerializeField] private float attackRange = 3f;      // Bán kính tấn công xung quanh
    [SerializeField] private int attackDamage = 10;       // Sát thương gốc
    [SerializeField] private float attackInterval = 1.5f; // Thời gian hồi chiêu gốc
    [SerializeField] private LayerMask enemyLayer;        // Layer của Enemy

    [Header("Critical Hit Settings")]
    [SerializeField] private float baseCritRate = 5f;     // Tỉ lệ chí mạng gốc (5%)
    [SerializeField] private float baseCritDamage = 150f; // Sát thương chí mạng gốc (150%)

    // Các chỉ số thực tế
    private int currentAttackDamage;
    private float currentAttackInterval;
    private float currentCritRate;
    private float currentCritDamage;

    // Tổng phần trăm cộng dồn
    private float totalDamageBonusPercent = 0f;
    private float totalAttackSpeedBonusPercent = 0f;
    private float totalCritRateBonus = 0f;
    private float totalCritDamageBonus = 0f;

    private float attackTimer;

    void Awake()
    {
        currentAttackDamage = attackDamage;
        currentAttackInterval = attackInterval;
        currentCritRate = baseCritRate;
        currentCritDamage = baseCritDamage;
    }

    void Update()
    {
        attackTimer += Time.deltaTime;

        if (attackTimer >= currentAttackInterval)
        {
            PerformAreaAttack();
            attackTimer = 0f;
        }
    }

    void PerformAreaAttack()
    {
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, attackRange, enemyLayer);

        foreach (Collider2D enemy in hitEnemies)
        {
            int finalDamage = CalculateDamageWithCrit(out int critTier);

            EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(finalDamage, critTier);
                if (critTier > 0)
                    Debug.Log($"<color=orange>[CRIT TIER {critTier}! - AOE]</color> Hit {enemy.name} for {finalDamage} dmg!");
            }

            BossHealth bossHealth = enemy.GetComponent<BossHealth>();
            if (bossHealth != null)
            {
                bossHealth.TakeDamage(finalDamage, critTier);
                if (critTier > 0)
                    Debug.Log($"<color=orange>[CRIT TIER {critTier}! - AOE]</color> Hit Boss for {finalDamage} dmg!");
            }
        }
    }


    private int CalculateDamageWithCrit(out int critTier)
    {
        int guaranteedTiers = Mathf.FloorToInt(currentCritRate / 100f);
        float remainingChance = currentCritRate % 100f;

        int bonusTier = (Random.Range(0f, 100f) < remainingChance) ? 1 : 0;
        critTier = guaranteedTiers + bonusTier;

        if (critTier <= 0)
        {
            return currentAttackDamage;
        }

        float totalCritMultiplier = critTier * (currentCritDamage / 100f);
        return Mathf.RoundToInt(currentAttackDamage * totalCritMultiplier);
    }

    // --- CÁC HÀM NHẬN NÂNG CẤP TỪ UPGRADE MANAGER ---

    public void ApplyAttackUpgrade(float percentBonus)
    {
        totalDamageBonusPercent += percentBonus;
        currentAttackDamage = Mathf.RoundToInt(attackDamage * (1f + totalDamageBonusPercent / 100f));
    }

    public void ApplyAttackSpeedUpgrade(float percentBonus)
    {
        totalAttackSpeedBonusPercent += percentBonus;
        currentAttackInterval = attackInterval / (1f + totalAttackSpeedBonusPercent / 100f);
    }

    public void ApplyCritRateUpgrade(float flatPercentBonus)
    {
        totalCritRateBonus += flatPercentBonus;
        currentCritRate = Mathf.Max(0f, baseCritRate + totalCritRateBonus);
    }

    public void ApplyCritDamageUpgrade(float percentBonus)
    {
        totalCritDamageBonus += percentBonus;
        currentCritDamage = baseCritDamage + totalCritDamageBonus;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
