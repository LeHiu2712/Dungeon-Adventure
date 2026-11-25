using UnityEngine;

[RequireComponent(typeof(PlayerStats))]
public class PlayerAreaAttack : MonoBehaviour
{
    [Header("Area Attack Settings")]
    [SerializeField] private LayerMask enemyLayer;

    private PlayerStats stats;
    private float attackTimer;

    private void Awake()
    {
        stats = GetComponent<PlayerStats>();
    }

    private void Update()
    {
        // Mặc định tắt, chỉ kích hoạt khi có nâng cấp mở khóa
        if (!stats.IsAreaAttackUnlocked) return;

        attackTimer += Time.deltaTime;

        if (attackTimer >= stats.CurrentAreaInterval)
        {
            PerformAreaAttack();
            attackTimer = 0f;
        }
    }

    private void PerformAreaAttack()
    {
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, stats.CurrentAreaRange, enemyLayer);

        foreach (Collider2D enemy in hitEnemies)
        {
            int finalDamage = stats.CalculateAreaDamageWithCrit(out int critTier);

            EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(finalDamage, critTier);
            }

            BossHealth bossHealth = enemy.GetComponent<BossHealth>();
            if (bossHealth != null)
            {
                bossHealth.TakeDamage(finalDamage, critTier);
            }

            if (enemy.TryGetComponent<HealingCrystal>(out var crystal))
            {
                crystal.TakeDamage(finalDamage, critTier);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (Application.isPlaying && stats != null && !stats.IsAreaAttackUnlocked) return;

        Gizmos.color = Color.red;
        float range = (Application.isPlaying && stats != null) ? stats.CurrentAreaRange : 3f;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
