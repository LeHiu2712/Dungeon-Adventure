using UnityEngine;

public class RangeEnemy : MonoBehaviour
{
    [Header("Combat Settings")]
    [SerializeField] private int attackDamage = 25;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float attackRange = 6f;
    [SerializeField] private float maxAttackDuration = 2.0f;

    [Header("Projectile Settings")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float projectileSpeed = 10f;
    [SerializeField] private float spawnOffset = 0.5f;

    [Header("References & Animation")]
    [SerializeField] private Animator animator;

    private float nextAttackTime = 0f;
    private float attackStartTime = 0f;
    private Transform playerTransform;
    private bool isAttacking = false;
    // Biến lockedDirection đã được gỡ bỏ, chúng ta sẽ tính hướng ngay lúc bắn

    void Awake()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (firePoint == null) firePoint = transform;

        FindPlayer();
    }

    void Update()
    {
        if (playerTransform == null)
        {
            FindPlayer();
            if (playerTransform == null) return;
        }

        if (isAttacking)
        {
            if (Time.time - attackStartTime >= maxAttackDuration)
            {
                EndAttackAnimation();
            }
            return;
        }

        float sqrDist = ((Vector2)playerTransform.position - (Vector2)transform.position).sqrMagnitude;
        if (sqrDist <= attackRange * attackRange && Time.time >= nextAttackTime)
        {
            StartAttack();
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

    private void StartAttack()
    {
        Debug.Log("StartAttack");
        isAttacking = true;
        attackStartTime = Time.time;
        nextAttackTime = Time.time + attackCooldown;

        // TÍNH TOÁN HƯỚNG NHÌN ĐỂ SET ANIMATION (Giữ nguyên phần này để khớp với hướng mặt)
        Vector2 direction = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;
        if (direction.sqrMagnitude < 0.0001f) direction = Vector2.down;

        Vector2 animationDirection; // Hướng tạm để set animator param
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            animationDirection = new Vector2(direction.x > 0 ? 1f : -1f, 0f);
        }
        else
        {
            animationDirection = new Vector2(0f, direction.y > 0 ? 1f : -1f);
        }

        if (animator != null)
        {
            animator.SetFloat("DirectionX", animationDirection.x);
            animator.SetFloat("DirectionY", animationDirection.y);
            animator.SetBool("IsAttacking", true);
            animator.ResetTrigger("Attack");
            animator.SetTrigger("Attack");
        }
    }

    // CẬP NHẬT HÀM NÀY ĐỂ BẮN THEO VỊ TRÍ PLAYER HIỆN TẠI
    public void ShootProjectile()
    {
        if (projectilePrefab == null || playerTransform == null) return;

        // 1. TÍNH LẠI HƯỚNG BẮN NGAY LÚC NÀY
        Vector2 shootDirection = ((Vector2)playerTransform.position - (Vector2)firePoint.position).normalized;
        float angle = Mathf.Atan2(shootDirection.y, shootDirection.x) * Mathf.Rad2Deg;

        // 2. Khởi tạo đạn
        Vector3 spawnPos = firePoint.position + (Vector3)(shootDirection * spawnOffset);
        GameObject projectileGO = Instantiate(projectilePrefab, spawnPos, Quaternion.Euler(0f, 0f, angle));

        // 3. Gán sát thương/tốc độ (Giữ nguyên phần này)
        if (projectileGO.TryGetComponent<EnemyArrow>(out var arrow))
        {
            arrow.Initialize(attackDamage, projectileSpeed);
        }
        else if (projectileGO.TryGetComponent<Rigidbody2D>(out var rb))
        {
            rb.linearVelocity = shootDirection * projectileSpeed;
        }
    }

    public void EndAttackAnimation()
{
    isAttacking = false;
    nextAttackTime = Time.time + attackCooldown;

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