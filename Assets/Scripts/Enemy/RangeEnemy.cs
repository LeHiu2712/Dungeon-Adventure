using UnityEngine;

public class RangeEnemy : MonoBehaviour
{
   [Header("Combat Settings")]
    [SerializeField] private int attackDamage = 25;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float attackRange = 5f; // Tầm đánh / Tầm phát hiện để bắn

    [Header("Projectile Settings")]
    [SerializeField] private GameObject projectilePrefab; // Prefab của viên đạn
    [SerializeField] private Transform firePoint;         // Vị trí xuất phát của đạn (nếu null sẽ lấy vị trí Enemy)

    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private float projectileSpeed = 10f;
    
    private float lastAttackTime = 0f;
    private Transform playerTransform;

    void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        // Nếu chưa gán firePoint, mặc định lấy vị trí của Enemy
        if (firePoint == null)
            firePoint = transform;

        FindPlayer();
    }

    void Update()
    {
        // Liên tục kiểm tra nếu Player mất tham chiếu thì tìm lại
        if (playerTransform == null)
        {
            FindPlayer();
            return;
        }

        // Kiểm tra khoảng cách tới Player mỗiFrame
        float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);

        if (distanceToPlayer <= attackRange)
        {
            // Kiểm tra cooldown để tấn công / bắn đạn
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                lastAttackTime = Time.time;
                Attack();
            }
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

    // Vẫn giữ lại nếu bạn muốn enemy vừa bắn vừa có thể gây sát thương khi va chạm trực tiếp (cận chiến)
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                lastAttackTime = Time.time;
                Attack();

                PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(attackDamage);
                    Debug.Log("Enemy đã tấn công cận chiến và gây " + attackDamage + " sát thương!");
                }
            }
        }
    }

    private void Attack()
    {
        if (animator == null) return;

        if (playerTransform != null)
        {
            // Tính vector hướng từ Enemy tới Player
            Vector2 direction = (playerTransform.position - transform.position).normalized;

            // Xác định trục chiếm ưu thế (Ngang hay Dọc) để gán hướng cho Animator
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

        // Kích hoạt animation tấn công
        animator.SetBool("IsAttacking", true);
        animator.SetTrigger("Attack");

        // Gọi hàm bắn đạn (có thể gọi trực tiếp hoặc gắn vào Animation Event ở khung hình enemy vung tay/bắn)
        ShootProjectile();
    }

    private void ShootProjectile()
    {
        if (projectilePrefab == null || playerTransform == null) return;

        // 1. Tạo viên đạn tại vị trí firePoint
        GameObject projectileGO = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        // 2. Tính hướng bay từ vị trí bắn đến Player
        Vector2 shootDirection = (playerTransform.position - firePoint.position).normalized;

        // 3. Truyền vận tốc cho viên đạn (Giả định đạn có Rigidbody2D)
        Rigidbody2D rb = projectileGO.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = shootDirection * projectileSpeed; // Sử dụng velocity nếu Unity cũ hơn
        }
    }

    public void EndAttackAnimation()
    {
        if (animator != null)
        {
            animator.SetBool("IsAttacking", false);
        }
    }
}
