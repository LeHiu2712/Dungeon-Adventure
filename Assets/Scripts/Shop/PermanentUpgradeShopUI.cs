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
    public float valuePerLevel = 10f;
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

    [Header("Shop Behavior")]
    [SerializeField] private bool pauseGameWhenOpen = false;
    [SerializeField] private InteractableZone linkedInteractable;

    [Header("Header UI")]
    [SerializeField] private TextMeshProUGUI goldDisplayText;
    [SerializeField] private Button closeButton;

    [Header("Upgrade Items")]
    [SerializeField] private List<PermanentShopItemConfig> items = new List<PermanentShopItemConfig>();

    private SaveData currentSaveData;
    private CrosshairController crosshairController;
    private bool isInitialized;

    private void Awake()
    {
        InitializeIfNeeded();
    }

    private void InitializeIfNeeded()
    {
        if (isInitialized) return;
        isInitialized = true;

        ResolveSystemReferences();

        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(CloseShop);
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

    private void ResolveSystemReferences()
    {
        // Luôn ưu tiên Singleton DontDestroyOnLoad để tránh trỏ vào SaveSystem cục bộ đã bị Destroy
        if (SaveSystem.Instance != null) saveSystem = SaveSystem.Instance;
        else if (saveSystem == null) saveSystem = FindFirstObjectByType<SaveSystem>();

        if (crosshairController == null) crosshairController = FindFirstObjectByType<CrosshairController>();
        if (playerUpgradeState == null) playerUpgradeState = FindFirstObjectByType<PlayerUpgradeState>();
        if (playerStats == null) playerStats = FindFirstObjectByType<PlayerStats>();
        if (playerHealth == null) playerHealth = FindFirstObjectByType<PlayerHealth>();
    }

    private void OnEnable()
    {
        InitializeIfNeeded();
        RefreshUI();
    }

    // ===================== PUBLIC API CHO INTERACTABLE ZONE =====================

    public void ToggleShop()
    {
        if (gameObject.activeSelf) CloseShop();
        else OpenShop();
    }

    public void OpenShop()
    {
        InitializeIfNeeded();
        gameObject.SetActive(true);

        if (linkedInteractable != null) linkedInteractable.SetPromptVisible(false);
        if (pauseGameWhenOpen) Time.timeScale = 0f;

        // Ẩn tâm ngắm và hiện con trỏ chuột hệ thống
        if (crosshairController != null) crosshairController.SetActiveCrosshair(false);
        Cursor.visible = true;
    }


    public void CloseShop()
    {
        if (!gameObject.activeSelf) return;

        gameObject.SetActive(false);
        if (pauseGameWhenOpen) Time.timeScale = 1f;

        // Bật lại tâm ngắm (chỉ khi không có PausePanel đang giữ Time.timeScale = 0)
        if (Time.timeScale > 0f && crosshairController != null)
        {
            crosshairController.SetActiveCrosshair(true);
        }
    }

    // ===================== SHOP LOGIC =====================

    public void RefreshUI()
{
    EnsureSaveDataLoaded(forceReload: true);

    if (playerUpgradeState != null)
    {
        playerUpgradeState.ApplySavedDataToPlayer(currentSaveData, playerStats);
    }

    if (goldDisplayText != null)
        goldDisplayText.text = $" Gold: {currentSaveData.gold:N0}";

    foreach (var item in items)
    {
        int currentLv = GetItemLevel(item.upgradeID);
        bool isMax = currentLv >= item.maxLevel;
        int cost = GetItemCost(item, currentLv);

        if (item.titleText != null)
            item.titleText.text = item.displayName;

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
        if (index < 0 || index >= items.Count) return;
        EnsureSaveDataLoaded();

        PermanentShopItemConfig item = items[index];
        int currentLv = GetItemLevel(item.upgradeID);
        if (currentLv >= item.maxLevel) return;

        int cost = GetItemCost(item, currentLv);
        if (currentSaveData.gold < cost) return;

        int nextLv = currentLv + 1;
        currentSaveData.gold -= cost;

        // 1. Cộng vào PermanentStatSaveData
        ApplyStatToPermanentData(currentSaveData.permanentStats, item.statType, item.valuePerLevel);

        // 2. Đồng bộ PlayerUpgradeState & PlayerStats
        if (playerUpgradeState != null)
        {
            playerUpgradeState.RecordPermanentUpgrade(item.upgradeID, nextLv);
            playerUpgradeState.ApplySavedDataToPlayer(currentSaveData, playerStats);
            currentSaveData.permanentStats = playerUpgradeState.PermanentStats;
            currentSaveData.unlockedPermanentUpgrades = playerUpgradeState.ExportPermanentUpgrades();
        }
        else if (playerStats != null)
        {
            ApplyToPlayerStatsDirect(currentSaveData.permanentStats);
        }

        // 3. Đồng bộ ngay thanh máu (khi mua Max Health)
        if (playerHealth != null)
        {
            playerHealth.SyncFullHealthWithStats();
        }

        // 4. Lưu xuống đúng Slot đang active (Local + MySQL)
        if (saveSystem != null)
            saveSystem.SaveGame(currentSaveData);

        if (GoldHUD.Instance != null)
            GoldHUD.Instance.RefreshFromSave();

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
            case PermanentStatType.MaxHealthPercent: perm.healthPercent += amount; break;
            case PermanentStatType.MoveSpeedPercent: perm.moveSpeedPercent += amount; break;
            case PermanentStatType.PickupRangePercent: perm.pickupRangePercent += amount; break;
            case PermanentStatType.ExpGainPercent: perm.expGainPercent += amount; break;
            case PermanentStatType.DamagePercent: perm.damagePercent += amount; break;
            case PermanentStatType.AttackSpeedPercent: perm.attackSpeedPercent += amount; break;
            case PermanentStatType.CritRateFlat: perm.critRateFlat += amount; break;
            case PermanentStatType.CritDamagePercent: perm.critDamagePercent += amount; break;
            case PermanentStatType.ProjectileCountFlat: perm.projectileCountFlat += Mathf.RoundToInt(amount); break;
            case PermanentStatType.AreaRangePercent: perm.areaRangePercent += amount; break;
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
}
