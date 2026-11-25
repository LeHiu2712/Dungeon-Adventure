using System;
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance { get; private set; }

    public const int MAX_SLOTS = 4;
    public static int ActiveSlotIndex { get; private set; } = 0;

    // Nguồn dữ liệu chính đang chơi (lấy trực tiếp từ MySQL hoặc Slot mới tạo)
    public SaveData ActiveSaveData { get; private set; }

    [Header("API Settings")]
    [SerializeField] private string apiBaseUrl = "http://localhost:5008/api/savedata";
    [SerializeField] private bool syncWithServer = true;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // Chỉ gọi DontDestroyOnLoad trên root object
            DontDestroyOnLoad(transform.root.gameObject);
        }
        else if (Instance != this)
        {
            // Chỉ hủy component SaveSystem thừa, tránh xóa nhầm GameManager nếu gắn chung
            Destroy(this);
        }
    }

    public void SelectSlot(int slotIndex)
    {
        ActiveSlotIndex = Mathf.Clamp(slotIndex, 0, MAX_SLOTS - 1);
    }

    /// <summary>
    /// Chốt đồng thời Slot đang chọn và SaveData từ MySQL/Slot mới vào RAM trước khi vào Level1
    /// </summary>
    public void SelectSlotWithData(int slotIndex, SaveData data)
    {
        ActiveSlotIndex = Mathf.Clamp(slotIndex, 0, MAX_SLOTS - 1);
        ActiveSaveData = data ?? new SaveData { playerName = $"Adventurer {ActiveSlotIndex + 1}" };

        if (ActiveSaveData.permanentStats == null)
            ActiveSaveData.permanentStats = new PermanentStatSaveData();

        // Đồng bộ luôn xuống file cục bộ của đúng slot đó để không bị lệch với ổ cứng
        SaveSlotLocalOnly(ActiveSlotIndex, ActiveSaveData);

        Debug.Log($"<color=yellow>[SaveSystem]</color> Selected Slot {ActiveSlotIndex} | Name={ActiveSaveData.playerName} | Gold={ActiveSaveData.gold}");
    }

    private string GetSlotPath(int slotIndex)
    {
        int clampedIndex = Mathf.Clamp(slotIndex, 0, MAX_SLOTS - 1);
        return Path.Combine(Application.persistentDataPath, $"save_slot_{clampedIndex}.json");
    }

    // ===================== LOCAL + SERVER SYNC =====================

    public void SaveSlot(int slotIndex, SaveData data, Action<bool> onServerComplete = null)
    {
        if (data == null) return;

        int clampedIndex = Mathf.Clamp(slotIndex, 0, MAX_SLOTS - 1);
        data.lastSaveTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

        // Nếu đang lưu đúng slot active thì cập nhật luôn bản trong RAM
        if (clampedIndex == ActiveSlotIndex)
        {
            ActiveSaveData = data;
        }

        SaveSlotLocalOnly(clampedIndex, data);

        if (syncWithServer)
        {
            StartCoroutine(PostSlotCoroutine(clampedIndex, data, onServerComplete));
        }
        else
        {
            onServerComplete?.Invoke(true);
        }
    }

    public void SaveSlotLocalOnly(int slotIndex, SaveData data)
    {
        if (data == null) return;

        try
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(GetSlotPath(slotIndex), json);
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveSystem] Lỗi ghi Local Slot {slotIndex + 1}: {e.Message}");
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
            Debug.LogError($"[SaveSystem] Lỗi đọc Local Slot {slotIndex + 1}: {e.Message}");
            return null;
        }
    }

    public void DeleteSlot(int slotIndex, Action<bool> onServerComplete = null)
    {
        int clampedIndex = Mathf.Clamp(slotIndex, 0, MAX_SLOTS - 1);
        if (clampedIndex == ActiveSlotIndex)
        {
            ActiveSaveData = null;
        }

        DeleteSlotLocalOnly(clampedIndex);

        if (syncWithServer)
        {
            StartCoroutine(DeleteSlotCoroutine(clampedIndex, onServerComplete));
        }
        else
        {
            onServerComplete?.Invoke(true);
        }
    }

    public void DeleteSlotLocalOnly(int slotIndex)
    {
        string path = GetSlotPath(slotIndex);
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }

    // ===================== REST API CALLS (.NET -> MySQL) =====================

    public void LoadSlotFromServer(int slotIndex, Action<SaveData> onLoaded)
    {
        if (!syncWithServer)
        {
            onLoaded?.Invoke(LoadSlot(slotIndex));
            return;
        }

        StartCoroutine(GetSlotCoroutine(slotIndex, onLoaded));
    }

    private IEnumerator PostSlotCoroutine(int slotIndex, SaveData data, Action<bool> onComplete)
    {
        string json = JsonUtility.ToJson(data);
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

        using UnityWebRequest req = new UnityWebRequest($"{apiBaseUrl}/{slotIndex}", "POST");
        req.uploadHandler = new UploadHandlerRaw(bodyRaw);
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        req.timeout = 5;

        yield return req.SendWebRequest();

        if (req.result == UnityWebRequest.Result.Success)
        {
            Debug.Log($"<color=cyan>[SaveSystem API]</color> POST Slot {slotIndex} lên MySQL thành công (Gold={data.gold})!");
            onComplete?.Invoke(true);
        }
        else
        {
            Debug.LogWarning($"[SaveSystem API] Không thể POST Slot {slotIndex}: {req.error}");
            onComplete?.Invoke(false);
        }
    }

    private IEnumerator GetSlotCoroutine(int slotIndex, Action<SaveData> onLoaded)
    {
        using UnityWebRequest req = UnityWebRequest.Get($"{apiBaseUrl}/{slotIndex}");
        req.timeout = 5;

        yield return req.SendWebRequest();

        if (req.result == UnityWebRequest.Result.Success)
        {
            SaveData data = JsonUtility.FromJson<SaveData>(req.downloadHandler.text);
            if (data != null)
            {
                if (data.permanentStats == null)
                    data.permanentStats = new PermanentStatSaveData();

                SaveSlotLocalOnly(slotIndex, data);
            }
            onLoaded?.Invoke(data);
        }
        else if (req.responseCode == 404)
        {
            DeleteSlotLocalOnly(slotIndex);
            onLoaded?.Invoke(null);
        }
        else
        {
            Debug.LogWarning($"[SaveSystem API] Lỗi kết nối khi GET Slot {slotIndex}, dùng Local: {req.error}");
            onLoaded?.Invoke(LoadSlot(slotIndex));
        }
    }

    private IEnumerator DeleteSlotCoroutine(int slotIndex, Action<bool> onComplete)
    {
        using UnityWebRequest req = UnityWebRequest.Delete($"{apiBaseUrl}/{slotIndex}");
        req.timeout = 5;

        yield return req.SendWebRequest();

        bool ok = req.result == UnityWebRequest.Result.Success;
        onComplete?.Invoke(ok);
    }

    // ===================== TƯƠNG THÍCH VỚI SaveLoadUI =====================
    public void SaveGame(SaveData data) => SaveSlot(ActiveSlotIndex, data);

    public SaveData LoadGame()
    {
        // Ưu tiên tuyệt đối dữ liệu đã chọn từ SaveSlotScene (từ MySQL / Slot mới)
        if (ActiveSaveData != null)
        {
            return ActiveSaveData;
        }

        // Chỉ fallback về Local JSON khi chạy thẳng Scene Level1 trong Editor để test
        return LoadSlot(ActiveSlotIndex);
    }

    public bool HasSaveFile() => ActiveSaveData != null || File.Exists(GetSlotPath(ActiveSlotIndex));
    public void DeleteSave() => DeleteSlot(ActiveSlotIndex);
}
