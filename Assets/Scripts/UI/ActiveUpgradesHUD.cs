using System.Collections.Generic;
using UnityEngine;

public class ActiveUpgradesHUD : MonoBehaviour
{
    public static ActiveUpgradesHUD Instance;

    [Header("Prefab & Container")]
    [SerializeField] private UpgradeHudSlot slotPrefab;
    [SerializeField] private Transform gridContainer;

    // Lưu trữ các ô đã tạo theo UpgradeID để cộng dồn chỉ số
    private Dictionary<string, UpgradeHudSlot> activeSlots = new Dictionary<string, UpgradeHudSlot>();
    private Dictionary<string, float> accumulatedModifiers = new Dictionary<string, float>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (gridContainer == null) gridContainer = transform;
    }

    /// <summary>
    /// Ghi nhận nâng cấp vừa chọn và cập nhật lên HUD góc trái
    /// </summary>
    public void RecordUpgrade(UpgradeData upgradeData, float addedPercent)
    {
        if (upgradeData == null || slotPrefab == null) return;

        string id = upgradeData.UpgradeID;

        if (activeSlots.ContainsKey(id))
        {
            // Đã có loại nâng cấp này -> Cộng dồn phần trăm và cập nhật text
            accumulatedModifiers[id] += addedPercent;
            activeSlots[id].UpdateModifier(accumulatedModifiers[id]);
        }
        else
        {
            // Chưa có -> Tạo ô mới với Sprite cấp Common đại diện
            accumulatedModifiers[id] = addedPercent;
            Sprite commonSprite = upgradeData.GetIconForRarity(UpgradeRarity.Common);

            UpgradeHudSlot newSlot = Instantiate(slotPrefab, gridContainer);
            newSlot.Setup(commonSprite, addedPercent);

            activeSlots.Add(id, newSlot);
        }
    }

    /// <summary>
    /// Xóa sạch HUD khi bắt đầu lượt chơi (Run) mới
    /// </summary>
    public void ClearHUD()
    {
        foreach (var slot in activeSlots.Values)
        {
            if (slot != null) Destroy(slot.gameObject);
        }
        activeSlots.Clear();
        accumulatedModifiers.Clear();
    }
}
