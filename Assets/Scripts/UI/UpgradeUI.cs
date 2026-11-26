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

    private int pendingUpgrades = 0;
    private bool isShowingUpgrade = false;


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
    public void ShowUpgradeOptions(List<UpgradeOffer> offers)
    {
        if (upgradePanel == null || offers == null || offers.Count == 0) return;

        upgradePanel.SetActive(true);

        for (int i = 0; i < cards.Length; i++)
        {
            if (i < offers.Count)
            {
                cards[i].cardButton.gameObject.SetActive(true);
                UpgradeOffer currentOffer = offers[i];
                UpgradeData data = currentOffer.upgradeData;
                UpgradeRarity rarity = currentOffer.rarity;

                if (cards[i].nameText != null)
                    cards[i].nameText.text = data.UpgradeName;

                if (cards[i].levelText != null)
                {
                    cards[i].levelText.text = GetRarityDisplayName(rarity);
                    cards[i].levelText.color = GetRarityColor(rarity);
                }

                if (cards[i].iconImage != null)
                {
                    cards[i].iconImage.sprite = data.GetIconForRarity(rarity);
                    cards[i].iconImage.preserveAspect = true;
                }

                if (cards[i].descriptionText != null)
                {
                    cards[i].descriptionText.text = data.GetFormattedDescription(rarity);
                }


                cards[i].cardButton.onClick.RemoveAllListeners();
                cards[i].cardButton.onClick.AddListener(() => OnCardSelected(currentOffer));
            }
            else
            {
                cards[i].cardButton.gameObject.SetActive(false);
            }
        }
    }

    public void EnqueueLevelUpUpgrade()
    {
        pendingUpgrades++;

        if (!isShowingUpgrade)
        {
            ShowNextPendingUpgrade();
        }
    }

    private void ShowNextPendingUpgrade()
    {
        if (pendingUpgrades <= 0 || UpgradeManager.Instance == null)
        {
            CloseUpgradePanel();
            return;
        }

        List<UpgradeOffer> choices = UpgradeManager.Instance.GetRandomUpgradeOffers(3);
        if (choices == null || choices.Count == 0)
        {
            pendingUpgrades = 0;
            CloseUpgradePanel();
            return;
        }

        pendingUpgrades--;
        isShowingUpgrade = true;
        Time.timeScale = 0f;
        ShowUpgradeOptions(choices);
    }
    private void OnCardSelected(UpgradeOffer selectedOffer)
    {
        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.ApplyUpgrade(selectedOffer);
        }

        // Nếu vẫn còn lượt lên cấp đang chờ -> hiện tiếp bộ 3 thẻ mới ngay lập tức
        if (pendingUpgrades > 0)
        {
            ShowNextPendingUpgrade();
        }
        else
        {
            CloseUpgradePanel();
        }
    }

    private void CloseUpgradePanel()
    {
        isShowingUpgrade = false;
        if (upgradePanel != null)
        {
            upgradePanel.SetActive(false);
        }
        Time.timeScale = 1f;
    }

    private string GetRarityDisplayName(UpgradeRarity rarity)
    {
        switch (rarity)
        {
            case UpgradeRarity.Common: return "Common";
            case UpgradeRarity.Rare: return "Rare";
            case UpgradeRarity.Epic: return "Epic";
            case UpgradeRarity.Legendary: return "Legendary";
            case UpgradeRarity.Heroic: return "Heroic";
            default: return "";
        }
    }

    private Color GetRarityColor(UpgradeRarity rarity)
    {
        switch (rarity)
        {
            case UpgradeRarity.Common: return Color.white;                         // Trắng
            case UpgradeRarity.Rare: return new Color(0.2f, 0.8f, 1f);         // Xanh lam sáng
            case UpgradeRarity.Epic: return new Color(0.75f, 0.3f, 1f);        // Tím
            case UpgradeRarity.Legendary: return new Color(1f, 0.8f, 0.1f);         // Vàng kim
            case UpgradeRarity.Heroic: return new Color(1f, 0.3f, 0.3f);         // Đỏ rực
            default: return Color.white;
        }
    }

}
