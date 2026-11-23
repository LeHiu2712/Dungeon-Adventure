using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeHudSlot : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI modifierText;

    /// <summary>
    /// Khởi tạo ô hiển thị lần đầu với Icon cấp Common
    /// </summary>
    public void Setup(Sprite commonIcon, float initialPercent)
    {
        if (iconImage != null)
        {
            iconImage.sprite = commonIcon;
            iconImage.preserveAspect = true;
        }

        UpdateModifier(initialPercent);
    }

    /// <summary>
    /// Cập nhật tổng phần trăm khi người chơi nhặt thêm thẻ cùng loại
    /// </summary>
    public void UpdateModifier(float totalPercent)
    {
        if (modifierText != null)
        {
            // Định dạng số nguyên gọn gàng (VD: +10%, +45%, +120%)
            modifierText.text = $"+{Mathf.RoundToInt(totalPercent)}%";
        }
    }
}
