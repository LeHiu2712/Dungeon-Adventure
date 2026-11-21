using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private int damage = 15;
    [SerializeField] private float lifeTime = 3f;
    private int critTier = 0;

    private bool hasHit = false; // Biến cờ kiểm tra xem đạn đã va chạm chưa

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    /// <summary>
    /// Hàm nhận sát thương thực tế được truyền từ PlayerClickAttack khi bắn đạn
    /// </summary>

    public void SetDamage(int newDamage, int newCritTier = 0)
    {
        damage = newDamage;
        critTier = newCritTier;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Nếu đạn đã chạm vật thể trước đó rồi thì bỏ qua không xử lý nữa
        if (hasHit) return;

        // 1. Nếu đạn trúng Wall (Tường) trước
        if (collision.CompareTag("Wall"))
        {
            hasHit = true;
            Debug.Log("Đạn đã chạm tường và bị hủy!");
            Destroy(gameObject);
            return;
        }

        // 2. Nếu đạn trúng Enemy (Quái thường)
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

        // 3. Nếu đạn trúng Boss
        if (collision.CompareTag("Boss"))
        {
            hasHit = true;

            BossHealth bossHealth = collision.GetComponent<BossHealth>();
            if (bossHealth != null)
            {
                bossHealth.TakeDamage(damage, critTier);
                Debug.Log("Đạn đã trúng Boss và gây " + damage + " sát thương!");
            }
            else
            {
                Debug.LogWarning("Boss không có component BossHealth!");
            }

            Destroy(gameObject);
            return;
        }
    }
}
