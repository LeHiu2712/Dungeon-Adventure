using UnityEngine;

public class PlayerAreaAttack : MonoBehaviour
{
    [Header("Area Attack Settings")]
    [SerializeField] private float attackRange = 3f;      // Bán kính tấn công xung quanh
    [SerializeField] private int attackDamage = 10;       // Sát thương gốc trên Inspector
    [SerializeField] private float attackInterval = 1.5f; // Thời gian giữa các lần đánh (giây)
    [SerializeField] private LayerMask enemyLayer;        // Layer của Enemy để tối ưu tìm kiếm

    private int currentAttackDamage;
    private float attackTimer;

    void Awake()
    {
        currentAttackDamage = attackDamage;
    }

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
                enemyHealth.TakeDamage(currentAttackDamage);
                Debug.Log("AOE Hit enemy: " + enemy.name + " | Damage: " + currentAttackDamage);
            }
        }
    }

    /// <summary>
    /// Hàm được UpgradeManager gọi khi chọn thẻ tăng ATK (UGAR1)
    /// </summary>
    public void ApplyAttackUpgrade(float percentBonus)
    {
        currentAttackDamage = Mathf.RoundToInt(attackDamage * (1f + percentBonus / 100f));
        Debug.Log($"[AreaAttack] Đã nâng cấp ATK (+{percentBonus}%)! Sát thương vùng: {currentAttackDamage}");
    }

    public int GetCurrentDamage() => currentAttackDamage;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
