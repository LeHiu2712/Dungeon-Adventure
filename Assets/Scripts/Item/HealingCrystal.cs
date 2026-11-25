using System;
using System.Collections;
using UnityEngine;

public class HealingCrystal : MonoBehaviour
{
    [Header("Crystal Stats")]
    [Tooltip("Lượng máu của tinh thạch (VD: 40 HP = khoảng 2-3 phát bắn đầu trận).")]
    [SerializeField] private int maxHealth = 40;

    [Tooltip("Phần trăm Máu Tối Đa hồi cho Player khi phá vỡ tinh thạch (tự nhân với HealingMultiplier).")]
    [SerializeField] private float healMaxHealthPercent = 20f;

    [Header("Hit Shake Settings")]
    [SerializeField] private float shakeIntensity = 0.08f;
    [SerializeField] private float shakeDuration = 0.1f;

    private int currentHealth;
    private bool isDestroyed = false;
    private Vector3 basePosition;
    private Coroutine shakeCoroutine;
    private HitFlashEffect hitFlash;

    public event Action<HealingCrystal> OnCrystalDestroyed;

    private void Awake()
    {
        currentHealth = maxHealth;
        hitFlash = GetComponent<HitFlashEffect>();
    }

    private void Start()
    {
        basePosition = transform.position;
    }

    public void TakeDamage(int damage, int critTier = 0)
    {
        if (isDestroyed || damage <= 0) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        // Kích hoạt hiệu ứng lóe trắng qua Shader
        if (hitFlash != null)
        {
            hitFlash.TriggerFlash();
        }

        // Hiển thị số sát thương bay lên
        if (DamagePopupManager.Instance != null)
        {
            DamagePopupManager.Instance.ShowDamage(damage, transform.position, critTier);
        }

        if (currentHealth == 0)
        {
            Shatter();
        }
        else
        {
            PlayShake();
        }
    }

    private void PlayShake()
    {
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            transform.position = basePosition;
        }
        shakeCoroutine = StartCoroutine(ShakeRoutine());
    }

    private IEnumerator ShakeRoutine()
    {
        float elapsed = 0f;
        while (elapsed < shakeDuration)
        {
            elapsed += Time.deltaTime;
            Vector2 offset = UnityEngine.Random.insideUnitCircle * shakeIntensity;
            transform.position = basePosition + new Vector3(offset.x, offset.y, 0f);
            yield return null;
        }

        transform.position = basePosition;
        shakeCoroutine = null;
    }

    private void Shatter()
    {
        if (isDestroyed) return;
        isDestroyed = true;

        PlayerHealth playerHealth = FindFirstObjectByType<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.HealPercent(healMaxHealthPercent);
        }

        OnCrystalDestroyed?.Invoke(this);
        Destroy(gameObject);
    }
}
