using System.Collections.Generic;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance;

    [Header("Danh sách tất cả các nâng cấp trong game")]
    [SerializeField] private List<UpgradeData> allUpgrades;

    // Lưu trữ cấp độ hiện tại của từng nâng cấp trong lượt chơi (Key: UpgradeID, Value: CurrentLevel)
    private Dictionary<string, int> currentUpgradeLevels = new Dictionary<string, int>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Lấy cấp độ tiếp theo của một nâng cấp (nếu chưa có thì là 1)
    public int GetNextLevel(string upgradeID)
    {
        if (currentUpgradeLevels.ContainsKey(upgradeID))
        {
            return currentUpgradeLevels[upgradeID] + 1;
        }
        return 1;
    }

    // Lấy ra 3 nâng cấp ngẫu nhiên (chưa đạt cấp tối đa 5)
    public List<UpgradeData> GetRandomUpgrades(int count = 3)
    {
        List<UpgradeData> availableList = new List<UpgradeData>();

        foreach (var upg in allUpgrades)
        {
            int nextLvl = GetNextLevel(upg.UpgradeID);
            if (nextLvl <= 5)
            {
                availableList.Add(upg);
            }
        }

        List<UpgradeData> selectedList = new List<UpgradeData>();
        for (int i = 0; i < count && availableList.Count > 0; i++)
        {
            int randomIndex = Random.Range(0, availableList.Count);
            selectedList.Add(availableList[randomIndex]);
            availableList.RemoveAt(randomIndex);
        }

        return selectedList;
    }

    // Áp dụng nâng cấp khi người chơi bấm chọn thẻ
    public void ApplyUpgrade(UpgradeData upgrade, int newLevel)
    {
        currentUpgradeLevels[upgrade.UpgradeID] = newLevel;

        float modifier = upgrade.GetValueForLevel(newLevel);
        Debug.Log($"<color=cyan>[UPGRADE]</color> Đã chọn: {upgrade.UpgradeName} (Lv.{newLevel}) | +{modifier}%");

        switch (upgrade.UpgradeID)
        {
            case "UGMS1": // Đạp Gió (Tốc độ di chuyển)
                PlayerMovement movement = FindFirstObjectByType<PlayerMovement>();
                if (movement != null)
                {
                    movement.ApplySpeedUpgrade(modifier);
                }
                break;

            case "UGMH1": // Cường Tráng (Tăng Máu Tối Đa)
                PlayerHealth health = FindFirstObjectByType<PlayerHealth>();
                if (health != null)
                {
                    health.ApplyMaxHealthUpgrade(modifier);
                }
                break;

            case "UGAR1": // Mũi Tên Bạc (Tăng ATK cho cả ClickAttack và AreaAttack)
                PlayerClickAttack clickAttack = FindFirstObjectByType<PlayerClickAttack>();
                if (clickAttack != null)
                {
                    clickAttack.ApplyAttackUpgrade(modifier);
                }

                PlayerAreaAttack areaAttack = FindFirstObjectByType<PlayerAreaAttack>();
                if (areaAttack != null)
                {
                    areaAttack.ApplyAttackUpgrade(modifier);
                }
                break;

            default:
                Debug.LogWarning($"Chưa cấu hình xử lý cho Upgrade ID: {upgrade.UpgradeID}");
                break;
        }
    }
}
