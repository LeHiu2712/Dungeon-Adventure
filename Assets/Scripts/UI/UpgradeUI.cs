using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro; // Dùng TextMeshPro (chuẩn của Unity 6)

public class UpgradeUI : MonoBehaviour
{
    public static UpgradeUI Instance;

    [Header("UI Panel")]
    [Tooltip("Panel chính chứa 3 thẻ nâng cấp (mặc định sẽ ẩn đi).")]
    [SerializeField] private GameObject upgradePanel;

    [System.Serializable]
    public class UpgradeCardUI
    {
        public Button cardButton;
        public Image iconImage;
        public TextMeshProUGUI nameText;
        public TextMeshProUGUI descriptionText;
        public TextMeshProUGUI levelText;
    }

    [Header("3 Thẻ Nâng Cấp trên Màn Hình")]
    [SerializeField] private UpgradeCardUI[] cards = new UpgradeCardUI[3];

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        // Đảm bảo bảng chọn nâng cấp ẩn đi khi mới vào game
        if (upgradePanel != null)
        {
            upgradePanel.SetActive(false);
        }

        // Cấu hình giữ tỷ lệ vuông 1:1 cho tất cả Icon ngay từ đầu
        SetupSquareIcons();
    }

    /// <summary>
    /// Tự động cấu hình Preserve Aspect và AspectRatioFitter (1:1) cho từng Icon
    /// </summary>
    private void SetupSquareIcons()
    {
        foreach (var card in cards)
        {
            if (card.iconImage != null)
            {
                card.iconImage.preserveAspect = true;

                AspectRatioFitter fitter = card.iconImage.GetComponent<AspectRatioFitter>();
                if (fitter == null)
                {
                    fitter = card.iconImage.gameObject.AddComponent<AspectRatioFitter>();
                }

                fitter.aspectMode = AspectRatioFitter.AspectMode.HeightControlsWidth;
                fitter.aspectRatio = 1f;
            }
        }
    }

    /// <summary>
    /// Hàm mở bảng nâng cấp và hiển thị danh sách 3 lựa chọn
    /// </summary>
    public void ShowUpgradeOptions(List<UpgradeData> options)
    {
        if (upgradePanel == null || options == null || options.Count == 0) return;

        upgradePanel.SetActive(true);

        for (int i = 0; i < cards.Length; i++)
        {
            if (i < options.Count)
            {
                cards[i].cardButton.gameObject.SetActive(true);
                UpgradeData data = options[i];

                // Lấy cấp độ tiếp theo của nâng cấp này từ UpgradeManager
                int nextLevel = UpgradeManager.Instance.GetNextLevel(data.UpgradeID);

                // Cập nhật UI cho từng thẻ
                if (cards[i].nameText != null)
                    cards[i].nameText.text = data.UpgradeName;

                if (cards[i].levelText != null)
                    cards[i].levelText.text = $"Lv. {nextLevel}";

                if (cards[i].iconImage != null)
                {
                    cards[i].iconImage.sprite = data.GetIconForLevel(nextLevel);
                    cards[i].iconImage.preserveAspect = true;
                }

                if (cards[i].descriptionText != null)
                {
                    string desc = "";
                    foreach (var lvl in data.UpgradeLevels)
                    {
                        if (lvl.level == nextLevel)
                        {
                            desc = lvl.description;
                            break;
                        }
                    }
                    cards[i].descriptionText.text = desc;
                }

                // Xóa sự kiện click cũ và gán sự kiện chọn thẻ mới
                cards[i].cardButton.onClick.RemoveAllListeners();
                cards[i].cardButton.onClick.AddListener(() => OnCardSelected(data, nextLevel));
            }
            else
            {
                cards[i].cardButton.gameObject.SetActive(false);
            }
        }
    }

    /// <summary>
    /// Xử lý khi người chơi bấm chọn 1 trong 3 thẻ
    /// </summary>
    private void OnCardSelected(UpgradeData selectedUpgrade, int newLevel)
    {
        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.ApplyUpgrade(selectedUpgrade, newLevel);
        }

        if (upgradePanel != null)
        {
            upgradePanel.SetActive(false);
        }

        Time.timeScale = 1f;
    }
}
