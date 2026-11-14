using System.Collections.Generic;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance;

    [Header("Danh sách tất cả các nâng cấp trong game")]
    [SerializeField] private List<UpgradeData> allUpgrades;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Hàm lấy ra 3 nâng cấp ngẫu nhiên (không trùng nhau) cho người chơi chọn
    public List<UpgradeData> GetRandomUpgrades(int count = 3)
    {
        List<UpgradeData> availableList = new List<UpgradeData>(allUpgrades);
        List<UpgradeData> selectedList = new List<UpgradeData>();

        for (int i = 0; i < count && availableList.Count > 0; i++)
        {
            int randomIndex = Random.Range(0, availableList.Count);
            selectedList.Add(availableList[randomIndex]);
            availableList.RemoveAt(randomIndex); // Loại bỏ để không bị trùng lặp trong một lần chọn
        }

        return selectedList;
    }

    // Hàm áp dụng nâng cấp khi người chơi bấm chọn một thẻ
    public void ApplyUpgrade(UpgradeData upgrade)
    {
        Debug.Log("Đã chọn nâng cấp: " + upgrade.UpgradeName);

        // TODO: Gọi đến PlayerStats để cộng chỉ số tương ứng ở đây
        // Ví dụ: PlayerStats.Instance.ApplyModifier(upgrade);

        // Đóng panel nâng cấp và cho game chạy tiếp
        Time.timeScale = 1f;
    }
}
