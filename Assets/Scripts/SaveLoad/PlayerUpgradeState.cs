using System.Collections.Generic;
using UnityEngine;

public class PlayerUpgradeState : MonoBehaviour
{
    [SerializeField] private List<UpgradeData> upgradeCatalog = new List<UpgradeData>();

    private readonly List<UpgradeSaveData> acquiredList = new List<UpgradeSaveData>();

    // Được gọi từ UpgradeManager.ApplyUpgrade khi người chơi chọn nâng cấp
    public void RecordUpgradeForSave(UpgradeData data, UpgradeRarity rarity)
    {
        if (data == null) return;

        foreach (var item in acquiredList)
        {
            if (item.upgradeID == data.UpgradeID && item.rarity == (int)rarity)
            {
                item.count += 1;
                return;
            }
        }

        acquiredList.Add(new UpgradeSaveData
        {
            upgradeID = data.UpgradeID,
            rarity = (int)rarity,
            count = 1
        });
    }

    // Xuất dữ liệu ra SaveData khi bấm Save
    public UpgradeSaveData[] ExportUpgrades()
    {
        return acquiredList.ToArray();
    }

    // Khôi phục lại nâng cấp khi Load Game
    public void ImportUpgrades(UpgradeSaveData[] savedUpgrades)
    {
        acquiredList.Clear();

        if (ActiveUpgradesHUD.Instance != null)
        {
            ActiveUpgradesHUD.Instance.ClearHUD();
        }

        if (savedUpgrades == null || savedUpgrades.Length == 0 || UpgradeManager.Instance == null)
            return;

        foreach (var saved in savedUpgrades)
        {
            if (saved == null || string.IsNullOrEmpty(saved.upgradeID)) continue;

            UpgradeData data = FindUpgradeById(saved.upgradeID);
            if (data == null) continue;

            UpgradeRarity rarity = (UpgradeRarity)Mathf.Clamp(saved.rarity, 0, 4);
            int repeatCount = Mathf.Max(1, saved.count);

            UpgradeOffer offer = new UpgradeOffer
            {
                upgradeData = data,
                rarity = rarity
            };

            for (int i = 0; i < repeatCount; i++)
            {
                UpgradeManager.Instance.ApplyUpgrade(offer);
            }
        }
    }

    private UpgradeData FindUpgradeById(string id)
    {
        foreach (var upg in upgradeCatalog)
        {
            if (upg != null && upg.UpgradeID == id)
            {
                return upg;
            }
        }
        return null;
    }
}