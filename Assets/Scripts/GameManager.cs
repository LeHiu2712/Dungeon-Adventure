using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject pausePanel;

    private bool isGameOver;
    private bool isPaused;
    
    private CrosshairController crosshairController; // Tham chiếu tới script tâm ngắm

    private void Start()
    {
        Time.timeScale = 1f;
        isGameOver = false;
        isPaused = false;

        // Tự động tìm CrosshairController trong Scene
        crosshairController = FindFirstObjectByType<CrosshairController>();

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
        
        // Bắt đầu game: hiện tâm ngắm, ẩn chuột hệ thống
        if (crosshairController != null)
        {
            crosshairController.SetActiveCrosshair(true);
        }
    }

    public void PauseGame()
    {
        if (isGameOver || isPaused) return;

        isPaused = true;
        Time.timeScale = 0f;

        if (pausePanel != null) pausePanel.SetActive(true);

        // KHI PAUSE: Ẩn tâm ngắm tùy chỉnh, HIỆN con trỏ chuột để bấm nút
        if (crosshairController != null)
        {
            crosshairController.SetActiveCrosshair(false);
        }
    }

    public void ResumeGame()
    {
        if (isGameOver || !isPaused) return;

        isPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null) pausePanel.SetActive(false);

        // KHI TIẾP TỤC GAME: HIỆN lại tâm ngắm, ẩn chuột hệ thống
        if (crosshairController != null)
        {
            crosshairController.SetActiveCrosshair(true);
        }
    }

    private void Update()
    {
        if (isGameOver) return;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void GameOver()
    {
        if (isGameOver)
        {
            return;
        }

        isGameOver = true;
        isPaused = false;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        Time.timeScale = 0f;

        // KHI GAME OVER: Ẩn tâm ngắm tùy chỉnh, HIỆN con trỏ chuột để bấm Restart/Menu
        if (crosshairController != null)
        {
            crosshairController.SetActiveCrosshair(false);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenuScene");
    }
}
