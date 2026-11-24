using System;
using System.IO;
using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    private const string SAVE_FILE_NAME = "savegame.json";

    private string GetSavePath()
    {
        return Path.Combine(Application.persistentDataPath, SAVE_FILE_NAME);
    }

    public void SaveGame(SaveData data)
    {
        if (data == null) return;

        try
        {
            string json = JsonUtility.ToJson(data, true);
            string path = GetSavePath();
            File.WriteAllText(path, json);
            Debug.Log($"[SaveSystem] Đã lưu tiến trình Roguelite tại: {path}");
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveSystem] Lỗi khi ghi file save: {e.Message}");
        }
    }

    public SaveData LoadGame()
    {
        string path = GetSavePath();
        if (!File.Exists(path))
        {
            return null;
        }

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
            Debug.LogError($"[SaveSystem] File save bị lỗi, khởi tạo dữ liệu mới: {e.Message}");
            return null;
        }
    }

    public bool HasSaveFile()
    {
        return File.Exists(GetSavePath());
    }

    public void DeleteSave()
    {
        string path = GetSavePath();
        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.Log("[SaveSystem] Đã xóa file save.");
        }
    }
}
