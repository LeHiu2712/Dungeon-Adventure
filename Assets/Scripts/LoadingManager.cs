using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using TMPro; // Sử dụng thư viện này nếu bạn dùng TextMeshPro, nếu dùng Text thường thì xóa dòng này và đổi sang UnityEngine.UI.Text

public class LoadingManager : MonoBehaviour
{
    public GameObject loadingCanvas;
    public Slider progressBar;
    
    [Header("UI Text Components")]
    public TMP_Text percentText; // Hoặc kiểu Text nếu dùng UI Text thường
    public TMP_Text loadingText;

    public void LoadGameScene(string sceneName)
    {
        StartCoroutine(LoadSceneAsync(sceneName));
    }

    IEnumerator LoadSceneAsync(string sceneName)
    {
        loadingCanvas.SetActive(true);

        // Bắt đầu hiệu ứng nhấp nháy chữ Loading
        StartCoroutine(BlinkLoadingText());

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            // operation.progress đạt tối đa 0.9 trước khi chuyển scene
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            
            if (progressBar != null)
            {
                progressBar.value = progress;
            }

            if (percentText != null)
            {
                percentText.text = (progress * 100f).ToString("F0") + "%";
            }

            if (operation.progress >= 0.9f)
            {
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }

    IEnumerator BlinkLoadingText()
    {
        string baseText = "Loading";
        int dotCount = 0;

        while (true)
        {
            dotCount = (dotCount + 1) % 4;
            string dots = new string('.', dotCount);
            
            if (loadingText != null)
            {
                loadingText.text = baseText + dots;
            }

            yield return new WaitForSeconds(0.5f); // Tốc độ nhấp nháy (0.5 giây)
        }
    }
}