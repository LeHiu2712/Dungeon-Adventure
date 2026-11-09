using UnityEngine;

public class PlayerAreaAttack : MonoBehaviour
{
    [Header("Area Attack Settings")]
    [SerializeField] private float attackRange = 3f;      // Bán kính tấn công xung quanh
    [SerializeField] private int attackDamage = 10;       // Sát thương gây ra
    [SerializeField] private float attackInterval = 1.5f; // Thời gian giữa các lần đánh (giây)
    [SerializeField] private LayerMask enemyLayer;        // Layer của Enemy để tối ưu tìm kiếm

    private float attackTimer;

    void Update()
    {
        attackTimer += Time.deltaTime;

        if (attackTimer >= attackInterval)
        {
            PerformAreaAttack();
            attackTimer = 0f;
        }
    }

    void PerformAreaAttack()
    {
        // Quét tất cả collider trong vòng tròn bán kính attackRange quanh vị trí Player
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, attackRange, enemyLayer);

        foreach (Collider2D enemy in hitEnemies)
        {
            EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(attackDamage);
                Debug.Log("AOE Hit enemy: " + enemy.name);
            }
        }
    }

    // Vẽ bán kính tấn công trên Unity Editor để dễ căn chỉnh
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
