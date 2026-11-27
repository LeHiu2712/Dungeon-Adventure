using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum PermanentStatType
{
    MaxHealthPercent,
    MoveSpeedPercent,
    PickupRangePercent,
    ExpGainPercent,
    DamagePercent,
    AttackSpeedPercent,
    CritRateFlat,
    CritDamagePercent,
    ProjectileCountFlat,
    AreaRangePercent
}

[Serializable]
public class PermanentShopItemConfig
{
    public string upgradeID;
    public string displayName;
    public PermanentStatType statType;
    public float valuePerLevel = 10f; // VD: +10% máu hoặc +1 projectile
    public int baseCost = 50;
    public float costMultiplier = 1.5f;
    public int maxLevel = 5;

    [Header("UI Row References")]
    public Button buyButton;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI costText;
}

public class PermanentUpgradeShopUI : MonoBehaviour
{
    [Header("System References")]
    [SerializeField] private SaveSystem saveSystem;
    [SerializeField] private PlayerUpgradeState playerUpgradeState;
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private PlayerHealth playerHealth;

    [Header("Header UI")]
    [Tooltip("Kéo GoldText của GoldHUD chính (bên dưới thanh máu) vào đây để tự cập nhật vàng ngay khi mua.")]
    [SerializeField] private TextMeshProUGUI goldDisplayText;
    [SerializeField] private Button closeButton;

    [Header("Pause Blocking")]
    [SerializeField] private GameObject pausePanel;

    [Header("Upgrade Items")]
    [SerializeField] private List<PermanentShopItemConfig> items = new List<PermanentShopItemConfig>();

    private SaveData currentSaveData;
    private StatueShopInteractable shopInteractable;

    private void Awake()
    {
        ResolveReferences();

        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(() =>
            {
                if (shopInteractable != null)
                    shopInteractable.CloseShop();
                else
                    gameObject.SetActive(false);
            });
        }

