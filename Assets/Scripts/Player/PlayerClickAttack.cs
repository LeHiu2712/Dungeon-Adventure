using UnityEngine;

public class PlayerClickAttack : MonoBehaviour
{
    [Header("Auto-Aim Attack Settings")]
    [SerializeField] private GameObject projectilePrefab; // Prefab đạn
    [SerializeField] private int attackDamage = 15;       // Sát thương gốc
    [SerializeField] private float attackCooldown = 0.5f; // Thời gian hồi chiêu gốc
    [SerializeField] private int baseProjectileCount = 1; // Số tia đạn gốc

    [Header("Multishot Spread Settings")]
    [Tooltip("Góc lệch mỗi bên của 2 tia trung tâm khi số đạn là số chẵn (VD: 1.5 -> 2 tia cách nhau 3 độ).")]
    [SerializeField] private float evenCenterHalfAngle = 1.5f;

    [Tooltip("Bước góc tỏa ra cho các cặp tia rìa bên ngoài (VD: 7 độ mỗi bậc).")]
    [SerializeField] private float outerSpreadStep = 7f;

    [Tooltip("Tỉ lệ chuyển hóa % Attack Speed thành % tốc độ bay của đạn (0.5 = tăng 50% hiệu quả, 1 = 100%).")]
    [SerializeField] private float bulletSpeedScaling = 0.5f;

    [Header("Critical Hit Settings")]
    [SerializeField] private float baseCritRate = 5f;     // Tỉ lệ chí mạng gốc (5%)
    [SerializeField] private float baseCritDamage = 150f; // Sát thương chí mạng gốc (150%)

    // Các chỉ số thực tế sau khi cộng dồn nâng cấp
    private int currentAttackDamage;
    private float currentAttackCooldown;
    private int currentProjectileCount;
    private float currentCritRate;
    private float currentCritDamage;

    // Tổng chỉ số cộng dồn từ các thẻ nâng cấp
    private float totalDamageBonusPercent = 0f;
    private float totalAttackSpeedBonusPercent = 0f;
    private int bonusProjectileCount = 0;
    private float totalCritRateBonus = 0f;
    private float totalCritDamageBonus = 0f;

    private float lastAttackTime;

    void Awake()
    {
        currentAttackDamage = attackDamage;
        currentAttackCooldown = attackCooldown;
        currentProjectileCount = Mathf.Max(1, baseProjectileCount);
        currentCritRate = baseCritRate;
        currentCritDamage = baseCritDamage;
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
        if (Camera.main == null || projectilePrefab == null) return;

        // 1. Tính góc gốc hướng từ Player đến vị trí chuột
        Vector3 mouseScreenPosition = Input.mousePosition;
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPosition);
        mouseWorldPosition.z = 0f;

        Vector2 attackDirection = (mouseWorldPosition - transform.position).normalized;
        float baseAngle = Mathf.Atan2(attackDirection.y, attackDirection.x) * Mathf.Rad2Deg;

        // 2. Tính hệ số tốc độ đạn dựa trên % Attack Speed hiện có
        float speedMultiplier = 1f + (totalAttackSpeedBonusPercent * bulletSpeedScaling / 100f);

        // 3. Khai hỏa theo quy luật Chẵn / Lẻ
        if (currentProjectileCount % 2 == 1)
        {
            // SỐ LẺ: 1 tia ở giữa (0 độ) + các cặp tia tỏa đều 2 bên
            int halfCount = currentProjectileCount / 2;
            for (int i = -halfCount; i <= halfCount; i++)
            {
                float angleOffset = i * outerSpreadStep;
                SpawnSingleBullet(baseAngle + angleOffset, speedMultiplier);
            }
        }
        else
        {
            // SỐ CHẴN: 2 tia giữa kẹp góc hẹp + các cặp tia ngoài tỏa rộng
            int halfCount = currentProjectileCount / 2;
            for (int i = 0; i < halfCount; i++)
            {
                float angleOffset = evenCenterHalfAngle + (i * outerSpreadStep);
                SpawnSingleBullet(baseAngle - angleOffset, speedMultiplier); // Tia nửa trái
                SpawnSingleBullet(baseAngle + angleOffset, speedMultiplier); // Tia nửa phải
            }
        }
    }

    private void SpawnSingleBullet(float finalAngle, float speedMultiplier)
    {
        Quaternion rotation = Quaternion.Euler(0f, 0f, finalAngle);
        GameObject proj = Instantiate(projectilePrefab, transform.position, rotation);

        // Tính chí mạng độc lập cho từng viên đạn trong chùm
        int finalDamage = CalculateDamageWithCrit(out int critTier);

        Bullet bulletScript = proj.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.Initialize(finalDamage, critTier, speedMultiplier);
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
        Debug.Log($"[ClickAttack] ATK +{percentBonus}% (Total: +{totalDamageBonusPercent}%) -> {currentAttackDamage}");
    }

    public void ApplyAttackSpeedUpgrade(float percentBonus)
    {
        totalAttackSpeedBonusPercent += percentBonus;
        currentAttackCooldown = attackCooldown / (1f + totalAttackSpeedBonusPercent / 100f);
        Debug.Log($"[ClickAttack] Attack Speed +{percentBonus}% (Total: +{totalAttackSpeedBonusPercent}%) -> Cooldown: {currentAttackCooldown:F3}s");
    }

    public void ApplyProjectileCountUpgrade(float amount)
    {
        bonusProjectileCount += Mathf.RoundToInt(amount);
        currentProjectileCount = Mathf.Max(1, baseProjectileCount + bonusProjectileCount);
        Debug.Log($"[ClickAttack] Projectile Count +{Mathf.RoundToInt(amount)} -> Current: {currentProjectileCount}");
    }

    public void ApplyCritRateUpgrade(float flatPercentBonus)
    {
        totalCritRateBonus += flatPercentBonus;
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
