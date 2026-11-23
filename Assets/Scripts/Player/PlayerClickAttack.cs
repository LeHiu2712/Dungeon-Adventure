using UnityEngine;

public class PlayerClickAttack : MonoBehaviour
{
    [Header("Auto-Aim Attack Settings")]
    [SerializeField] private GameObject projectilePrefab; // Prefab đạn
    [SerializeField] private int attackDamage = 15;       // Sát thương gốc
    [SerializeField] private float attackCooldown = 0.5f; // Thời gian hồi chiêu gốc

    [Header("Critical Hit Settings")]
    [SerializeField] private float baseCritRate = 5f;     // Tỉ lệ chí mạng gốc (5%)
    [SerializeField] private float baseCritDamage = 150f; // Sát thương chí mạng gốc (150%)

    // Các chỉ số thực tế sau khi cộng dồn nâng cấp
    private int currentAttackDamage;
    private float currentAttackCooldown;
    private float currentCritRate;
    private float currentCritDamage;

    // Tổng phần trăm cộng dồn từ các thẻ nâng cấp
    private float totalDamageBonusPercent = 0f;
    private float totalAttackSpeedBonusPercent = 0f;
    private float totalCritRateBonus = 0f;
    private float totalCritDamageBonus = 0f;

    private float lastAttackTime;
    [Header("Audio Settings")]
    private GunController gunController;
    [SerializeField] private AudioSource sfxSource;       // Loa AudioSource
    [SerializeField] private AudioClip[] shootClips;      // Danh sách âm thanh bắn

    void Awake()
    {
        currentAttackDamage = attackDamage;
        currentAttackCooldown = attackCooldown;
        currentCritRate = baseCritRate;
        currentCritDamage = baseCritDamage;

        if (gunController == null)
        {
            gunController = GetComponentInChildren<GunController>();
        }
    }

    void Update()
    {
        if (Time.time >= lastAttackTime + currentAttackCooldown)
        {
            PerformDirectionalAttack();
            lastAttackTime = Time.time;
        }
    }

    void PerformDirectionalAttack()
    {
        if (Camera.main == null) return;

        Vector3 mouseScreenPosition = Input.mousePosition;
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPosition);
        mouseWorldPosition.z = 0f;

        Vector2 attackDirection = (mouseWorldPosition - transform.position).normalized;

        if (projectilePrefab != null)
        {
            GameObject proj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            if (gunController != null)
            {
                gunController.Shoot();
            }

            float angle = Mathf.Atan2(attackDirection.y, attackDirection.x) * Mathf.Rad2Deg;
            proj.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));

            // Tính sát thương cuối cùng theo bậc chí mạng
            int finalDamage = CalculateDamageWithCrit(out int critTier);

            Bullet bulletScript = proj.GetComponent<Bullet>();
            if (bulletScript != null)
            {
                bulletScript.SetDamage(finalDamage, critTier);
            }

            if (critTier > 0)
            {
                Debug.Log($"<color=orange>[CRIT TIER {critTier}! - ClickAttack]</color> Damage: {finalDamage}");
            }
        }
    }

    /// <summary>
    /// Tính toán sát thương hỗ trợ Crit Rate vượt 100% (1CD, 2CD, 3CD...)
    /// </summary>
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
        Debug.Log($"[ClickAttack] ATK +{percentBonus}% (Total: +{totalDamageBonusPercent}%) -> {currentAttackDamage}");
    }

    public void ApplyAttackSpeedUpgrade(float percentBonus)
    {
        totalAttackSpeedBonusPercent += percentBonus;
        currentAttackCooldown = attackCooldown / (1f + totalAttackSpeedBonusPercent / 100f);
        Debug.Log($"[ClickAttack] Attack Speed +{percentBonus}% (Total: +{totalAttackSpeedBonusPercent}%) -> Cooldown: {currentAttackCooldown:F3}s");
    }

    public void ApplyCritRateUpgrade(float flatPercentBonus)
    {
        totalCritRateBonus += flatPercentBonus;
        // Không giới hạn trần 100% nữa để cho phép kích hoạt 2CD, 3CD...
        currentCritRate = Mathf.Max(0f, baseCritRate + totalCritRateBonus);
        Debug.Log($"[ClickAttack] Crit Rate +{flatPercentBonus}% -> Current: {currentCritRate}%");
    }

    public void ApplyCritDamageUpgrade(float percentBonus)
    {
        totalCritDamageBonus += percentBonus;
        currentCritDamage = baseCritDamage + totalCritDamageBonus;
        Debug.Log($"[ClickAttack] Crit Damage +{percentBonus}% -> Current: {currentCritDamage}%");
    }
}
