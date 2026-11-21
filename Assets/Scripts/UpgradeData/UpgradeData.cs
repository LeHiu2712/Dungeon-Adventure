using UnityEngine;
using System.Collections.Generic;

public enum UpgradeRarity
{
    Common = 0,
    Rare = 1,
    Epic = 2,
    Legendary = 3,
    Heroic = 4
}

[System.Serializable]
public class UpgradeRarityTier
{
    [Tooltip("Độ hiếm của bậc nâng cấp này.")]
    public UpgradeRarity rarity;

    [Tooltip("Icon riêng cho độ hiếm này.")]
    public Sprite rarityIcon;

    [Tooltip("Giá trị % cộng dồn (VD: 10, 20, 30...).")]
    public float modifierValue;
}

[CreateAssetMenu(fileName = "NewUpgradeData", menuName = "Dungeon Adventure/Upgrade Data")]
public class UpgradeData : ScriptableObject
{
    [Header("General Info")]
    [SerializeField] private string upgradeID;
    [SerializeField] private string upgradeName;

    [Tooltip("Mẫu mô tả dùng chung cho cả 5 độ hiếm. Dùng {value} để tự động chèn chỉ số Modifier Value.")]
    [TextArea]
    [SerializeField] private string descriptionTemplate = "Increases Base Stat by {value}%.";

    [Header("Rarities Configuration (5 Độ Hiếm)")]
    [SerializeField] private List<UpgradeRarityTier> rarityTiers = new List<UpgradeRarityTier>();

    public string UpgradeID => upgradeID;
    public string UpgradeName => upgradeName;
    public List<UpgradeRarityTier> RarityTiers => rarityTiers;

    public UpgradeRarityTier GetTierData(UpgradeRarity targetRarity)
    {
        foreach (var tier in rarityTiers)
        {
            if (tier.rarity == targetRarity)
            {
                return tier;
            }
        }
        return rarityTiers.Count > 0 ? rarityTiers[0] : null;
    }

    public float GetValueForRarity(UpgradeRarity targetRarity)
    {
        var tier = GetTierData(targetRarity);
        return tier != null ? tier.modifierValue : 0f;
    }

    public Sprite GetIconForRarity(UpgradeRarity targetRarity)
    {
        var tier = GetTierData(targetRarity);
        return tier != null ? tier.rarityIcon : null;
    }

    /// <summary>
    /// Tự động thay thế {value} trong Description Template bằng Modifier Value của độ hiếm tương ứng
    /// </summary>
    public string GetFormattedDescription(UpgradeRarity targetRarity)
    {
        if (string.IsNullOrEmpty(descriptionTemplate)) return "";

        float val = GetValueForRarity(targetRarity);
        return descriptionTemplate.Replace("{value}", val.ToString());
    }
}
