using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Slider healthSlider;

    [Tooltip("Tự động ẩn thanh máu khi quái còn đầy 100% máu cho gọn màn hình")]
    [SerializeField] private bool hideWhenFull = true;

    private void Awake()
    {
        if (healthSlider == null)
        {
            healthSlider = GetComponentInChildren<Slider>();
        }
    }

    public void SetMaxHealth(int maxHealth)
    {
        if (healthSlider == null) return;

        healthSlider.maxValue = maxHealth;
        healthSlider.value = maxHealth;

        if (hideWhenFull)
        {
            gameObject.SetActive(false);
        }
    }

    public void UpdateHealth(int currentHealth)
    {
        if (healthSlider == null) return;

        healthSlider.value = currentHealth;

        // Tự động bật thanh máu lên ngay khi quái nhận sát thương lần đầu
        if (hideWhenFull && !gameObject.activeSelf && currentHealth < healthSlider.maxValue)
        {
            gameObject.SetActive(true);
        }
    }

    private void LateUpdate()
    {
        // Giữ thanh máu luôn nằm ngang, không bị xoay theo quái
        transform.rotation = Quaternion.identity;

        // Chống lật ngược chiều ngang nếu sprite quái quay trái/phải bằng localScale.x
        if (transform.parent != null)
        {
            Vector3 parentScale = transform.parent.localScale;
            transform.localScale = new Vector3(
                Mathf.Sign(parentScale.x) * Mathf.Abs(transform.localScale.x),
                transform.localScale.y,
                transform.localScale.z
            );
        }
    }
}
