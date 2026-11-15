using UnityEngine;
using UnityEngine.UI;
using TMPro; // Thư viện TextMeshPro (nếu dùng Text thường thì đổi thành using UnityEngine.UI;)

public class ExpBarUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Slider expSlider;          // Kéo thanh ExpBar vào đây
    [SerializeField] private TextMeshProUGUI expText;    // Kéo Text hiển thị số EXP vào đây (ví dụ: 50/100)
    [SerializeField] private TextMeshProUGUI levelText;  // Kéo Text hiển thị Level vào đây (ví dụ: Lv. 1)

    [Header("Player Reference")]
    [SerializeField] private PlayerExperience playerExp; // Kéo Player vào đây

    void Start()
    {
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

            // 1. Cập nhật thanh Slider
            if (expSlider != null)
            {
                expSlider.minValue = 0;
                expSlider.maxValue = maxExpNeeded;
                expSlider.value = currentExp;
            }

            // 2. Cập nhật chữ hiển thị số EXP (Ví dụ: 50 / 100)
            if (expText != null)
            {
                expText.text = "Exp: " + currentExp + " / " + maxExpNeeded;
            }

            // 3. Cập nhật chữ hiển thị Level (Ví dụ: Lv. 1)
            if (levelText != null)
            {
                levelText.text = "Lv: " + currentLevel;
            }
        }
    }
}
