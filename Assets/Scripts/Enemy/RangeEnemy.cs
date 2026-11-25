using UnityEngine;

public class RangeEnemy : MonoBehaviour
{
    [Header("Combat Settings")]
    [SerializeField] private int attackDamage = 25;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float attackRange = 6f;

    [Header("Projectile Settings")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float projectileSpeed = 10f;
    [SerializeField] private float spawnOffset = 0.5f;

    [Header("References & Animation")]
    [SerializeField] private Animator animator;
    [Tooltip("Bật để bắn ngay khi gọi Attack(). Tắt nếu đã gắn Animation Event gọi ShootProjectile().")]
    [SerializeField] private bool shootImmediately = true;

    private float lastAttackTime = -999f;
    private Transform playerTransform;

    void Awake()
    {
        if (animator == null) animator = GetComponent<Animator>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (firePoint == null) firePoint = transform;

        FindPlayer();
    }

    void Update()
    {
        if (playerTransform == null) return;

        float sqrDist = ((Vector2)playerTransform.position - (Vector2)transform.position).sqrMagnitude;
        if (sqrDist <= attackRange * attackRange && Time.time >= lastAttackTime + attackCooldown)
        {
            lastAttackTime = Time.time;
            Attack();
        }
    }

    private void FindPlayer()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            playerTransform = playerObject.transform;
        }
    }

    private void Attack()
    {
        if (animator != null)
        {
            if (playerTransform != null)
            {
                Vector2 direction = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;
                if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
                {
                    animator.SetFloat("DirectionX", direction.x > 0 ? 1f : -1f);
                    animator.SetFloat("DirectionY", 0f);
                }
                else
                {
                    animator.SetFloat("DirectionX", 0f);
                    animator.SetFloat("DirectionY", direction.y > 0 ? 1f : -1f);
                }
            }

            animator.SetBool("IsAttacking", true);
            animator.SetTrigger("Attack");
        }

        if (shootImmediately)
        {
            ShootProjectile();
        }
    }

    public void ShootProjectile()
    {
        if (projectilePrefab == null || playerTransform == null) return;

        Vector2 shootDirection = ((Vector2)playerTransform.position - (Vector2)firePoint.position).normalized;
        float angle = Mathf.Atan2(shootDirection.y, shootDirection.x) * Mathf.Rad2Deg;

        Vector3 spawnPos = firePoint.position + (Vector3)(shootDirection * spawnOffset);
        GameObject projectileGO = Instantiate(projectilePrefab, spawnPos, Quaternion.Euler(0f, 0f, angle));

        // Ưu tiên truyền sát thương & tốc độ qua EnemyArrow (đồng bộ với cách Bullet.cs đang dùng)
        if (projectileGO.TryGetComponent<EnemyArrow>(out var arrow))
        {
            arrow.Initialize(attackDamage, projectileSpeed);
        }
        else if (projectileGO.TryGetComponent<Rigidbody2D>(out var rb))
        {
            // Dự phòng nếu Prefab đạn của đồng đội dùng script khác chạy bằng Rigidbody2D
            rb.linearVelocity = shootDirection * projectileSpeed;
        }
    }

    public void EndAttackAnimation()
    {
        if (animator != null)
        {
            animator.SetBool("IsAttacking", false);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
