using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    [SerializeField] private int attackDamage = 25; // Lượng sát thương gây ra cho Player

    // Xử lý va chạm cứng khi Enemy chạm vào Player (Collider KHÔNG bật Is Trigger)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            
            if (playerHealth != null)
            {
                // Gọi hàm TakeDamage từ script PlayerHealth của bạn để trừ máu và destroy khi hết máu
                playerHealth.TakeDamage(attackDamage);
                Debug.Log("Enemy đã chạm và gây " + attackDamage + " sát thương cho Player!");
            }
        }
    }

    /* 
    // LƯU Ý: Nếu Collider của Enemy hoặc Player được bật "Is Trigger", 
    // hãy xóa hoặc ẩn hàm OnCollisionEnter2D ở trên và dùng hàm OnTriggerEnter2D dưới đây:
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(attackDamage);
                Debug.Log("Enemy đã chạm (Trigger) và gây " + attackDamage + " sát thương cho Player!");
            }
        }
    }
    */
}
