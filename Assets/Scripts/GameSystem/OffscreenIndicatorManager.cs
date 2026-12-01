using System.Collections.Generic;
using UnityEngine;

public class OffscreenIndicatorManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private OffscreenIndicatorUI indicatorPrefab;
    [SerializeField] private Camera targetCamera;

    [Header("Screen Padding (0.0 -> 0.4)")]
    [Tooltip("Lề ngang chừa ra từ mép trái/phải màn hình.")]
    [Range(0.02f, 0.25f)]
    [SerializeField] private float edgePaddingX = 0.06f;

    [Tooltip("Lề dọc chừa ra từ mép trên/dưới để tránh đè lên Thanh Máu, BossTimerHUD và Thanh EXP.")]
    [Range(0.02f, 0.25f)]
    [SerializeField] private float edgePaddingY = 0.11f;

    [Tooltip("Khoảng đệm vào trong màn hình: mục tiêu lọt vào trong khung này sẽ tự ẩn mũi tên.")]
    [Range(0f, 0.1f)]
    [SerializeField] private float onScreenMargin = 0.02f;

    [Header("Behavior")]
    [Tooltip("Tự động ẩn toàn bộ mũi tên khi Time.timeScale == 0 (Pause, chọn thẻ Upgrade, GameOver, Victory).")]
    [SerializeField] private bool hideWhenPaused = true;

    private readonly Dictionary<OffscreenTarget, OffscreenIndicatorUI> indicators =
        new Dictionary<OffscreenTarget, OffscreenIndicatorUI>();

    private RectTransform containerRect;
    private Canvas rootCanvas;

    private void Awake()
    {
        containerRect = GetComponent<RectTransform>();
        rootCanvas = GetComponentInParent<Canvas>();

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
    }

    private void OnEnable()
    {
        OffscreenTarget.OnTargetRegistered += HandleTargetRegistered;
        OffscreenTarget.OnTargetUnregistered += HandleTargetUnregistered;

        // Đăng ký các mục tiêu đã bật sẵn trước khi Manager chạy
        for (int i = 0; i < OffscreenTarget.ActiveTargets.Count; i++)
        {
            HandleTargetRegistered(OffscreenTarget.ActiveTargets[i]);
        }
    }

    private void OnDisable()
    {
        OffscreenTarget.OnTargetRegistered -= HandleTargetRegistered;
        OffscreenTarget.OnTargetUnregistered -= HandleTargetUnregistered;
        ClearAllIndicators();
    }

    private void HandleTargetRegistered(OffscreenTarget target)
    {
        if (target == null || indicatorPrefab == null || indicators.ContainsKey(target)) return;

        OffscreenIndicatorUI ui = Instantiate(indicatorPrefab, containerRect);
        ui.Setup(target);
        ui.SetVisible(false);
        indicators.Add(target, ui);
    }

    private void HandleTargetUnregistered(OffscreenTarget target)
    {
        if (target == null) return;

        if (indicators.TryGetValue(target, out OffscreenIndicatorUI ui))
        {
            if (ui != null) Destroy(ui.gameObject);
            indicators.Remove(target);
        }
    }

    private void ClearAllIndicators()
    {
        foreach (var kvp in indicators)
        {
            if (kvp.Value != null) Destroy(kvp.Value.gameObject);
        }
        indicators.Clear();
    }

    private void LateUpdate()
    {
        if (indicators.Count == 0) return;

        if (targetCamera == null) targetCamera = Camera.main;
        if (targetCamera == null || rootCanvas == null) return;

        bool paused = hideWhenPaused && Time.timeScale <= 0f;
        Camera uiCamera = rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : rootCanvas.worldCamera;

        float halfW = 0.5f - edgePaddingX;
        float halfH = 0.5f - edgePaddingY;

        foreach (var kvp in indicators)
        {
            OffscreenTarget target = kvp.Key;
            OffscreenIndicatorUI ui = kvp.Value;

            if (target == null || ui == null) continue;

            if (paused)
            {
                ui.SetVisible(false);
                continue;
            }

            Vector3 vp = targetCamera.WorldToViewportPoint(target.TargetPosition);

            // Xử lý an toàn nếu mục tiêu lọt ra sau camera
            if (vp.z < 0f)
            {
                vp.x = 1f - vp.x;
                vp.y = 1f - vp.y;
            }

            bool isOnScreen = vp.z > 0f &&
                              vp.x >= onScreenMargin && vp.x <= 1f - onScreenMargin &&
                              vp.y >= onScreenMargin && vp.y <= 1f - onScreenMargin;

            if (isOnScreen)
            {
                ui.SetVisible(false);
                continue;
            }

            // Chiếu tia từ tâm màn hình (0.5, 0.5) ra mép khung hình đã chừa lề
            Vector2 dir = new Vector2(vp.x - 0.5f, vp.y - 0.5f);
            float angleDeg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            float absX = Mathf.Abs(dir.x);
            float absY = Mathf.Abs(dir.y);
            float scale = 1f;

            if (absX > 0.0001f || absY > 0.0001f)
            {
                float scaleX = absX > 0.0001f ? halfW / absX : float.MaxValue;
                float scaleY = absY > 0.0001f ? halfH / absY : float.MaxValue;
                scale = Mathf.Min(scaleX, scaleY);
            }

            Vector2 clampedVp = new Vector2(0.5f + dir.x * scale, 0.5f + dir.y * scale);
            Vector2 screenPos = new Vector2(clampedVp.x * Screen.width, clampedVp.y * Screen.height);

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(containerRect, screenPos, uiCamera, out Vector2 localPos))
            {
                ui.SetVisible(true);
                ui.UpdateTransform(localPos, angleDeg);
            }
        }
    }
}
