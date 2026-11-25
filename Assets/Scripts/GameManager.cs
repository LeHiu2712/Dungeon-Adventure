using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI Panels")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject pausePanel;

    [Header("Save System Link")]
    [SerializeField] private SaveLoadUI saveLoadUI;

    private bool isGameOver;
    private bool isPaused;
    private bool isRunRecorded; // Đảm bảo mỗi lượt Run chỉ ghi vào SaveData đúng 1 lần
    private float previousTimeScale = 1f;

    // Thống kê của lượt Run hiện tại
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

        // Chỉ tính thời gian sinh tồn khi game đang chạy thực tế (không Pause, không mở bảng chọn thẻ)
        if (!isPaused && Time.timeScale > 0f)
        {
            runElapsedTime += Time.deltaTime;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    // --- CÁC HÀM CỘNG ĐIỂM & VÀNG TRONG TRẬN (Gọi khi hạ quái / nhặt vật phẩm) ---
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

    // --- ĐIỀU KHIỂN PAUSE / RESUME ---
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

        if (crosshairController != null)
        {
            bool isReturningToGameplay = previousTimeScale > 0f;
            crosshairController.SetActiveCrosshair(isReturningToGameplay);
        }
    }

    // --- KẾT THÚC LƯỢT CHƠI & TỰ ĐỘNG LƯU ---
    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        isPaused = false;

        // Tự động chốt sổ và lưu tiến trình vào Save Slot hiện tại
        FinalizeAndSaveRun();

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (pausePanel != null) pausePanel.SetActive(false);

        Time.timeScale = 0f;

        if (crosshairController != null)
        {
            crosshairController.SetActiveCrosshair(false);
        }
    }

    /// <summary>
    /// Gọi hàm này nếu người chơi chiến thắng Boss cuối / hoàn thành màn chơi
    /// </summary>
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

    private void FinalizeAndSaveRun()
    {
        if (isRunRecorded) return;
        isRunRecorded = true;

        // Công thức tính điểm tổng hợp nếu chưa có nguồn cộng điểm riêng (thời gian sống + thưởng cấp độ)
        int finalScore = currentRunScore;
        PlayerExperience expComp = FindFirstObjectByType<PlayerExperience>();
        if (expComp != null)
        {
            finalScore += (expComp.CurrentLevel - 1) * 100;
        }
        finalScore += Mathf.FloorToInt(runElapsedTime * 10f);

        if (saveLoadUI != null)
        {
            saveLoadUI.RecordRunCompleted(finalScore, currentRunGold, runElapsedTime);
        }
    }

    public void RestartGame()
    {
        // Nếu người chơi chủ động Restart giữa chừng (chưa GameOver), vẫn lưu lại tiến trình lượt chơi này
        FinalizeAndSaveRun();

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu()
    {
        // Nếu người chơi chủ động thoát về Main Menu giữa chừng, vẫn lưu lại tiến trình lượt chơi này
        FinalizeAndSaveRun();

        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenuScene");
    }
}
