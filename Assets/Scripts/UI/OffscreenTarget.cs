using System;
using System.Collections.Generic;
using UnityEngine;

public class OffscreenTarget : MonoBehaviour
{
    public static readonly List<OffscreenTarget> ActiveTargets = new List<OffscreenTarget>();
    public static event Action<OffscreenTarget> OnTargetRegistered;
    public static event Action<OffscreenTarget> OnTargetUnregistered;

    [Header("Indicator Visual")]
    [Tooltip("Icon đại diện hiển thị ở tâm mũi tên (VD: đầu lâu cho Boss, cổng/rune cho Altar).")]
    [SerializeField] private Sprite iconSprite;

    [Tooltip("Màu mũi tên chỉ hướng (VD: Đỏ cho Boss, Xanh ngọc/Vàng cho Altar).")]
    [SerializeField] private Color arrowColor = Color.red;

    [Tooltip("Màu tint của Icon (để Trắng để giữ nguyên màu gốc của Sprite).")]
    [SerializeField] private Color iconColor = Color.white;

    [Tooltip("Dịch điểm neo theo trục Y nếu tâm sprite bị lệch chân.")]
    [SerializeField] private Vector3 worldOffset = Vector3.zero;

    public Sprite IconSprite => iconSprite;
    public Color ArrowColor => arrowColor;
    public Color IconColor => iconColor;
    public Vector3 TargetPosition => transform.position + worldOffset;

    private void OnEnable()
    {
        if (!ActiveTargets.Contains(this))
        {
            ActiveTargets.Add(this);
            OnTargetRegistered?.Invoke(this);
        }
    }

    private void OnDisable()
    {
        if (ActiveTargets.Remove(this))
        {
            OnTargetUnregistered?.Invoke(this);
        }
    }
}
