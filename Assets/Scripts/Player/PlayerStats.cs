using System;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("1. Survival (Default Stats)")]
    [SerializeField] private int defaultMaxHealth = 100;
    [Tooltip("Hệ số hiệu quả hồi máu mặc định (1.0 = 100%).")]
    [SerializeField] private float defaultHealingMultiplier = 1f;

    [Header("2. Mobility & Utility (Default Stats)")]
    [SerializeField] private float defaultMoveSpeed = 5f;
    [SerializeField] private float defaultPickupRange = 1f;
    [SerializeField] private float defaultExpMultiplier = 1f;

    [Header("3. Shared Combat & Crit (Default Stats)")]
    [SerializeField] private float defaultCritRate = 5f;
    [SerializeField] private float defaultCritDamage = 150f;
    [SerializeField] private int defaultProjectileCount = 1;

    [Header("4. Click Attack - Directional (Default Stats)")]
    [SerializeField] private int defaultClickDamage = 15;
    [SerializeField] private float defaultClickCooldown = 0.5f;

    [Header("5. Area Attack - AOE / Orbit (Default Stats)")]
    [SerializeField] private bool startWithAreaAttackUnlocked = false;
    [SerializeField] private int defaultAreaDamage = 10;
    [SerializeField] private float defaultAreaInterval = 1.5f;
    [SerializeField] private float defaultAreaRange = 3f;

    // --- TẦNG 2: BASE STATS (Default + Permanent Upgrades) ---
    private int baseMaxHealth;
    private float baseHealingMultiplier;
    private float baseMoveSpeed;
    private float basePickupRange;
    private float baseExpMultiplier;
    private float baseCritRate;
    private float baseCritDamage;
    private int baseProjectileCount;

    private int baseClickDamage;
    private float baseClickCooldown;

    private int baseAreaDamage;
    private float baseAreaInterval;
    private float baseAreaRange;

    // --- TẦNG 3: CURRENT STATS (Base + In-Run Upgrades) ---
    public int CurrentMaxHealth { get; private set; }
    public float CurrentHealingMultiplier { get; private set; }
    public float CurrentMoveSpeed { get; private set; }
    public float CurrentPickupRange { get; private set; }
    public float CurrentExpMultiplier { get; private set; }
    public float CurrentCritRate { get; private set; }
    public float CurrentCritDamage { get; private set; }
    public int CurrentProjectileCount { get; private set; }

    public int CurrentClickDamage { get; private set; }
    public float CurrentClickCooldown { get; private set; }

    public bool IsAreaAttackUnlocked { get; private set; }
    public int CurrentAreaDamage { get; private set; }
    public float CurrentAreaInterval { get; private set; }
    public float CurrentAreaRange { get; private set; }

    // --- LƯU TRỮ % / GIÁ TRỊ CỘNG DỒN VĨNH VIỄN (PERMANENT) ---
    private float permHealthPercent;
    private float permHealingPercent;
    private float permMoveSpeedPercent;
    private float permPickupRangePercent;
    private float permExpGainPercent;
    private float permDamagePercent;
    private float permAttackSpeedPercent;
    private float permCritRateFlat;
    private float permCritDamagePercent;
    private int permProjectileCountFlat;
    private float permAreaRangePercent;

    // --- LƯU TRỮ % / GIÁ TRỊ CỘNG DỒN TRONG TRẬN (IN-RUN) ---
    private float inRunHealthPercent;
    private float inRunHealingPercent;
    private float inRunMoveSpeedPercent;
    private float inRunPickupRangePercent;
    private float inRunExpGainPercent;
    private float inRunDamagePercent;
    private float inRunAttackSpeedPercent;
    private float inRunCritRateFlat;
    private float inRunCritDamagePercent;
    private int inRunProjectileCountFlat;
    private float inRunAreaRangePercent;

    // public float TotalAttackSpeedBonusPercent => inRunAttackSpeedPercent;
    public float TotalAttackSpeedBonusPercent => permAttackSpeedPercent + inRunAttackSpeedPercent;

    public event Action<int, int> OnMaxHealthChanged;
    public event Action<bool> OnAreaAttackUnlockChanged;

    private void Awake()
    {
        IsAreaAttackUnlocked = startWithAreaAttackUnlocked;
        RecalculateBaseStats();
        RecalculateCurrentStats();
    }

    // =========================================================================
    // 1. NẠP NÂNG CẤP VĨNH VIỄN
    // =========================================================================
    public void ApplyPermanentUpgrades(
        float healthPct = 0f,
        float moveSpeedPct = 0f,
        float pickupRangePct = 0f,
        float expGainPct = 0f,
        float damagePct = 0f,
        float attackSpeedPct = 0f,
        float critRateFlat = 0f,
        float critDamagePct = 0f,
        int projectileFlat = 0,
        float areaRangePct = 0f,
        float healingPct = 0f)
    {
        permHealthPercent = healthPct;
        permHealingPercent = healingPct;
        permMoveSpeedPercent = moveSpeedPct;
        permPickupRangePercent = pickupRangePct;
        permExpGainPercent = expGainPct;
        permDamagePercent = damagePct;
        permAttackSpeedPercent = attackSpeedPct;
        permCritRateFlat = critRateFlat;
        permCritDamagePercent = critDamagePct;
        permProjectileCountFlat = projectileFlat;
        permAreaRangePercent = areaRangePct;

        RecalculateBaseStats();
        RecalculateCurrentStats();
    }

    public void ResetInRunUpgrades()
    {
        inRunHealthPercent = 0f;
        inRunHealingPercent = 0f;
        inRunMoveSpeedPercent = 0f;
        inRunPickupRangePercent = 0f;
        inRunExpGainPercent = 0f;
        inRunDamagePercent = 0f;
        inRunAttackSpeedPercent = 0f;
        inRunCritRateFlat = 0f;
        inRunCritDamagePercent = 0f;
        inRunProjectileCountFlat = 0;
        inRunAreaRangePercent = 0f;

        IsAreaAttackUnlocked = startWithAreaAttackUnlocked;
        OnAreaAttackUnlockChanged?.Invoke(IsAreaAttackUnlocked);

        RecalculateCurrentStats();
    }

    // =========================================================================
    // 2. TÍNH TOÁN LẠI BASE VÀ CURRENT STATS
    // =========================================================================
    private float GetAttackSpeedMultiplier(float attackSpeedBonusPercent)
    {
        return Mathf.Max(0.1f, 1f + attackSpeedBonusPercent / 100f);
    }

    private void RecalculateBaseStats()
    {
        baseMaxHealth = Mathf.RoundToInt(defaultMaxHealth * (1f + permHealthPercent / 100f));
        baseHealingMultiplier = Mathf.Max(0f, defaultHealingMultiplier * (1f + permHealingPercent / 100f));
        baseMoveSpeed = defaultMoveSpeed * (1f + permMoveSpeedPercent / 100f);
        basePickupRange = defaultPickupRange * (1f + permPickupRangePercent / 100f);
        baseExpMultiplier = defaultExpMultiplier * (1f + permExpGainPercent / 100f);

        baseCritRate = Mathf.Max(0f, defaultCritRate + permCritRateFlat);
        baseCritDamage = defaultCritDamage + permCritDamagePercent;
        baseProjectileCount = Mathf.Max(1, defaultProjectileCount + permProjectileCountFlat);

        float permAtkSpeedMult = GetAttackSpeedMultiplier(permAttackSpeedPercent);

        baseClickDamage = Mathf.RoundToInt(defaultClickDamage * (1f + permDamagePercent / 100f));
        baseClickCooldown = defaultClickCooldown / permAtkSpeedMult;

        baseAreaDamage = Mathf.RoundToInt(defaultAreaDamage * (1f + permDamagePercent / 100f));
        baseAreaInterval = defaultAreaInterval / permAtkSpeedMult;
        baseAreaRange = defaultAreaRange * (1f + permAreaRangePercent / 100f);
    }

    private void RecalculateCurrentStats()
    {
        int oldMaxHealth = CurrentMaxHealth;

        CurrentMaxHealth = Mathf.RoundToInt(baseMaxHealth * (1f + inRunHealthPercent / 100f));
        CurrentHealingMultiplier = Mathf.Max(0f, baseHealingMultiplier * (1f + inRunHealingPercent / 100f));
        CurrentMoveSpeed = baseMoveSpeed * (1f + inRunMoveSpeedPercent / 100f);
        CurrentPickupRange = basePickupRange * (1f + inRunPickupRangePercent / 100f);
        CurrentExpMultiplier = baseExpMultiplier * (1f + inRunExpGainPercent / 100f);

        CurrentCritRate = Mathf.Max(0f, baseCritRate + inRunCritRateFlat);
        CurrentCritDamage = baseCritDamage + inRunCritDamagePercent;
        CurrentProjectileCount = Mathf.Max(1, baseProjectileCount + inRunProjectileCountFlat);

        float inRunAtkSpeedMult = GetAttackSpeedMultiplier(inRunAttackSpeedPercent);

        CurrentClickDamage = Mathf.RoundToInt(baseClickDamage * (1f + inRunDamagePercent / 100f));
        CurrentClickCooldown = baseClickCooldown / inRunAtkSpeedMult;

        CurrentAreaDamage = Mathf.RoundToInt(baseAreaDamage * (1f + inRunDamagePercent / 100f));
        CurrentAreaInterval = baseAreaInterval / inRunAtkSpeedMult;
        CurrentAreaRange = baseAreaRange * (1f + inRunAreaRangePercent / 100f);

        if (oldMaxHealth > 0 && CurrentMaxHealth != oldMaxHealth)
        {
            OnMaxHealthChanged?.Invoke(oldMaxHealth, CurrentMaxHealth);
        }
    }

    // =========================================================================
    // 3. CÁC HÀM NHẬN NÂNG CẤP TRONG TRẬN
    // =========================================================================
    public void AddInRunMaxHealthPercent(float percentBonus)
    {
        inRunHealthPercent += percentBonus;
        RecalculateCurrentStats();
    }

    public void AddInRunHealingPercent(float percentBonus)
    {
        inRunHealingPercent += percentBonus;
        RecalculateCurrentStats();
    }

    public void AddInRunMoveSpeedPercent(float percentBonus)
    {
        inRunMoveSpeedPercent += percentBonus;
        RecalculateCurrentStats();
    }

    public void AddInRunPickupRangePercent(float percentBonus)
    {
        inRunPickupRangePercent += percentBonus;
        RecalculateCurrentStats();
    }

    public void AddInRunExpGainPercent(float percentBonus)
    {
        inRunExpGainPercent += percentBonus;
        RecalculateCurrentStats();
    }

    public void AddInRunDamagePercent(float percentBonus)
    {
        inRunDamagePercent += percentBonus;
        RecalculateCurrentStats();
    }

    public void AddInRunAttackSpeedPercent(float percentBonus)
    {
        inRunAttackSpeedPercent += percentBonus;
        RecalculateCurrentStats();
    }

    public void AddInRunCritRate(float flatPercentBonus)
    {
        inRunCritRateFlat += flatPercentBonus;
        RecalculateCurrentStats();
    }

    public void AddInRunCritDamagePercent(float percentBonus)
    {
        inRunCritDamagePercent += percentBonus;
        RecalculateCurrentStats();
    }

    public void AddInRunProjectileCount(int amount)
    {
        inRunProjectileCountFlat += amount;
        RecalculateCurrentStats();
    }

    public void AddInRunAreaRangePercent(float percentBonus)
    {
        inRunAreaRangePercent += percentBonus;
        RecalculateCurrentStats();
    }

    public void UnlockAreaAttack()
    {
        if (!IsAreaAttackUnlocked)
        {
            IsAreaAttackUnlocked = true;
            OnAreaAttackUnlockChanged?.Invoke(true);
            Debug.Log("<color=cyan>[PlayerStats]</color> Area Attack đã được mở khóa!");
        }
    }

    // =========================================================================
    // 4. TÍNH TOÁN SÁT THƯƠNG CHÍ MẠNG DÙNG CHUNG
    // =========================================================================
    public int CalculateClickDamageWithCrit(out int critTier)
    {
        return CalculateDamageWithCrit(CurrentClickDamage, out critTier);
    }

    public int CalculateAreaDamageWithCrit(out int critTier)
    {
        return CalculateDamageWithCrit(CurrentAreaDamage, out critTier);
    }

    private int CalculateDamageWithCrit(int rawDamage, out int critTier)
    {
        int guaranteedTiers = Mathf.FloorToInt(CurrentCritRate / 100f);
        float remainingChance = CurrentCritRate % 100f;

        int bonusTier = (UnityEngine.Random.Range(0f, 100f) < remainingChance) ? 1 : 0;
        critTier = guaranteedTiers + bonusTier;

        if (critTier <= 0)
        {
            return rawDamage;
        }

        float totalCritMultiplier = critTier * (CurrentCritDamage / 100f);
        return Mathf.RoundToInt(rawDamage * totalCritMultiplier);
    }

    // =========================================================================
    // 5. HÀM ĐỌC GHI PHỤC VỤ CHO PERSISTENT GAME MANAGER
    // =========================================================================
    public InRunStatSnapshot ExportInRunStats()
    {
        return new InRunStatSnapshot
        {
            healthPercent = inRunHealthPercent,
            healingPercent = inRunHealingPercent,
            moveSpeedPercent = inRunMoveSpeedPercent,
            pickupRangePercent = inRunPickupRangePercent,
            expGainPercent = inRunExpGainPercent,
            damagePercent = inRunDamagePercent,
            attackSpeedPercent = inRunAttackSpeedPercent,
            critRateFlat = inRunCritRateFlat,
            critDamagePercent = inRunCritDamagePercent,
            projectileCountFlat = inRunProjectileCountFlat,
            areaRangePercent = inRunAreaRangePercent,
            isAreaAttackUnlocked = IsAreaAttackUnlocked
        };
    }

    public void ImportInRunStats(InRunStatSnapshot snapshot)
    {
        if (snapshot == null) return;

        inRunHealthPercent = snapshot.healthPercent;
        inRunHealingPercent = snapshot.healingPercent;
        inRunMoveSpeedPercent = snapshot.moveSpeedPercent;
        inRunPickupRangePercent = snapshot.pickupRangePercent;
        inRunExpGainPercent = snapshot.expGainPercent;
        inRunDamagePercent = snapshot.damagePercent;
        inRunAttackSpeedPercent = snapshot.attackSpeedPercent;
        inRunCritRateFlat = snapshot.critRateFlat;
        inRunCritDamagePercent = snapshot.critDamagePercent;
        inRunProjectileCountFlat = snapshot.projectileCountFlat;
        inRunAreaRangePercent = snapshot.areaRangePercent;

        IsAreaAttackUnlocked = snapshot.isAreaAttackUnlocked || startWithAreaAttackUnlocked;
        OnAreaAttackUnlockChanged?.Invoke(IsAreaAttackUnlocked);

        // BẮT BUỘC: tính toán lại toàn bộ chỉ số Current sau khi nạp dữ liệu In-Run
        RecalculateCurrentStats();
    }


}
