using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class UpgradeOffer
{
    public UpgradeData upgradeData;
    public UpgradeRarity rarity;
}

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance;

    [Header("Danh sách tất cả các loại nâng cấp")]
    [SerializeField] private List<UpgradeData> allUpgrades;

    [Header("Save System Link")]
    [SerializeField] private PlayerUpgradeState playerUpgradeState;

    [Header("Tỷ lệ rơi theo Độ Hiếm (Trọng số)")]
    [SerializeField] private float commonWeight = 50f;    // Thông Thường (50%)
    [SerializeField] private float rareWeight = 25f;      // Cực Hiếm (25%)
    [SerializeField] private float epicWeight = 15f;      // Sử Thi (15%)
    [SerializeField] private float legendaryWeight = 7f;  // Thần Thoại (7%)
    [SerializeField] private float heroicWeight = 3f;     // Anh Hùng (3%)

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    /// <summary>
    /// Quay ngẫu nhiên độ hiếm dựa trên trọng số
    /// </summary>
    private UpgradeRarity RollRandomRarity()
    {
        float totalWeight = commonWeight + rareWeight + epicWeight + legendaryWeight + heroicWeight;
        float randomVal = Random.Range(0f, totalWeight);

        if (randomVal < commonWeight) return UpgradeRarity.Common;
        randomVal -= commonWeight;

        if (randomVal < rareWeight) return UpgradeRarity.Rare;
        randomVal -= rareWeight;

        if (randomVal < epicWeight) return UpgradeRarity.Epic;
        randomVal -= epicWeight;

        if (randomVal < legendaryWeight) return UpgradeRarity.Legendary;

        return UpgradeRarity.Heroic;
    }

    /// <summary>
    /// Lấy ra 3 thẻ nâng cấp ĐỘC NHẤT về loại, nhưng NGẪU NHIÊN về độ hiếm
    /// </summary>
    public List<UpgradeOffer> GetRandomUpgradeOffers(int count = 3)
    {
        List<UpgradeData> availablePool = new List<UpgradeData>(allUpgrades);
        List<UpgradeOffer> offers = new List<UpgradeOffer>();

        for (int i = 0; i < count && availablePool.Count > 0; i++)
        {
            // 1. Chọn ngẫu nhiên 1 loại nâng cấp và xóa khỏi pool để không trùng loại
            int randomIndex = Random.Range(0, availablePool.Count);
            UpgradeData chosenData = availablePool[randomIndex];
            availablePool.RemoveAt(randomIndex);

            // 2. Quay ngẫu nhiên độ hiếm cho loại nâng cấp này
            UpgradeRarity rolledRarity = RollRandomRarity();

            offers.Add(new UpgradeOffer
            {
                upgradeData = chosenData,
                rarity = rolledRarity
            });
        }

        return offers;
    }

    /// <summary>
    /// Áp dụng nâng cấp cộng dồn dựa trên loại nâng cấp và độ hiếm đã chọn
    /// </summary>
    public void ApplyUpgrade(UpgradeOffer offer)
    {
        UpgradeData upgrade = offer.upgradeData;
        float modifier = upgrade.GetValueForRarity(offer.rarity);

        // Ghi nhận nâng cấp vào PlayerUpgradeState để lưu ra JSON
        if (playerUpgradeState == null)
        {
            playerUpgradeState = FindFirstObjectByType<PlayerUpgradeState>();
        }
        if (playerUpgradeState != null)
        {
            playerUpgradeState.RecordUpgradeForSave(upgrade, offer.rarity);
        }

        // Cập nhật hiển thị lên HUD góc dưới bên trái
        if (ActiveUpgradesHUD.Instance != null)
        {
            ActiveUpgradesHUD.Instance.RecordUpgrade(upgrade, modifier);
        }

        switch (upgrade.UpgradeID)
        {
            case "UGMS1": // Windwalker (Movement Speed)
                PlayerMovement movement = FindFirstObjectByType<PlayerMovement>();
                if (movement != null) movement.ApplySpeedUpgrade(modifier);
                break;

            case "UGMH1": // Ironclad (Max HP)
                PlayerHealth health = FindFirstObjectByType<PlayerHealth>();
                if (health != null) health.ApplyMaxHealthUpgrade(modifier);
                break;

            case "UGAR1": // Lethal Force (Attack Damage)
                PlayerClickAttack clickAtk = FindFirstObjectByType<PlayerClickAttack>();
                if (clickAtk != null) clickAtk.ApplyAttackUpgrade(modifier);

                PlayerAreaAttack areaAtk = FindFirstObjectByType<PlayerAreaAttack>();
                if (areaAtk != null) areaAtk.ApplyAttackUpgrade(modifier);
                break;

            case "UGAS1": // Swift Hands (Attack Speed)
                PlayerClickAttack clickSpd = FindFirstObjectByType<PlayerClickAttack>();
                if (clickSpd != null) clickSpd.ApplyAttackSpeedUpgrade(modifier);

                PlayerAreaAttack areaSpd = FindFirstObjectByType<PlayerAreaAttack>();
                if (areaSpd != null) areaSpd.ApplyAttackSpeedUpgrade(modifier);
                break;

            case "UGCR1": // Deadly Precision (Crit Rate)
                PlayerClickAttack clickCritR = FindFirstObjectByType<PlayerClickAttack>();
                if (clickCritR != null) clickCritR.ApplyCritRateUpgrade(modifier);

                PlayerAreaAttack areaCritR = FindFirstObjectByType<PlayerAreaAttack>();
                if (areaCritR != null) areaCritR.ApplyCritRateUpgrade(modifier);
                break;

            case "UGCD1": // Brutal Impact (Crit Damage)
                PlayerClickAttack clickCritD = FindFirstObjectByType<PlayerClickAttack>();
                if (clickCritD != null) clickCritD.ApplyCritDamageUpgrade(modifier);

                PlayerAreaAttack areaCritD = FindFirstObjectByType<PlayerAreaAttack>();
                if (areaCritD != null) areaCritD.ApplyCritDamageUpgrade(modifier);
                break;

            case "UGXP1": // Scholar's Wisdom (Tăng EXP Multiplier & Pickup Range)
                PlayerExperience playerExp = FindFirstObjectByType<PlayerExperience>();
                if (playerExp != null) playerExp.ApplyExpMultiplierUpgrade(modifier);

                PlayerInteraction playerInteraction = FindFirstObjectByType<PlayerInteraction>();
                if (playerInteraction != null) playerInteraction.ApplyPickupRangeUpgrade(modifier);
                break;

            case "UGPC1": // Multishot (Projectile Count)
                PlayerClickAttack clickProj = FindFirstObjectByType<PlayerClickAttack>();
                if (clickProj != null) clickProj.ApplyProjectileCountUpgrade(modifier);
                break;


            default:
                Debug.LogWarning($"No upgrade logic configured for ID: {upgrade.UpgradeID}");
                break;
        }
    }

}
