using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[Serializable]
public class InRunStatSnapshot
{
    public float healthPercent;
    public float healingPercent;
    public float moveSpeedPercent;
    public float pickupRangePercent;
    public float expGainPercent;
    public float damagePercent;
    public float attackSpeedPercent;
    public float critRateFlat;
    public float critDamagePercent;
    public int projectileCountFlat;
    public float areaRangePercent;
    public bool isAreaAttackUnlocked;
}


[Serializable]
public class RunSessionSnapshot
{
    // 1. Chỉ số nâng cấp In-Run (PlayerStats)
    public InRunStatSnapshot inRunStats = new InRunStatSnapshot();

    // 2. Sinh tồn & Cấp độ (PlayerHealth & PlayerExperience)
    public int currentHealth;
    public int currentLevel = 1;
    public int currentExp = 0;

    // 3. Thống kê tổng của lượt Run (GameManager)
    public float runElapsedTime;
    public int currentRunScore;
    public int currentRunGold;

    // 4. Danh sách hiển thị trên ActiveUpgradesHUD
    public List<ActiveUpgradeHudSnapshot> activeHudUpgrades = new List<ActiveUpgradeHudSnapshot>();
}

public class PersistentGameManager : MonoBehaviour
{
    public static PersistentGameManager Instance { get; private set; }

    [Header("Auto-Reset Scenes")]
    [Tooltip("Khi chuyển về các Scene này, dữ liệu Run tạm thời sẽ tự động bị xóa sạch.")]
    [SerializeField] private string[] resetRunOnScenes = { "MainMenuScene", "SaveSlotScene", "HomeScene" };

    [Header("Runtime Debug (Read-Only)")]
    [SerializeField] private bool hasActiveRunSnapshot = false;
    [SerializeField] private RunSessionSnapshot currentRunSnapshot = new RunSessionSnapshot();

    public bool HasActiveRunSnapshot => hasActiveRunSnapshot;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (IsResetScene(scene.name))
        {
            ClearRunState();
            return;
        }

        if (hasActiveRunSnapshot)
        {
            // Đợi 1 frame để SaveLoadUI.Start() và GameManager.Start() chạy xong trước khi bơm dữ liệu In-Run vào
            StartCoroutine(RestoreRunStateNextFrame(scene.name));
        }
    }

    private bool IsResetScene(string sceneName)
    {
        if (resetRunOnScenes == null) return false;
        for (int i = 0; i < resetRunOnScenes.Length; i++)
        {
            if (string.Equals(resetRunOnScenes[i], sceneName, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    /// <summary>
    /// Chụp lại toàn bộ trạng thái lượt Run hiện tại trước khi dịch chuyển sang Level kế tiếp
    /// </summary>
    public void CaptureCurrentRunState()
    {
        currentRunSnapshot = new RunSessionSnapshot();

        PlayerStats stats = FindFirstObjectByType<PlayerStats>();
        if (stats != null)
        {
            currentRunSnapshot.inRunStats = stats.ExportInRunStats();
        }

        PlayerHealth health = FindFirstObjectByType<PlayerHealth>();
        if (health != null)
        {
            currentRunSnapshot.currentHealth = health.CurrentHealth;
        }

        PlayerExperience exp = FindFirstObjectByType<PlayerExperience>();
        if (exp != null)
        {
            currentRunSnapshot.currentLevel = exp.CurrentLevel;
            currentRunSnapshot.currentExp = exp.CurrentExp;
        }

        GameManager gm = GameManager.Instance != null ? GameManager.Instance : FindFirstObjectByType<GameManager>();
        if (gm != null)
        {
            currentRunSnapshot.runElapsedTime = gm.RunElapsedTime;
            currentRunSnapshot.currentRunScore = gm.CurrentRunScore;
            currentRunSnapshot.currentRunGold = gm.CurrentRunGold;
        }

        ActiveUpgradesHUD hud = ActiveUpgradesHUD.Instance != null
            ? ActiveUpgradesHUD.Instance
            : FindFirstObjectByType<ActiveUpgradesHUD>();
        if (hud != null)
        {
            currentRunSnapshot.activeHudUpgrades = hud.ExportHudEntries();
        }


        hasActiveRunSnapshot = true;
        Debug.Log($"<color=cyan>[PersistentGameManager]</color> Đã chụp Run State: " +
                  $"Lv.{currentRunSnapshot.currentLevel} | HP: {currentRunSnapshot.currentHealth} | " +
                  $"Gold: {currentRunSnapshot.currentRunGold} | Time: {currentRunSnapshot.runElapsedTime:F1}s");
    }

    private IEnumerator RestoreRunStateNextFrame(string sceneName)
    {
        yield return null;
        ApplyRunSnapshotToCurrentScene(sceneName);
    }

    private void ApplyRunSnapshotToCurrentScene(string sceneName)
    {
        if (!hasActiveRunSnapshot || currentRunSnapshot == null) return;

        // 1. Khôi phục toàn bộ chỉ số cộng dồn In-Run vào PlayerStats (giữ nguyên Permanent Stats đã nạp)
        PlayerStats stats = FindFirstObjectByType<PlayerStats>();
        if (stats != null && currentRunSnapshot.inRunStats != null)
        {
            stats.ImportInRunStats(currentRunSnapshot.inRunStats);
        }

        // 2. Khôi phục Máu hiện tại (tự cập nhật lại MaxHealth & Thanh máu)
        PlayerHealth health = FindFirstObjectByType<PlayerHealth>();
        if (health != null)
        {
            health.RestoreRunHealth(currentRunSnapshot.currentHealth);
        }

        // 3. Khôi phục Level & EXP (không kích hoạt lại UpgradePanel)
        PlayerExperience exp = FindFirstObjectByType<PlayerExperience>();
        if (exp != null)
        {
            exp.RestoreRunExperience(currentRunSnapshot.currentLevel, currentRunSnapshot.currentExp);
        }

        // 4. Khôi phục Thời gian, Điểm & Vàng của lượt Run
        GameManager gm = GameManager.Instance != null ? GameManager.Instance : FindFirstObjectByType<GameManager>();
        if (gm != null)
        {
            gm.RestoreRunProgress(
                currentRunSnapshot.runElapsedTime,
                currentRunSnapshot.currentRunScore,
                currentRunSnapshot.currentRunGold
            );
        }

        // 5. Khôi phục toàn bộ icon & chỉ số cộng dồn trên ActiveUpgradesHUD
        ActiveUpgradesHUD hud = ActiveUpgradesHUD.Instance != null
            ? ActiveUpgradesHUD.Instance
            : FindFirstObjectByType<ActiveUpgradesHUD>();
        if (hud != null && currentRunSnapshot.activeHudUpgrades != null)
        {
            hud.RestoreHudEntries(currentRunSnapshot.activeHudUpgrades);
        }

        Debug.Log($"<color=green>[PersistentGameManager]</color> Đã khôi phục Run State vào '{sceneName}': " +
                  $"Lv.{currentRunSnapshot.currentLevel} | HP: {currentRunSnapshot.currentHealth} | Gold: {currentRunSnapshot.currentRunGold}");
    }

    /// <summary>
    /// Xóa dữ liệu Run tạm thời khi kết thúc lượt chơi (GameOver / Victory / Abandon / Restart)
    /// </summary>
    public void ClearRunState()
    {
        hasActiveRunSnapshot = false;
        currentRunSnapshot = new RunSessionSnapshot();
    }
}