        for (int i = 0; i < items.Count; i++)
        {
            int index = i;
            if (items[index].buyButton != null)
            {
                items[index].buyButton.onClick.RemoveAllListeners();
                items[index].buyButton.onClick.AddListener(() => BuyUpgrade(index));
            }
        }
    }

    private void ResolveReferences()
    {
        // Luôn ưu tiên Singleton SaveSystem đang sống (DontDestroyOnLoad) để không trỏ nhầm vào object bị hủy
        if (SaveSystem.Instance != null)
            saveSystem = SaveSystem.Instance;
        else if (saveSystem == null)
            saveSystem = FindFirstObjectByType<SaveSystem>();

        if (playerUpgradeState == null) playerUpgradeState = FindFirstObjectByType<PlayerUpgradeState>();
        if (playerStats == null) playerStats = FindFirstObjectByType<PlayerStats>();
        if (playerHealth == null) playerHealth = FindFirstObjectByType<PlayerHealth>();
        if (shopInteractable == null) shopInteractable = FindFirstObjectByType<StatueShopInteractable>();
    }

    private void OnEnable()
    {
        RefreshUI();
    }

    public void RefreshUI()
    {
        ResolveReferences();
        EnsureSaveDataLoaded(forceReload: true);

        if (playerUpgradeState != null && playerStats != null)
        {
            playerUpgradeState.ApplySavedDataToPlayer(currentSaveData, playerStats);
        }

        if (goldDisplayText != null)
            goldDisplayText.text = $"{currentSaveData.gold:N0}";

        foreach (var item in items)
        {
            if (item == null) continue;

            int currentLv = GetItemLevel(item.upgradeID);
            bool isMax = currentLv >= item.maxLevel;
            int cost = GetItemCost(item, currentLv);

            if (item.titleText != null)
            {
                string unit = (item.statType == PermanentStatType.ProjectileCountFlat) ? "" : "%";
                float totalBonus = currentLv * item.valuePerLevel;

                item.titleText.text = isMax
                    ? $"{item.displayName} <color=#4CFF4C>(+{totalBonus:0.#}{unit})</color>"
                    : $"{item.displayName} <color=#FFD700>(+{item.valuePerLevel:0.#}{unit}/Lv)</color>";
            }

            if (item.levelText != null)
                item.levelText.text = isMax ? $"Lv.{currentLv} (MAX)" : $"Lv.{currentLv}/{item.maxLevel}";

            if (item.costText != null)
                item.costText.text = isMax ? "MAX" : $"{cost:N0} Gold";

            if (item.buyButton != null)
                item.buyButton.interactable = !isMax && currentSaveData.gold >= cost;
        }
    }

    public void BuyUpgrade(int index)
    {
        if (IsPauseOpen()) return;
        if (index < 0 || index >= items.Count) return;

        ResolveReferences();
        EnsureSaveDataLoaded();

        PermanentShopItemConfig item = items[index];
        if (item == null || item.maxLevel <= 0) return;

        int currentLv = GetItemLevel(item.upgradeID);
        if (currentLv >= item.maxLevel) return;

        int cost = GetItemCost(item, currentLv);
        if (currentSaveData.gold < cost) return;

        int nextLv = Mathf.Min(currentLv + 1, item.maxLevel);
        currentSaveData.gold -= cost;

        if (currentSaveData.permanentStats == null)
            currentSaveData.permanentStats = new PermanentStatSaveData();

        ApplyStatToPermanentData(currentSaveData.permanentStats, item.statType, item.valuePerLevel);

        if (playerUpgradeState != null)
        {
            playerUpgradeState.RecordPermanentUpgrade(item.upgradeID, nextLv);
            currentSaveData.unlockedPermanentUpgrades = playerUpgradeState.ExportPermanentUpgrades();
            playerUpgradeState.ApplySavedDataToPlayer(currentSaveData, playerStats);
            currentSaveData.permanentStats = playerUpgradeState.PermanentStats;
        }
        else if (playerStats != null)
        {
            ApplyToPlayerStatsDirect(currentSaveData.permanentStats);
        }

        // Đồng bộ lại thanh máu ngay lập tức nếu vừa nâng cấp Max Health
        if (item.statType == PermanentStatType.MaxHealthPercent && playerHealth != null)
        {
            playerHealth.SyncFullHealthWithStats();
        }

        if (saveSystem != null)
        {
            saveSystem.SaveGame(currentSaveData);
        }

        RefreshUI();
    }

    private void EnsureSaveDataLoaded(bool forceReload = false)
    {
        if (forceReload || currentSaveData == null)
        {
            currentSaveData = saveSystem != null ? saveSystem.LoadGame() : null;
            if (currentSaveData == null)
            {
                currentSaveData = new SaveData
                {
                    playerName = $"Adventurer {SaveSystem.ActiveSlotIndex + 1}"
                };
            }
            if (currentSaveData.permanentStats == null)
                currentSaveData.permanentStats = new PermanentStatSaveData();
        }
    }

    private int GetItemLevel(string upgradeID)
    {
        if (string.IsNullOrEmpty(upgradeID) || currentSaveData?.unlockedPermanentUpgrades == null)
            return 0;

        foreach (var saved in currentSaveData.unlockedPermanentUpgrades)
        {
            if (saved.upgradeID == upgradeID)
                return saved.level;
        }
        return 0;
    }

    private int GetItemCost(PermanentShopItemConfig item, int currentLevel)
    {
        return Mathf.RoundToInt(item.baseCost * Mathf.Pow(item.costMultiplier, currentLevel));
    }

    private void ApplyStatToPermanentData(PermanentStatSaveData perm, PermanentStatType type, float amount)
    {
        switch (type)
        {
            case PermanentStatType.MaxHealthPercent:
                perm.healthPercent += amount;
                break;
            case PermanentStatType.MoveSpeedPercent:
                perm.moveSpeedPercent += amount;
                break;
            case PermanentStatType.PickupRangePercent:
                perm.pickupRangePercent += amount;
                break;
            case PermanentStatType.ExpGainPercent:
                perm.expGainPercent += amount;
                break;
            case PermanentStatType.DamagePercent:
                perm.damagePercent += amount;
                break;
            case PermanentStatType.AttackSpeedPercent:
                perm.attackSpeedPercent += amount;
                break;
            case PermanentStatType.CritRateFlat:
                perm.critRateFlat += amount;
                break;
            case PermanentStatType.CritDamagePercent:
                perm.critDamagePercent += amount;
                break;
            case PermanentStatType.ProjectileCountFlat:
                perm.projectileCountFlat += Mathf.RoundToInt(amount);
                break;
            case PermanentStatType.AreaRangePercent:
                perm.areaRangePercent += amount;
                break;
        }
    }

    private void ApplyToPlayerStatsDirect(PermanentStatSaveData perm)
    {
        playerStats.ApplyPermanentUpgrades(
            healthPct: perm.healthPercent,
            moveSpeedPct: perm.moveSpeedPercent,
            pickupRangePct: perm.pickupRangePercent,
            expGainPct: perm.expGainPercent,
            damagePct: perm.damagePercent,
            attackSpeedPct: perm.attackSpeedPercent,
            critRateFlat: perm.critRateFlat,
            critDamagePct: perm.critDamagePercent,
            projectileFlat: perm.projectileCountFlat,
            areaRangePct: perm.areaRangePercent
        );
    }

    private bool IsPauseOpen()
    {
        if (pausePanel != null && pausePanel.activeInHierarchy) return true;
        if (shopInteractable != null && shopInteractable.IsPauseOpen()) return true;
        if (GameManager.Instance != null && GameManager.Instance.IsPaused) return true;
        return false;
    }
}
