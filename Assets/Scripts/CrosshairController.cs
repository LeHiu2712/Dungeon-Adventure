using UnityEngine;
using UnityEngine.UI;

public class CrosshairController : MonoBehaviour
{
    private RectTransform rectTransform;
    private Canvas canvas;
    private RectTransform canvasRectTransform;
    private Image crosshairImage;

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
    }

    void Update()
    {
        // Kiểm tra xem game có đang tạm dừng (Time.timeScale == 0) hay không
        bool isPaused = Time.timeScale == 0f;

        if (isPaused)
        {
            // Khi mở UpgradePanel / Pause: Hiện chuột hệ thống, ẩn hình tâm ngắm
            if (!Cursor.visible) Cursor.visible = true;
            if (crosshairImage != null && crosshairImage.enabled) crosshairImage.enabled = false;
            return;
        }
        else
        {
            // Khi đang chơi bình thường: Ẩn chuột hệ thống, hiện tâm ngắm
            if (Cursor.visible) Cursor.visible = false;
            if (crosshairImage != null && !crosshairImage.enabled) crosshairImage.enabled = true;
        }

        if (canvas == null) return;

        // Cập nhật vị trí tâm ngắm theo chuột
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
                out Vector2 localPoint
            );
            rectTransform.anchoredPosition = localPoint;
        }
    }
}
