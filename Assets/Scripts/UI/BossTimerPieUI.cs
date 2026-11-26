using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossTimerPieUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private Image pieFillImage;
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private RectTransform clockContainer;

    [Header("Display Settings")]
    [SerializeField] private string waitingLabel = "Boss Arrive in:";
    [SerializeField] private string bossArrivedLabel = "BOSS ARRIVED!";
    [Tooltip("True = Đầy dần từ 0% -> 100%. False = Cạn dần từ 100% -> 0%.")]
    [SerializeField] private bool fillUpMode = true;
    [SerializeField] private string levelClearedLabel = "LEVEL CLEARED!";
    [SerializeField] private Color clearedColor = new Color(0.20f, 0.85f, 0.45f, 1f);

    [Header("Suspense Visuals (Hiệu ứng hồi hộp)")]
    [SerializeField] private Color earlyColor = new Color(0.95f, 0.80f, 0.20f, 1f); // Vàng ấm
    [SerializeField] private Color midColor = new Color(0.95f, 0.45f, 0.15f, 1f);   // Cam
    [SerializeField] private Color dangerColor = new Color(0.90f, 0.15f, 0.15f, 1f);// Đỏ nguy hiểm
    [Range(0.5f, 0.95f)]
    [SerializeField] private float dangerThreshold = 0.75f;
    [SerializeField] private float pulseSpeed = 6f;
    [SerializeField] private float pulseScaleAmount = 0.08f;

    private Vector3 originalClockScale = Vector3.one;

    private void Awake()
    {
        if (enemySpawner == null)
        {
            enemySpawner = FindFirstObjectByType<EnemySpawner>();
        }

        if (clockContainer != null)
        {
            originalClockScale = clockContainer.localScale;
        }
    }

    private void Start()
    {
        if (statusText != null)
        {
            statusText.text = waitingLabel;
        }

        if (pieFillImage != null)
        {
            pieFillImage.type = Image.Type.Filled;
            pieFillImage.fillMethod = Image.FillMethod.Radial360;
            pieFillImage.fillOrigin = (int)Image.Origin360.Top;
            pieFillImage.fillClockwise = true;
        }
    }

    private void Update()
    {
        if (enemySpawner == null || !enemySpawner.IsBossTimerEnabled)
        {
            gameObject.SetActive(false);
            return;
        }

        float progress = enemySpawner.BossArrivalProgress;

        if (enemySpawner.IsLevelCleared)
        {
            if (pieFillImage != null)
            {
                pieFillImage.fillAmount = 1f;
                pieFillImage.color = clearedColor;
            }
            if (statusText != null)
            {
                statusText.text = levelClearedLabel;
                statusText.color = clearedColor;
            }
            if (clockContainer != null)
            {
                clockContainer.localScale = originalClockScale;
            }
            return;
        }

        if (enemySpawner.HasBossSpawned)
        {
            HandleBossArrivedVisual();
            return;
        }

        // 1. Cập nhật độ đầy hình Pie (không hiện số giây)
        if (pieFillImage != null)
        {
            pieFillImage.fillAmount = fillUpMode ? progress : (1f - progress);
            pieFillImage.color = EvaluateSuspenseColor(progress);
        }

        if (statusText != null)
        {
            statusText.text = waitingLabel;
        }

        // 2. Tạo nhịp đập hồi hộp khi gần đến lúc Boss xuất hiện (> 75%)
        if (clockContainer != null)
        {
            if (progress >= dangerThreshold)
            {
                float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseScaleAmount;
                clockContainer.localScale = originalClockScale * pulse;
            }
            else
            {
                clockContainer.localScale = originalClockScale;
            }
        }
    }

    private void HandleBossArrivedVisual()
    {
        if (pieFillImage != null)
        {
            pieFillImage.fillAmount = 1f;
            pieFillImage.color = dangerColor;
        }

        if (statusText != null)
        {
            statusText.text = bossArrivedLabel;
            statusText.color = dangerColor;
        }

        if (clockContainer != null)
        {
            float pulse = 1f + Mathf.Sin(Time.time * (pulseSpeed * 1.2f)) * (pulseScaleAmount * 1.1f);
            clockContainer.localScale = originalClockScale * pulse;
        }
    }

    private Color EvaluateSuspenseColor(float progress)
    {
        if (progress < 0.5f)
        {
            return Color.Lerp(earlyColor, midColor, progress * 2f);
        }
        return Color.Lerp(midColor, dangerColor, (progress - 0.5f) * 2f);
    }
}
