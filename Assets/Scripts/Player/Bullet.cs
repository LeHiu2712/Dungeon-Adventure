using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private int damage = 15;
    [SerializeField] private float lifeTime = 3f;

    private float currentSpeed;
    private int critTier = 0;
    private bool hasHit = false;

    void Awake()
    {
        currentSpeed = speed;
    }

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(Vector3.right * currentSpeed * Time.deltaTime);
    }

    /// <summary>
    /// Khởi tạo sát thương, bậc chí mạng và hệ số tốc độ bay từ PlayerClickAttack
    /// </summary>
    public void Initialize(int newDamage, int newCritTier = 0, float speedMultiplier = 1f)
    {
        damage = newDamage;
        critTier = newCritTier;
        currentSpeed = speed * speedMultiplier;
    }

    // Giữ lại hàm cũ để tương thích nếu có script khác gọi tới
    public void SetDamage(int newDamage, int newCritTier = 0)
    {
        damage = newDamage;
        critTier = newCritTier;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit) return;
        
        if (collision.TryGetComponent<HealingCrystal>(out var crystal))
        {
            hasHit = true;
            crystal.TakeDamage(damage, critTier);
            Destroy(gameObject);
            return;
        }

        // 1. Va chạm Wall
        if (collision.CompareTag("Wall"))
        {
            hasHit = true;
            Destroy(gameObject);
            return;
        }

        // 2. Va chạm Enemy
        if (collision.CompareTag("Enemy"))
        {
            hasHit = true;

            EnemyHealth enemyHealth = collision.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage, critTier);
            }

            Destroy(gameObject);
            return;
        }

        // 3. Va chạm Boss
        if (collision.CompareTag("Boss"))
        {
            hasHit = true;

            BossHealth bossHealth = collision.GetComponent<BossHealth>();
            if (bossHealth != null)
            {
                bossHealth.TakeDamage(damage, critTier);
            }

            Destroy(gameObject);
            return;
        }

    }
}
