using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField]
    private int attackDamage = 10;
    
    [SerializeField]
    private int expPerGem = 25; // Lượng EXP nhận được khi nhặt 1 viên Gem (bạn có thể thay đổi tùy ý trong Inspector)

    private PlayerExperience playerExp;

    void Awake()
    {
        // Lấy component PlayerExperience nằm trên cùng đối tượng Player
        playerExp = GetComponent<PlayerExperience>();
        if (playerExp == null)
        {
            Debug.LogWarning("Không tìm thấy component PlayerExperience trên Player!");
        }
    }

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
            Debug.Log("You received a gem !");

            // Cộng kinh nghiệm cho Player khi nhặt được Gem
            if (playerExp != null)
            {
                playerExp.GainExperience(expPerGem);
            }

            // Hủy viên Gem đi sau khi nhặt
            Destroy(collision.gameObject);
        }
    }
}
