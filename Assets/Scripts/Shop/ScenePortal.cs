using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class ScenePortal : MonoBehaviour
{
    [Header("Destination")]
    [SerializeField] private string targetSceneName = "Level1";

    [Header("Save Behavior")]
    [Tooltip("Bật ở HomeScene để chốt lưu nâng cấp vĩnh viễn trước khi vào Level 1. Tắt ở các màn Level 1 -> Level 4.")]
    [SerializeField] private bool savePermanentDataOnEnter = true;
    [SerializeField] private SaveLoadUI saveLoadUI;
    [Tooltip("Bật ở Altar trong Level 1 -> Level 4 để giữ nguyên sức mạnh sang màn sau. Tắt ở HomeScene.")]
    [SerializeField] private bool preserveRunStateOnEnter = false;

    [Header("Events")]
    public UnityEvent onBeforeSceneLoad;

    private bool isTransitioning;

    private void Awake()
    {
        if (saveLoadUI == null)
            saveLoadUI = FindFirstObjectByType<SaveLoadUI>();
    }

    public void EnterScene()
    {
        if (isTransitioning) return;

        if (string.IsNullOrWhiteSpace(targetSceneName) || !Application.CanStreamedLevelBeLoaded(targetSceneName))
        {
            Debug.LogError($"[ScenePortal] Không thể tải Scene '{targetSceneName}'! Hãy kiểm tra lại tên Scene và Build Settings.");
            return;
        }

        isTransitioning = true;

        if (savePermanentDataOnEnter && saveLoadUI != null)
        {
            saveLoadUI.SaveGame();
        }

        onBeforeSceneLoad?.Invoke();

        Time.timeScale = 1f;
        Debug.Log($"<color=cyan>[ScenePortal]</color> Đang dịch chuyển sang Scene: {targetSceneName}");

        if (preserveRunStateOnEnter && PersistentGameManager.Instance != null)
        {
            PersistentGameManager.Instance.CaptureCurrentRunState();
        }
        else if (!preserveRunStateOnEnter && PersistentGameManager.Instance != null)
        {
            // Rời HomeScene bắt đầu lượt Run mới -> đảm bảo xóa sạch dữ liệu Run cũ
            PersistentGameManager.Instance.ClearRunState();
        }

        SceneManager.LoadScene(targetSceneName);
    }
}
