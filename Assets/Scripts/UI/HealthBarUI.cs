using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [Header("Legacy Slider (Giữ tương thích cho team)")]
    [SerializeField] private Slider healthSlider;

    [Header("Custom Masked Bar (Mới)")]
    [SerializeField] private RectMask2D fillMask; // Kéo FillMask vào đây

    [Header("Text Reference")]
    [SerializeField] private TMP_Text healthText;

    private int maxHealthValue;
    private RectTransform maskRectTransform;

    private void Awake()
    {
        if (fillMask != null)
        {
            maskRectTransform = fillMask.GetComponent<RectTransform>();
        }
    }

    public void SetMaxHealth(int maxHealth)
    {
        maxHealthValue = Mathf.Max(1, maxHealth);

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealthValue;
            healthSlider.value = maxHealthValue;
        }

        UpdateMask(maxHealthValue);
        UpdateHealthText(maxHealthValue);
    }

    public void SetHealth(int currentHealth)
    {
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealthValue);

        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        UpdateMask(currentHealth);
        UpdateHealthText(currentHealth);
    }

    private void UpdateMask(int currentHealth)
    {
        if (fillMask == null) return;
        if (maskRectTransform == null) maskRectTransform = fillMask.GetComponent<RectTransform>();

        float ratio = (maxHealthValue > 0) ? Mathf.Clamp01((float)currentHealth / maxHealthValue) : 0f;
        float totalWidth = maskRectTransform.rect.width;

        // Tăng padding bên phải (z) để cắt bớt thanh đỏ khi mất máu
        fillMask.padding = new Vector4(0f, 0f, totalWidth * (1f - ratio), 0f);
    }

    private void UpdateHealthText(int currentHealth)
    {
        if (healthText != null)
        {
            healthText.SetText(
                "HP: {0:0} / {1:0}",
                (float)currentHealth,
                (float)maxHealthValue);
        }
    }
}
