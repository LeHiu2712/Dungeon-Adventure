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
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Đọc số vàng còn dư từ các lượt run trước trong SaveData của Slot hiện tại
        SaveLoadUI saveLoadUI = FindFirstObjectByType<SaveLoadUI>();
        if (saveLoadUI != null)
        {
            SaveData data = saveLoadUI.GetCurrentSaveData();
            if (data != null)
            {
                savedGoldFromPreviousRuns = data.gold;
            }
        }

        UpdateDisplay();
    }

    /// <summary>
    /// Cập nhật số vàng nhặt được trong ván hiện tại và cộng dồn lên HUD
    /// </summary>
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
