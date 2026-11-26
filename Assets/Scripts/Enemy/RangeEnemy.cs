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
    private EnemyAI enemyAI;
    private bool isAttacking = false;
    private bool hasShotThisAttack = false;

    public float AttackRange => attackRange;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>() ?? GetComponentInChildren<Animator>();

        if (firePoint == null)
            firePoint = transform;

        enemyAI = GetComponent<EnemyAI>();
        if (enemyAI != null)
            enemyAI.SyncAttackRange();

        EnsurePlayerReference();
    }

    public void SetAttackRange(float range)
    {
        attackRange = Mathf.Max(0f, range);
    }

    private void Update()
    {
        if (!EnsurePlayerReference()) return;

        if (isAttacking)
        {
            if (Time.time - attackStartTime >= maxAttackDuration)
                EndAttackAnimation();

            return;
        }

        float sqrDist = ((Vector2)playerTransform.position - (Vector2)transform.position).sqrMagnitude;
        if (sqrDist <= attackRange * attackRange && Time.time >= nextAttackTime)
        {
            StartAttack();
        }
    }

    private bool EnsurePlayerReference()
    {
        if (playerTransform != null) return true;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject == null) return false;

        playerTransform = playerObject.transform;
        return true;
    }

    private void StartAttack()
    {
        isAttacking = true;
        hasShotThisAttack = false;
        attackStartTime = Time.time;
        nextAttackTime = Time.time + attackCooldown;

        Vector2 direction = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;
        Vector2 animDir = EnemyCombat.QuantizeCardinalDirection(direction, Vector2.down);

        if (animator != null)
        {
            animator.SetFloat("DirectionX", animDir.x);
            animator.SetFloat("DirectionY", animDir.y);
            animator.SetBool("IsAttacking", true);
            animator.ResetTrigger("Attack");
            animator.SetTrigger("Attack");
        }
    }

    // Gọi qua Animation Event ở đúng frame bắn
    public void ShootProjectile()
    {
        if (!isAttacking || hasShotThisAttack || projectilePrefab == null || !EnsurePlayerReference()) return;

        hasShotThisAttack = true;

        Vector2 shootDirection = ((Vector2)playerTransform.position - (Vector2)firePoint.position).normalized;
        if (shootDirection.sqrMagnitude < 0.0001f)
            shootDirection = Vector2.down;

        float angle = Mathf.Atan2(shootDirection.y, shootDirection.x) * Mathf.Rad2Deg;
        Vector3 spawnPos = firePoint.position + (Vector3)(shootDirection * spawnOffset);

        GameObject projectileGO = Instantiate(projectilePrefab, spawnPos, Quaternion.Euler(0f, 0f, angle));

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
        if (!isAttacking) return;

        isAttacking = false;
        hasShotThisAttack = false;
        nextAttackTime = Time.time + attackCooldown;

        if (animator != null)
            animator.SetBool("IsAttacking", false);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}