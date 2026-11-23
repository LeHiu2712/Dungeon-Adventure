using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveLoadUI : MonoBehaviour
{
    [Header("System References")]
    [SerializeField] private SaveSystem saveSystem;
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerUpgradeState playerUpgradeState;

    private SaveData cachedSaveData;

    private void Awake()
    {
        if (saveSystem == null) saveSystem = FindFirstObjectByType<SaveSystem>();
        if (playerStats == null) playerStats = FindFirstObjectByType<PlayerStats>();
        if (playerHealth == null) playerHealth = FindFirstObjectByType<PlayerHealth>();
        if (playerUpgradeState == null) playerUpgradeState = FindFirstObjectByType<PlayerUpgradeState>();
    }

    private void Start()
    {
        // Tự động nạp dữ liệu Save và áp dụng chỉ số vĩnh viễn vào PlayerStats mỗi khi bắt đầu Run
        LoadAndApplyToCurrentRun();
    }

    /// <summary>
    /// Đọc file save hiện tại (nếu chưa có thì tạo dữ liệu mặc định) và áp vào PlayerStats
    /// </summary>
    public void LoadAndApplyToCurrentRun()
    {
        if (saveSystem == null)
        {
            Debug.LogWarning("[SaveLoadUI] Thiếu tham chiếu SaveSystem!");
            return;
        }

        cachedSaveData = saveSystem.LoadGame();
        if (cachedSaveData == null)
        {
            cachedSaveData = new SaveData();
        }

        if (playerUpgradeState != null)
        {
            playerUpgradeState.ApplySavedDataToPlayer(cachedSaveData, playerStats);
        }
        else if (playerStats != null)
        {
            PermanentStatSaveData perm = cachedSaveData.permanentStats;
            playerStats.ApplyPermanentUpgrades(
                perm.healthPercent,
                perm.moveSpeedPercent,
                perm.pickupRangePercent,
                perm.expGainPercent,
                perm.damagePercent,
                perm.attackSpeedPercent,
                perm.critRateFlat,
                perm.critDamagePercent,
                perm.projectileCountFlat,
                perm.areaRangePercent
            );
            playerStats.ResetInRunUpgrades();
        }

        // Cập nhật lại máu tối đa & máu hiện tại của Player sau khi đã cộng Permanent HP
        if (playerHealth != null)
        {
            playerHealth.SyncFullHealthWithStats();
        }

        Debug.Log($"[SaveLoadUI] Đã nạp dữ liệu Roguelite (Gold: {cachedSaveData.gold}, HighScore: {cachedSaveData.highestScore}, Runs: {cachedSaveData.totalRuns})");
    }

    /// <summary>
    /// Lưu trạng thái Meta-Progression hiện tại xuống file (ghi đè)
    /// </summary>
    public void SaveGame()
    {
        if (saveSystem == null)
        {
            Debug.LogWarning("[SaveLoadUI] Thiếu tham chiếu SaveSystem!");
            return;
        }

        if (cachedSaveData == null)
        {
            cachedSaveData = saveSystem.LoadGame() ?? new SaveData();
        }

        if (playerUpgradeState != null)
        {
            cachedSaveData.permanentStats = playerUpgradeState.PermanentStats;
            cachedSaveData.unlockedPermanentUpgrades = playerUpgradeState.ExportPermanentUpgrades();
        }

        saveSystem.SaveGame(cachedSaveData);
    }

    /// <summary>
    /// Gọi hàm này khi kết thúc một lượt chơi (Game Over hoặc Victory) để lưu điểm cao, vàng và số lần chơi
    /// </summary>
    public void RecordRunCompleted(int runScore, int earnedGold)
    {
        if (cachedSaveData == null)
        {
            cachedSaveData = (saveSystem != null ? saveSystem.LoadGame() : null) ?? new SaveData();
        }

        cachedSaveData.totalRuns += 1;
        cachedSaveData.gold += Mathf.Max(0, earnedGold);

        if (runScore > cachedSaveData.highestScore)
        {
            cachedSaveData.highestScore = runScore;
        }

        SaveGame();
    }

    /// <summary>
    /// Nút Load / Chơi lại từ đầu với tiến trình đã lưu
    /// </summary>
    public void LoadGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>
    /// Xóa save hiện tại để test lại từ trạng thái Default Stats ban đầu
    /// </summary>
    public void ResetSaveAndRestart()
    {
        if (saveSystem != null)
        {
            saveSystem.DeleteSave();
        }

        cachedSaveData = new SaveData();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public SaveData GetCurrentSaveData()
    {
        if (cachedSaveData == null && saveSystem != null)
        {
            cachedSaveData = saveSystem.LoadGame() ?? new SaveData();
        }
        return cachedSaveData;
    }
}
