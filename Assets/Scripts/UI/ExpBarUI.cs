using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ExpBarUI : MonoBehaviour
{
    [Header("Legacy Slider (Giữ tương thích cho team)")]
    [SerializeField] private Slider expSlider;

    [Header("Custom Sliced Bar (Mới)")]
    [SerializeField] private RectMask2D fillMask; // Kéo FillMask vào đây

    [Header("Text References")]
    [SerializeField] private TextMeshProUGUI expText;
    [SerializeField] private TextMeshProUGUI levelText;

    [Header("Player Reference")]
    [SerializeField] private PlayerExperience playerExp;

    private RectTransform maskRectTransform;

    void Start()
    {
        if (fillMask != null)
        {
            maskRectTransform = fillMask.GetComponent<RectTransform>();
        }

        if (playerExp == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerExp = player.GetComponent<PlayerExperience>();
            }
        }
    }

    void Update()
    {
        if (playerExp != null)
        {
            int currentLevel = playerExp.GetCurrentLevel();
            int currentExp = playerExp.GetCurrentExp();
            int maxExpNeeded = playerExp.GetExpNeededForNextLevel();

            // 1A. Cập nhật Slider cũ (nếu có gán)
            if (expSlider != null)
            {
                expSlider.minValue = 0;
                expSlider.maxValue = maxExpNeeded;
                expSlider.value = currentExp;
            }

            // 1B. Cập nhật thanh Sliced + RectMask2D mới (cắt từ phải sang trái, không làm méo 9-slice)
            if (fillMask != null && maskRectTransform != null)
            {
                float ratio = (maxExpNeeded > 0) ? Mathf.Clamp01((float)currentExp / maxExpNeeded) : 0f;
                float totalWidth = maskRectTransform.rect.width;

                // padding = Vector4(Left, Bottom, Right, Top) -> tăng Right padding để che phần chưa đầy
                fillMask.padding = new Vector4(0f, 0f, totalWidth * (1f - ratio), 0f);
            }

            // 2. Cập nhật chữ hiển thị số EXP
            if (expText != null)
            {
                expText.text = "Exp: " + currentExp + " / " + maxExpNeeded;
            }

            // 3. Cập nhật chữ hiển thị Level
            if (levelText != null)
            {
                levelText.text = "Lv: " + currentLevel;
            }
        }
    }
}
