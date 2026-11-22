using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveLoadUI : MonoBehaviour
{
    [SerializeField] private SaveSystem saveSystem;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerExperience playerExperience;
    [SerializeField] private PlayerUpgradeState playerUpgradeState;
    [SerializeField] private GameManager gameManager;

    private static SaveData pendingLoad;

    public void SaveGame()
    {
        if (saveSystem == null || playerHealth == null || playerExperience == null)
        {
            Debug.LogWarning("Missing Save references");
            return;
        }

        SaveData data = new SaveData
        {
            health = playerHealth.CurrentHealth,
            currentExp = playerExperience.CurrentExp,
            level = playerExperience.CurrentLevel,
            sceneName = SceneManager.GetActiveScene().name,
            acquiredUpgrades = playerUpgradeState != null
                ? playerUpgradeState.ExportUpgrades()
                : new UpgradeSaveData[0]
        };

        saveSystem.SaveGame(data);
    }

    public void LoadGame()
    {
        if (saveSystem == null)
        {
            Debug.LogWarning("Missing SaveSystem reference");
            return;
        }

        SaveData data = saveSystem.LoadGame();
        if (data == null)
        {
            Debug.LogWarning("No save file found");
            return;
        }

        if (string.IsNullOrEmpty(data.sceneName))
        {
            Debug.LogWarning("Missing saved scene name");
            return;
        }

        pendingLoad = data;
        Time.timeScale = 1f;
        SceneManager.LoadScene(data.sceneName);
    }

    private IEnumerator Start()
    {
        if (pendingLoad == null) yield break;

        // Chờ 1 frame để các Start() khác chạy xong rồi mới khôi phục
        yield return null;

        SaveData data = pendingLoad;

        // Khôi phục nâng cấp trước để Max HP (nếu có) được cập nhật trước khi SetHealth
        if (playerUpgradeState != null)
        {
            playerUpgradeState.ImportUpgrades(data.acquiredUpgrades);
        }

        if (playerHealth != null)
        {
            playerHealth.SetHealth(data.health);
        }

        if (playerExperience != null)
        {
            playerExperience.SetExpData(data.currentExp, data.level);
        }

        if (data.health > 0 && gameManager != null)
        {
            gameManager.ResumeGame();
        }

        pendingLoad = null;
        Debug.Log("Game loaded successfully");
    }
}
