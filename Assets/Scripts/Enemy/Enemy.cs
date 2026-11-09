using UnityEngine;

public class Enemy : MonoBehaviour
{
    public string enemyType = "Goblin";
    public int damage = 25;

    void Start()
    {
        Debug.Log("Enemy:" + enemyType);
        Debug.Log("Damage:" + damage);
    }

    void Update()
    {
        
    }

    // Xử lý va chạm cứng (Khi Collider KHÔNG bật "Is Trigger")
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
                Debug.Log("Enemy đã chạm và gây " + damage + " sát thương cho Player!");
            }
        }
    }

    /* 
    // LƯU Ý: Nếu Collider của Enemy hoặc Player bật "Is Trigger", 
    // hãy sử dụng hàm OnTriggerEnter2D thay thế:
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
                Debug.Log("Enemy đã chạm (Trigger) và gây " + damage + " sát thương cho Player!");
            }
        }
    }
    */
}