using System.Collections.Generic;
using UnityEngine;

public class PlayerUpgradeState : MonoBehaviour
{
    [SerializeField] private List<UpgradeData> upgradeCatalog = new List<UpgradeData>();

    // Lưu các lần đã nhận để xuất ra JSON khi Save
    private readonly List<UpgradeSaveData> acquiredList = new List<UpgradeSaveData>();

    // Gọi hàm này mỗi khi Player chọn 1 nâng cấp trong game
    public void AddUpgrade(UpgradeData data, UpgradeRarity rarity)
    {
        if (data == null) return;

        // Tìm xem đã từng có cùng upgradeID và rarity chưa để gộp count
        foreach (var item in acquiredList)
        {
            if (item.upgradeID == data.UpgradeID && item.rarity == (int)rarity)
            {
                item.count += 1;
                ApplyUpgradeToPlayer(data, rarity);
                return;
            }
        }

        acquiredList.Add(new UpgradeSaveData
        {
            upgradeID = data.UpgradeID,
            rarity = (int)rarity,
            count = 1
        });

        ApplyUpgradeToPlayer(data, rarity);
    }

    // 1. Hàm LẤY dữ liệu để đưa vào SaveData
    public UpgradeSaveData[] ExportUpgrades()
    {
        return acquiredList.ToArray();
    }

    // 2. Hàm ĐẶT lại dữ liệu khi LoadGame
    public void ImportUpgrades(UpgradeSaveData[] savedUpgrades)
    {
        // Xóa dữ liệu cũ trước khi nạp state đã lưu để tránh trùng lặp
        acquiredList.Clear();

        // Nếu có UI hiển thị nâng cấp đã nhận, hãy xóa các slot cũ trên UI trước khi tạo lại

        if (savedUpgrades == null || savedUpgrades.Length == 0) return;

        foreach (var saved in savedUpgrades)
        {
            if (saved == null || string.IsNullOrEmpty(saved.upgradeID)) continue;

            UpgradeData data = FindUpgradeById(saved.upgradeID);
            if (data == null) continue;

            UpgradeRarity rarity = (UpgradeRarity)Mathf.Clamp(saved.rarity, 0, 4);
            int repeatCount = Mathf.Max(1, saved.count);

            acquiredList.Add(new UpgradeSaveData
            {
                upgradeID = data.UpgradeID,
                rarity = (int)rarity,
                count = repeatCount
            });

            for (int i = 0; i < repeatCount; i++)
            {
                ApplyUpgradeToPlayer(data, rarity);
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

    private void ApplyUpgradeToPlayer(UpgradeData data, UpgradeRarity rarity)
    {
        float modifierValue = data.GetValueForRarity(rarity);

        // Áp dụng chỉ số theo upgradeID (VD: UGAR1, UGAS1, UGCD1, UGCR1, UGXP1, UGMH1, UGMS1)
        // Ví dụ:
        // switch (data.UpgradeID)
        // {
        //     case "UGMH1": playerHealth.IncreaseMaxHealthByPercent(modifierValue); break;
        //     case "UGAR1": playerCombat.IncreaseDamageByPercent(modifierValue); break;
        // }
    }
}