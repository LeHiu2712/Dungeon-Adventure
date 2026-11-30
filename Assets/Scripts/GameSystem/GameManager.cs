using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI Panels")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private VictoryPanelUI victoryPanelUI;

    [Header("Victory Settings (Chỉ bật ở Level 5)")]
    [Tooltip("Chỉ tích chọn true ở Scene Level5(FinalBoss).")]
    [SerializeField] private bool isFinalLevel = false;
    [Tooltip("Số vàng thưởng thêm khi phá đảo thành công Level 5.")]
    [SerializeField] private int victoryBonusGold = 100;
    [Tooltip("Thời gian chờ sau khi Final Boss chết trước khi hiện VictoryPanel (để kịp hút vàng/EXP).")]
    [SerializeField] private float victoryShowDelay = 2.0f;

    [Header("Scene Flow")]
    [Tooltip("Nhập đúng tên file scene Home (Base) của bạn")]
    [SerializeField] private string homeBaseSceneName = "HomeScene";
    [SerializeField] private string mainMenuSceneName = "MainMenuScene";

    [Header("Save System Link")]
    [SerializeField] private SaveLoadUI saveLoadUI;

    private bool isGameOver;
    private bool isVictory;
    private bool isVictoryPending;
    private bool isPaused;
    private bool isRunRecorded;
    private float previousTimeScale = 1f;

    private float runElapsedTime;
    private int currentRunScore;
    private int currentRunGold;

    public bool IsPaused => isPaused || (pausePanel != null && pausePanel.activeInHierarchy);
    public bool IsRunEnded => isGameOver || isVictory;
    public float RunElapsedTime => runElapsedTime;
    public int CurrentRunScore => currentRunScore;
    public int CurrentRunGold => currentRunGold;

    private CrosshairController crosshairController;
    private EnemySpawner cachedEnemySpawner;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void OnEnable()
    {
        cachedEnemySpawner = FindFirstObjectByType<EnemySpawner>();
        if (cachedEnemySpawner != null)
        {
            cachedEnemySpawner.OnLevelClearedEvent += HandleLevelClearedForVictory;
        }
    }

    private void OnDisable()
    {
        if (cachedEnemySpawner != null)
        {
            cachedEnemySpawner.OnLevelClearedEvent -= HandleLevelClearedForVictory;
        }
    }

    private void Start()
    {
        Time.timeScale = 1f;
        previousTimeScale = 1f;
        isGameOver = false;
        isVictory = false;
        isVictoryPending = false;
        isPaused = false;
        isRunRecorded = false;

        runElapsedTime = 0f;
        currentRunScore = 0;
        currentRunGold = 0;

        if (saveLoadUI == null)
        {
            saveLoadUI = FindFirstObjectByType<SaveLoadUI>();
        }

        crosshairController = FindFirstObjectByType<CrosshairController>();

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (victoryPanel != null) victoryPanel.SetActive(false);

        if (victoryPanelUI == null && victoryPanel != null)
        {
            victoryPanelUI = victoryPanel.GetComponent<VictoryPanelUI>();
        }

        if (crosshairController != null)
        {
            crosshairController.SetActiveCrosshair(true);
        }
    }

    private void Update()
    {
        if (IsRunEnded) return;

        if (!isPaused && Time.timeScale > 0f)
        {
            runElapsedTime += Time.deltaTime;
        }

        if (isVictoryPending) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                ResumeGame();
                return;
            }

            StatueShopInteractable[] shops = FindObjectsByType<StatueShopInteractable>(FindObjectsSortMode.None);
            foreach (var shop in shops)
            {
                if (shop != null && shop.TryCloseShop())
                {
                    return;
                }
            }

            PauseGame();
        }
    }

    public void AddRunScore(int amount)
    {
        if (IsRunEnded || amount <= 0) return;
        currentRunScore += amount;
    }

    public void AddRunGold(int amount)
    {
        if (IsRunEnded || amount <= 0) return;
        currentRunGold += amount;

        if (GoldHUD.Instance != null)
        {
            GoldHUD.Instance.SetRunGold(currentRunGold);
        }
    }

    public void PauseGame()
    {
        if (IsRunEnded || isVictoryPending || isPaused) return;

        isPaused = true;
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        if (pausePanel != null) pausePanel.SetActive(true);

        if (crosshairController != null)
        {
            crosshairController.SetActiveCrosshair(false);
        }
    }

    public void ResumeGame()
    {
        if (IsRunEnded || !isPaused) return;

        isPaused = false;
        Time.timeScale = previousTimeScale;

        if (pausePanel != null) pausePanel.SetActive(false);

        RefreshShopPrompts();

        if (crosshairController != null)
        {
            bool isReturningToGameplay = previousTimeScale > 0f;
            crosshairController.SetActiveCrosshair(isReturningToGameplay);
        }
    }

    private void RefreshShopPrompts()
    {
        StatueShopInteractable[] shops = FindObjectsByType<StatueShopInteractable>(FindObjectsSortMode.None);
        foreach (var shop in shops)
        {
            if (shop != null)
            {
                shop.RefreshPrompt();
            }
        }
    }

    public void GameOver()
    {
        if (IsRunEnded || isVictoryPending) return;

        isGameOver = true;
        isPaused = false;

        // Chốt sổ điểm, vàng, thời gian và xóa dữ liệu Run tạm
        FinalizeAndSaveRun();
        PersistentGameManager.Instance?.ClearRunState();

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (victoryPanel != null) victoryPanel.SetActive(false);

        if (EnemyHitSfx.Instance != null)
            EnemyHitSfx.Instance.PlayGameOverSound();

        Time.timeScale = 0f;

        if (crosshairController != null)
        {
            crosshairController.SetActiveCrosshair(false);
        }
    }

    private void HandleLevelClearedForVictory()
    {
        if (!isFinalLevel || IsRunEnded || isVictoryPending) return;

        isVictoryPending = true;
        StartCoroutine(VictoryDelayRoutine());
    }

    private IEnumerator VictoryDelayRoutine()
    {
        if (victoryShowDelay > 0f)
        {
            yield return new WaitForSeconds(victoryShowDelay);
        }

        Victory();
    }

    public void Victory()
    {
        if (IsRunEnded) return;

        // 1. Cộng vàng thưởng phá đảo trước khi khóa trạng thái kết thúc
        if (victoryBonusGold > 0)
        {
            AddRunGold(victoryBonusGold);
        }

        isVictory = true;
        isVictoryPending = false;
        isPaused = false;

        EnemyHitSfx.Instance?.PlayVictorySound();


        // 2. Chốt lưu toàn bộ tiến trình xuống SaveSystem & xóa dữ liệu Run tạm
        int finalScore = CalculateFinalScore();
        FinalizeAndSaveRun(homeBaseSceneName);
        PersistentGameManager.Instance?.ClearRunState();

        // 3. Hiển thị VictoryPanel & đổ thông số tổng kết
        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (victoryPanel != null) victoryPanel.SetActive(true);

        if (victoryPanelUI != null)
        {
            PlayerExperience expComp = FindFirstObjectByType<PlayerExperience>();
            int finalLevel = expComp != null ? expComp.CurrentLevel : 1;

            victoryPanelUI.ShowSummary(
                runElapsedTime,
                finalLevel,
                finalScore,
                currentRunGold,
                victoryBonusGold
            );
        }

        // 4. Dừng game & hiện con trỏ chuột hệ thống
        Time.timeScale = 0f;
        if (crosshairController != null)
        {
            crosshairController.SetActiveCrosshair(false);
        }

        Debug.Log($"<color=yellow>🏆 [VICTORY]</color> Hoàn thành lượt Run! Gold: {currentRunGold} (+{victoryBonusGold} bonus) | Score: {finalScore}");
    }

    /// <summary>
    /// Gắn cho nút "Return to Altar / Abandon Run" trên GameOverPanel, VictoryPanel, PausePanel
    /// </summary>
    public void ReturnToHomeScene()
    {
        FinalizeAndSaveRun(homeBaseSceneName);
        PersistentGameManager.Instance?.ClearRunState();

        if (string.IsNullOrWhiteSpace(homeBaseSceneName) || !Application.CanStreamedLevelBeLoaded(homeBaseSceneName))
        {
            Debug.LogError($"[GameManager] Scene '{homeBaseSceneName}' chưa được thêm vào Build Profiles / Build Settings!");
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(homeBaseSceneName);
    }

    private int CalculateFinalScore()
    {
        int finalScore = currentRunScore;
        PlayerExperience expComp = FindFirstObjectByType<PlayerExperience>();
        if (expComp != null)
        {
            finalScore += (expComp.CurrentLevel - 1) * 100;
        }
        finalScore += Mathf.FloorToInt(runElapsedTime * 10f);
        return finalScore;
    }

    private void FinalizeAndSaveRun(string nextSceneName = null)
    {
        if (isRunRecorded)
        {
            if (!string.IsNullOrWhiteSpace(nextSceneName) && saveLoadUI != null)
            {
                SaveData data = saveLoadUI.GetCurrentSaveData();
                if (data != null)
                {
                    data.currentSceneName = nextSceneName;
                    saveLoadUI.SaveGame();
                }
            }
            return;
        }

        isRunRecorded = true;
        int finalScore = CalculateFinalScore();

        if (saveLoadUI != null)
        {
            saveLoadUI.RecordRunCompleted(finalScore, currentRunGold, runElapsedTime, nextSceneName);
        }
    }

    public void RestartGame()
    {
        FinalizeAndSaveRun();
        PersistentGameManager.Instance?.ClearRunState();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu()
    {
        FinalizeAndSaveRun();
        PersistentGameManager.Instance?.ClearRunState();
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void RestoreRunProgress(float elapsedTime, int runScore, int runGold)
    {
        runElapsedTime = Mathf.Max(0f, elapsedTime);
        currentRunScore = Mathf.Max(0, runScore);
        currentRunGold = Mathf.Max(0, runGold);

        if (GoldHUD.Instance != null)
        {
            GoldHUD.Instance.SetRunGold(currentRunGold);
        }
    }
}
