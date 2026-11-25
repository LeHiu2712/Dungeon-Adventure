using System.Collections.Generic;
using UnityEngine;

public class PlayerUpgradeState : MonoBehaviour
{
    [Header("Danh mục nâng cấp vĩnh viễn (Optional cho Shop)")]
    [SerializeField] private List<UpgradeData> permanentUpgradeCatalog = new List<UpgradeData>();

    private readonly List<UpgradeSaveData> unlockedPermanentList = new List<UpgradeSaveData>();
    private PermanentStatSaveData currentPermanentStats = new PermanentStatSaveData();

    public PermanentStatSaveData PermanentStats => currentPermanentStats;

    /// <summary>
    /// Nạp dữ liệu nâng cấp vĩnh viễn từ SaveData vào PlayerStats khi bắt đầu Run
    /// </summary>
    public void ApplySavedDataToPlayer(SaveData data, PlayerStats stats)
    {
        unlockedPermanentList.Clear();

        if (data != null)
        {
            if (data.unlockedPermanentUpgrades != null)
            {
                unlockedPermanentList.AddRange(data.unlockedPermanentUpgrades);
            }

            currentPermanentStats = data.permanentStats ?? new PermanentStatSaveData();
        }
        else
        {
            currentPermanentStats = new PermanentStatSaveData();
        }

        if (stats != null)
        {
            stats.ApplyPermanentUpgrades(
                healthPct: currentPermanentStats.healthPercent,
                moveSpeedPct: currentPermanentStats.moveSpeedPercent,
                pickupRangePct: currentPermanentStats.pickupRangePercent,
                expGainPct: currentPermanentStats.expGainPercent,
                damagePct: currentPermanentStats.damagePercent,
                attackSpeedPct: currentPermanentStats.attackSpeedPercent,
                critRateFlat: currentPermanentStats.critRateFlat,
                critDamagePct: currentPermanentStats.critDamagePercent,
                projectileFlat: currentPermanentStats.projectileCountFlat,
                areaRangePct: currentPermanentStats.areaRangePercent
            );

            stats.ResetInRunUpgrades();
        }

        if (ActiveUpgradesHUD.Instance != null)
        {
            ActiveUpgradesHUD.Instance.ClearHUD();
        }
    }

    /// <summary>
    /// Ghi nhận khi người chơi mua hoặc mở khóa một nâng cấp vĩnh viễn ngoài sảnh
    /// </summary>
    public void RecordPermanentUpgrade(string upgradeID, int newLevel = 1)
    {
        if (string.IsNullOrEmpty(upgradeID)) return;

        foreach (var item in unlockedPermanentList)
        {
            if (item.upgradeID == upgradeID)
            {
                item.level = Mathf.Max(item.level, newLevel);
                return;
            }
        }

        unlockedPermanentList.Add(new UpgradeSaveData
        {
            upgradeID = upgradeID,
            level = Mathf.Max(1, newLevel)
        });
    }

    public UpgradeSaveData[] ExportPermanentUpgrades()
    {
        return unlockedPermanentList.ToArray();
    }
}
