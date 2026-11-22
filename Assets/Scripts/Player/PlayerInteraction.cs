using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Combat Collision")]
    [SerializeField] private int attackDamage = 10;

    [Header("EXP & Pickup Settings")]
    [SerializeField] private int expPerGem = 25; // Giá trị dự phòng nếu vật phẩm không gắn script ExpOrb
    [SerializeField] private float basePickupRange = 1f; // Bán kính hút EXP gốc
    [SerializeField] private float orbMagnetSpeed = 10f;   // Tốc độ hút orb về phía Player

    private float currentPickupRange;
    private float totalPickupRangeBonusPercent = 0f;

    private PlayerExperience playerExp;

    void Awake()
    {
        currentPickupRange = basePickupRange;

        playerExp = GetComponent<PlayerExperience>();
        if (playerExp == null)
        {
            Debug.LogWarning("Không tìm thấy component PlayerExperience trên Player!");
        }
    }

    void Update()
    {
        AttractNearbyOrbs();
    }

    // Quét và hút các ExpOrb / Gem trong bán kính currentPickupRange
    private void AttractNearbyOrbs()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, currentPickupRange);
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].CompareTag("Gem"))
            {
                ExpOrb orb = hits[i].GetComponent<ExpOrb>();
                // Chỉ hút khi hạt đã hoàn thành hiệu ứng nảy văng ra (toss)
                if (orb != null && !orb.CanBePickedUp) continue;

                hits[i].transform.position = Vector3.MoveTowards(
                    hits[i].transform.position,
                    transform.position,
                    orbMagnetSpeed * Time.deltaTime
                );
            }
        }
    }

    // Hàm nhận nâng cấp tăng Pickup Range (cộng dồn % từ chỉ số gốc)
    public void ApplyPickupRangeUpgrade(float percentBonus)
    {
        totalPickupRangeBonusPercent += percentBonus;
        currentPickupRange = basePickupRange * (1f + totalPickupRangeBonusPercent / 100f);
        Debug.Log($"[Scholar's Wisdom] Pickup Range +{percentBonus}% (Total: +{totalPickupRangeBonusPercent}%) -> Range: {currentPickupRange:F2}");
    }

    public float GetCurrentPickupRange() => currentPickupRange;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            Debug.Log("Hit: " + collision.gameObject.name);
        }
        else if (collision.gameObject.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth = collision.gameObject.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(attackDamage);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Gem"))
        {
            ExpOrb orb = collision.GetComponent<ExpOrb>();

            // Nếu hạt đang trong hiệu ứng nảy (toss) thì chưa cho nhặt ngay
            if (orb != null && !orb.CanBePickedUp) return;

            // Lấy lượng EXP động từ ExpOrb, nếu không có thì dùng giá trị mặc định expPerGem
            int gainedExp = (orb != null) ? orb.ExpValue : expPerGem;

            if (playerExp != null)
            {
                playerExp.GainExperience(gainedExp);
            }

            Destroy(collision.gameObject);
        }
    }

    // Vẽ vòng tròn tầm nhặt trong Scene View để dễ căn chỉnh thông số
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        float displayRange = Application.isPlaying ? currentPickupRange : basePickupRange;
        Gizmos.DrawWireSphere(transform.position, displayRange);
    }
}
