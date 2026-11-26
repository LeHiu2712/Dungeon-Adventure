using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI Panels")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject pausePanel;

    [Header("Scene Flow")]
    [Tooltip("Nhập đúng tên file scene Home (Base) của bạn")]
    [SerializeField] private string homeBaseSceneName = "HomeScene";
    [SerializeField] private string mainMenuSceneName = "MainMenuScene";

    [Header("Save System Link")]
    [SerializeField] private SaveLoadUI saveLoadUI;

    private bool isGameOver;
    private bool isPaused;
    public bool IsPaused => isPaused || (pausePanel != null && pausePanel.activeInHierarchy);
    private bool isRunRecorded;
    private float previousTimeScale = 1f;

    private float runElapsedTime;
    private int currentRunScore;
    private int currentRunGold;

    public float RunElapsedTime => runElapsedTime;
    public int CurrentRunScore => currentRunScore;
    public int CurrentRunGold => currentRunGold;

    private CrosshairController crosshairController;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        Time.timeScale = 1f;
        previousTimeScale = 1f;
        isGameOver = false;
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

        if (crosshairController != null)
        {
            crosshairController.SetActiveCrosshair(true);
        }
    }

    private void Update()
    {
        if (isGameOver) return;

        if (!isPaused && Time.timeScale > 0f)
        {
            runElapsedTime += Time.deltaTime;
        }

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
        if (isGameOver || amount <= 0) return;
        currentRunScore += amount;
    }

    public void AddRunGold(int amount)
    {
        if (isGameOver || amount <= 0) return;
        currentRunGold += amount;

        if (GoldHUD.Instance != null)
        {
            GoldHUD.Instance.SetRunGold(currentRunGold);
        }
    }

    public void PauseGame()
    {
        if (isGameOver || isPaused) return;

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
        if (isGameOver || !isPaused) return;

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
        if (isGameOver) return;

        isGameOver = true;
        isPaused = false;

        // Chốt sổ điểm, vàng, thời gian của lượt chơi vừa kết thúc
        FinalizeAndSaveRun();

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (pausePanel != null) pausePanel.SetActive(false);

        Time.timeScale = 0f;

        if (crosshairController != null)
        {
            crosshairController.SetActiveCrosshair(false);
        }
    }

    public void Victory()
    {
        if (isGameOver) return;

        isGameOver = true;
        isPaused = false;

        FinalizeAndSaveRun();

        Time.timeScale = 0f;
        if (crosshairController != null)
        {
            crosshairController.SetActiveCrosshair(false);
        }
    }

    /// <summary>
    /// Gắn cho nút "Home / Base" trên GameOverPanel (hoặc bất kỳ nút về Base nào)
    /// </summary>
    public void ReturnToHomeScene()
    {
        FinalizeAndSaveRun(homeBaseSceneName);

        if (string.IsNullOrWhiteSpace(homeBaseSceneName) || !Application.CanStreamedLevelBeLoaded(homeBaseSceneName))
        {
            Debug.LogError($"[GameManager] Scene '{homeBaseSceneName}' chưa được thêm vào Build Profiles / Build Settings!");
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(homeBaseSceneName);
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

        int finalScore = currentRunScore;
        PlayerExperience expComp = FindFirstObjectByType<PlayerExperience>();
        if (expComp != null)
        {
            finalScore += (expComp.CurrentLevel - 1) * 100;
        }
        finalScore += Mathf.FloorToInt(runElapsedTime * 10f);

        if (saveLoadUI != null)
        {
            saveLoadUI.RecordRunCompleted(finalScore, currentRunGold, runElapsedTime, nextSceneName);
        }
    }

    public void RestartGame()
    {
        FinalizeAndSaveRun();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu()
    {
        FinalizeAndSaveRun();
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