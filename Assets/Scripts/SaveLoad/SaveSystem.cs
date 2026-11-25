using System;
using System.IO;
using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    public const int MAX_SLOTS = 4;
    public static int ActiveSlotIndex { get; private set; } = 0;

    public void SelectSlot(int slotIndex)
    {
        ActiveSlotIndex = Mathf.Clamp(slotIndex, 0, MAX_SLOTS - 1);
    }

    private string GetSlotPath(int slotIndex)
    {
        int clampedIndex = Mathf.Clamp(slotIndex, 0, MAX_SLOTS - 1);
        return Path.Combine(Application.persistentDataPath, $"save_slot_{clampedIndex}.json");
    }

    public void SaveSlot(int slotIndex, SaveData data)
    {
        if (data == null) return;

        data.lastSaveTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

        try
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(GetSlotPath(slotIndex), json);
            Debug.Log($"[SaveSystem] Đã lưu Slot {slotIndex + 1}");
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveSystem] Lỗi ghi Slot {slotIndex + 1}: {e.Message}");
        }
    }

    public SaveData LoadSlot(int slotIndex)
    {
        string path = GetSlotPath(slotIndex);
        if (!File.Exists(path)) return null;

        try
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            if (data != null && data.permanentStats == null)
            {
                data.permanentStats = new PermanentStatSaveData();
            }
            return data;
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveSystem] Lỗi đọc Slot {slotIndex + 1}: {e.Message}");
            return null;
        }
    }

    public void DeleteSlot(int slotIndex)
    {
        string path = GetSlotPath(slotIndex);
        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.Log($"[SaveSystem] Đã xóa Slot {slotIndex + 1}");
        }
    }

    // Các hàm tương thích ngược với SaveLoadUI hiện tại (tự động thao tác trên ActiveSlotIndex)
    public void SaveGame(SaveData data) => SaveSlot(ActiveSlotIndex, data);
    public SaveData LoadGame() => LoadSlot(ActiveSlotIndex);
    public bool HasSaveFile() => File.Exists(GetSlotPath(ActiveSlotIndex));
    public void DeleteSave() => DeleteSlot(ActiveSlotIndex);
}
