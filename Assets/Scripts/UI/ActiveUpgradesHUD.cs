using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ActiveUpgradeHudSnapshot
{
    public UpgradeData upgradeData;
    public float totalModifier;
}

public class ActiveUpgradesHUD : MonoBehaviour
{
    public static ActiveUpgradesHUD Instance;

    [Header("Prefab & Container")]
    [SerializeField] private UpgradeHudSlot slotPrefab;
    [SerializeField] private Transform gridContainer;

    // Lưu trữ các ô đã tạo theo UpgradeID để cộng dồn chỉ số
    private Dictionary<string, UpgradeHudSlot> activeSlots = new Dictionary<string, UpgradeHudSlot>();
    private Dictionary<string, float> accumulatedModifiers = new Dictionary<string, float>();
    private Dictionary<string, UpgradeData> recordedUpgradeData = new Dictionary<string, UpgradeData>();
    private List<string> upgradeOrder = new List<string>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        if (gridContainer == null) gridContainer = transform;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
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
            recordedUpgradeData[id] = upgradeData;
            upgradeOrder.Add(id);

            Sprite commonSprite = upgradeData.GetIconForRarity(UpgradeRarity.Common);

            UpgradeHudSlot newSlot = Instantiate(slotPrefab, gridContainer);
            newSlot.Setup(commonSprite, addedPercent);

            activeSlots.Add(id, newSlot);
        }
    }

    /// <summary>
    /// Xuất danh sách nâng cấp hiện có trên HUD để PersistentGameManager lưu tạm khi qua màn
    /// </summary>
    public List<ActiveUpgradeHudSnapshot> ExportHudEntries()
    {
        List<ActiveUpgradeHudSnapshot> result = new List<ActiveUpgradeHudSnapshot>();

        for (int i = 0; i < upgradeOrder.Count; i++)
        {
            string id = upgradeOrder[i];
            if (recordedUpgradeData.TryGetValue(id, out UpgradeData data) &&
                accumulatedModifiers.TryGetValue(id, out float total))
            {
                result.Add(new ActiveUpgradeHudSnapshot
                {
                    upgradeData = data,
                    totalModifier = total
                });
            }
        }

        return result;
    }

    /// <summary>
    /// Khôi phục lại toàn bộ icon và chỉ số cộng dồn lên HUD ở màn mới
    /// </summary>
    public void RestoreHudEntries(List<ActiveUpgradeHudSnapshot> entries)
    {
        ClearHUD();
        if (entries == null || entries.Count == 0) return;

        for (int i = 0; i < entries.Count; i++)
        {
            var entry = entries[i];
            if (entry != null && entry.upgradeData != null)
            {
                RecordUpgrade(entry.upgradeData, entry.totalModifier);
            }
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
        recordedUpgradeData.Clear();
        upgradeOrder.Clear();
    }
}
