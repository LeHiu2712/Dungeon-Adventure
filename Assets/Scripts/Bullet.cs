using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private int damage = 15;
    [SerializeField] private float lifeTime = 3f; 

    private bool hasHit = false; // Biến cờ kiểm tra xem đạn đã va chạm chưa

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Nếu đạn đã chạm vật thể trước đó rồi thì bỏ qua không xử lý nữa
        if (hasHit) return;

        // 1. Nếu đạn trúng Wall (Tường) trước
        if (collision.CompareTag("Wall"))
        {
            hasHit = true; // Đánh dấu là đã chạm
            Debug.Log("Đạn đã chạm tường và bị hủy!");
            Destroy(gameObject); // Hủy ngay lập tức
            return;
        }

        // 2. Nếu đạn trúng Enemy
        if (collision.CompareTag("Enemy"))
        {
            hasHit = true; // Đánh dấu là đã chạm để tránh gây damage lần 2
            
            EnemyHealth enemyHealth = collision.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }
            
            Destroy(gameObject); // Hủy viên đạn
        }
    }
}
