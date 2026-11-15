using UnityEngine;
using UnityEngine.UI;

public class CrosshairController : MonoBehaviour
{
    private RectTransform rectTransform;
    private Canvas canvas;
    private RectTransform canvasRectTransform;

    private bool isPlaying = true; // Theo dõi trạng thái có đang hiển thị tâm ngắm hay không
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
                out Vector2 localPoint
            );
            rectTransform.anchoredPosition = localPoint;
        }
    }
}