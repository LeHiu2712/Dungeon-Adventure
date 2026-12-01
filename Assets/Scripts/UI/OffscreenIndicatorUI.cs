using UnityEngine;
using UnityEngine.UI;

public class OffscreenIndicatorUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image iconImage;
    [SerializeField] private RectTransform arrowPivot;
    [SerializeField] private Image arrowImage;

    [Header("Rotation")]
    [Tooltip("Để 0 nếu sprite mũi tên gốc chỉ sang Phải (+X). Để -90 nếu chỉ lên Trên (+Y).")]
    [SerializeField] private float arrowAngleOffset = -90f;

    private RectTransform rectTransform;

    public RectTransform RectTransform
    {
        get
        {
            if (rectTransform == null) rectTransform = GetComponent<RectTransform>();
            return rectTransform;
        }
    }

    public void Setup(OffscreenTarget target)
    {
        if (iconImage != null)
        {
            iconImage.sprite = target.IconSprite;
            iconImage.color = target.IconColor;
            iconImage.preserveAspect = true;
            iconImage.raycastTarget = false;
        }

        if (arrowImage != null)
        {
            arrowImage.color = target.ArrowColor;
            arrowImage.raycastTarget = false;
        }
    }

    public void UpdateTransform(Vector2 anchoredPos, float angleDeg)
    {
        RectTransform.anchoredPosition = anchoredPos;

        // Giữ Z = 0 để không bị cắt khi Canvas chạy chế độ Screen Space - Camera
        Vector3 lp = RectTransform.localPosition;
        if (lp.z != 0f)
        {
            lp.z = 0f;
            RectTransform.localPosition = lp;
        }

        if (arrowPivot != null)
        {
            arrowPivot.localRotation = Quaternion.Euler(0f, 0f, angleDeg + arrowAngleOffset);
        }
    }

    public void SetVisible(bool visible)
    {
        if (gameObject.activeSelf != visible)
        {
            gameObject.SetActive(visible);
        }
    }
}
