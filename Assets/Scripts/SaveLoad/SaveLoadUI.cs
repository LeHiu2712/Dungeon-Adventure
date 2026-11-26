using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveLoadUI : MonoBehaviour
{
    [Header("System References")]
    [SerializeField] private SaveSystem saveSystem;
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerUpgradeState playerUpgradeState;

    [Header("Scene Settings")]
    [SerializeField] private bool trackCurrentSceneOnSave = true;
    [SerializeField] private string[] nonGameplayScenes = { "MainMenuScene", "SaveSlotScene", "HomeScene" };

    [Header("Debug / Test Hotkey")]
    [SerializeField] private bool enableAddGoldHotkey = true;
    [SerializeField] private KeyCode addGoldKey = KeyCode.G;
    [SerializeField] private int debugGoldAmount = 100;

    private SaveData cachedSaveData;

    private void Awake()
    {
        if (SaveSystem.Instance != null) saveSystem = SaveSystem.Instance;
        else if (saveSystem == null) saveSystem = FindFirstObjectByType<SaveSystem>();

        if (playerStats == null) playerStats = FindFirstObjectByType<PlayerStats>();
        if (playerHealth == null) playerHealth = FindFirstObjectByType<PlayerHealth>();
        if (playerUpgradeState == null) playerUpgradeState = FindFirstObjectByType<PlayerUpgradeState>();
    }

    private void Start()
    {
        LoadAndApplyToCurrentRun();
    }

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
            cachedSaveData = new SaveData
            {
                playerName = $"Adventurer {SaveSystem.ActiveSlotIndex + 1}"
            };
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

        if (playerHealth != null)
        {
            playerHealth.SyncFullHealthWithStats();
        }

        Debug.Log($"[SaveLoadUI] Đã nạp Slot {SaveSystem.ActiveSlotIndex + 1} ({cachedSaveData.playerName}) | Scene={cachedSaveData.currentSceneName} | Gold={cachedSaveData.gold}");
    }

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

        if (trackCurrentSceneOnSave)
        {
            string activeScene = SceneManager.GetActiveScene().name;
            if (!IsNonGameplayScene(activeScene))
            {
                cachedSaveData.currentSceneName = activeScene;
            }
        }

        saveSystem.SaveGame(cachedSaveData);
    }

    private bool IsNonGameplayScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName) || nonGameplayScenes == null) return false;
        for (int i = 0; i < nonGameplayScenes.Length; i++)
        {
            if (nonGameplayScenes[i] == sceneName) return true;
        }
        return false;
    }

    public void LoadGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("SaveSlotScene");
    }

    public void RecordRunCompleted(int runScore, int earnedGold, float runDurationSeconds, string nextSceneName = null)
    {
        if (cachedSaveData == null)
        {
            cachedSaveData = (saveSystem != null ? saveSystem.LoadGame() : null) ?? new SaveData();
        }

        cachedSaveData.totalRuns += 1;
        cachedSaveData.totalPlayTimeSeconds += Mathf.Max(0f, runDurationSeconds);
        cachedSaveData.gold += Mathf.Max(0, earnedGold);

        if (runScore > cachedSaveData.highestScore)
        {
            cachedSaveData.highestScore = runScore;
        }

        if (!string.IsNullOrWhiteSpace(nextSceneName))
        {
            cachedSaveData.currentSceneName = nextSceneName;
        }

        SaveGame();
        Debug.Log($"<color=green>[Auto-Save]</color> Slot {SaveSystem.ActiveSlotIndex + 1}: Runs={cachedSaveData.totalRuns}, Score={runScore} (Best={cachedSaveData.highestScore}), +{earnedGold} Gold, +{runDurationSeconds:F1}s");
    }

    public SaveData GetCurrentSaveData()
    {
        if (cachedSaveData == null && saveSystem != null)
        {
            cachedSaveData = saveSystem.LoadGame() ?? new SaveData();
        }
        return cachedSaveData;
    }

    private void Update()
    {
        if (!enableAddGoldHotkey) return;

        if (Input.GetKeyDown(addGoldKey))
        {
            AddDebugGold(debugGoldAmount);
        }
    }

    public void AddDebugGold(int amount)
    {
        if (amount <= 0) return;

        if (cachedSaveData == null)
        {
            cachedSaveData = (saveSystem != null ? saveSystem.LoadGame() : null) ?? new SaveData
            {
                playerName = $"Adventurer {SaveSystem.ActiveSlotIndex + 1}"
            };
        }

        cachedSaveData.gold += amount;
        SaveGame();
        if (GoldHUD.Instance != null)
            GoldHUD.Instance.RefreshFromSave();

        PermanentUpgradeShopUI shopUI = FindFirstObjectByType<PermanentUpgradeShopUI>();
        if (shopUI != null && shopUI.gameObject.activeInHierarchy)
        {
            shopUI.RefreshUI();
        }

        Debug.Log($"<color=yellow>[+Gold]</color> Đã cộng +{amount} Gold. Tổng Gold hiện tại: {cachedSaveData.gold:N0}");
    }
}