using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenePortal : MonoBehaviour
{
    [SerializeField] private string targetSceneName = "Level1";
    [SerializeField] private SaveLoadUI saveLoadUI;

    private bool isTransitioning;

    private void Awake()
    {
        if (saveLoadUI == null)
            saveLoadUI = FindFirstObjectByType<SaveLoadUI>();
    }

    public void EnterScene()
    {
        if (isTransitioning) return;
        isTransitioning = true;

        // Chốt lưu toàn bộ nâng cấp vĩnh viễn / Gold trước khi vào Level1
        if (saveLoadUI != null)
            saveLoadUI.SaveGame();

        Time.timeScale = 1f;
        SceneManager.LoadScene(targetSceneName);
    }
}
