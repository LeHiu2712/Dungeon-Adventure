using UnityEngine;
using UnityEngine.UI;

public class CrosshairController : MonoBehaviour
{
    private RectTransform rectTransform;
    private Canvas canvas;
    private RectTransform canvasRectTransform;

    private bool isPlaying = true; // Theo dõi trạng thái có đang hiển thị tâm ngắm hay không
    private Image crosshairImage;
    private int uiLockCount = 0;

    public void PushUIMode()
    {
        uiLockCount++;
        isPlaying = false;
        UpdateCrosshairState();
    }

    public void PopUIMode()
    {
        uiLockCount = Mathf.Max(0, uiLockCount - 1);
        isPlaying = (uiLockCount == 0);
        UpdateCrosshairState();
    }

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        crosshairImage = GetComponent<Image>();

        // Đảm bảo tâm ngắm không bao giờ chặn click chuột của UI
        if (crosshairImage != null)
        {
            crosshairImage.raycastTarget = false;
        }

        canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            canvasRectTransform = canvas.GetComponent<RectTransform>();
        }

        UpdateCrosshairState();
    }

    void Update()
    {
        // Nếu không ở trạng thái chơi (đang pause hoặc game over) thì không cập nhật vị trí tâm ngắm
        if (!isPlaying || canvas == null) return;

        Vector2 localPoint;

        if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            rectTransform.position = Input.mousePosition;
        }
        else
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRectTransform,
                Input.mousePosition,
                canvas.worldCamera,
                out localPoint
            );
            rectTransform.anchoredPosition = localPoint;
        }
    }

    // Hàm nhận lệnh từ GameManager để bật/tắt tâm ngắm và con trỏ chuột
    public void SetActiveCrosshair(bool active)
    {
        isPlaying = active;
        UpdateCrosshairState();
    }

    private void UpdateCrosshairState()
    {
        // Ẩn/hiện hình ảnh tâm ngắm trên UI
        if (gameObject != null)
        {
            gameObject.SetActive(isPlaying);
        }

        // Nếu đang chơi (isPlaying = true) -> Ẩn chuột hệ thống để dùng tâm ngắm riêng
        // Nếu dừng chơi (isPlaying = false, tức Pause/Game Over) -> Hiện con trỏ chuột để bấm nút UI
        Cursor.visible = !isPlaying;

        if (!isPlaying)
        {
            Cursor.lockState = CursorLockMode.None; // Đảm bảo chuột không bị khóa
        }
    }
}