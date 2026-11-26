using UnityEngine;
using TMPro;

public class GoldHUD : MonoBehaviour
{
    public static GoldHUD Instance;

    [Header("UI Reference")]
    [SerializeField] private TextMeshProUGUI goldText;

    private int savedGoldFromPreviousRuns = 0;
    private int currentRunGold = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(this); // Chỉ hủy component thừa, tránh xóa nhầm UI object
    }

    private void Start()
    {
        RefreshFromSave();
    }

    /// <summary>
    /// Đọc lại số vàng mới nhất từ SaveSystem / SaveLoadUI và cập nhật ngay lên HUD
    /// </summary>
    public void RefreshFromSave()
    {
        SaveData data = null;

        if (SaveSystem.Instance != null)
        {
            data = SaveSystem.Instance.LoadGame();
        }
        else
        {
            SaveLoadUI saveLoadUI = FindFirstObjectByType<SaveLoadUI>();
            if (saveLoadUI != null) data = saveLoadUI.GetCurrentSaveData();
        }

        if (data != null)
        {
            savedGoldFromPreviousRuns = data.gold;
        }

        UpdateDisplay();
    }

    public void SetRunGold(int runGold)
    {
        currentRunGold = Mathf.Max(0, runGold);
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        if (goldText != null)
        {
            int totalGold = savedGoldFromPreviousRuns + currentRunGold;
            goldText.text = totalGold.ToString("N0");
        }
    }
}
