using Unity.VisualScripting.ReorderableList.Element_Adder_Menu;
using UnityEngine;

public class CrosshairController : MonoBehaviour
{
    private RectTransform rectTransform;
    private Canvas canvas;
    private RectTransform canvasRectTransform;

    private bool isPlaying = true; // Biến cờ để kiểm tra trạng thái chơi game

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        
        // Tìm Canvas chứa tâm ngắm này
        canvas = GetComponentInParent<Canvas>();
        if (canvas != null && isPlaying)
        {
            canvasRectTransform = canvas.GetComponent<RectTransform>();
        }

        // Ẩn con trỏ chuột hệ thống
        if (isPlaying)
        {
            Cursor.visible = false;
        }
        else{
            Cursor.visible = true;
        }
        
    }

    void Update()
    {
        if (canvas == null) return;

        Vector2 localPoint;

        // Xử lý chuyển đổi vị trí chuột tùy thuộc vào Render Mode của Canvas
        if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            // Nếu Canvas là Screen Space - Overlay, gán trực tiếp tọa độ màn hình
            rectTransform.position = Input.mousePosition;
        }
        else
        {
            // Nếu Canvas là Screen Space - Camera hoặc World Space
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRectTransform,
                Input.mousePosition,
                canvas.worldCamera,
                out localPoint
            );
            rectTransform.anchoredPosition = localPoint;
        }
    }
}