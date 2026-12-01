using UnityEngine;

public class EnemyCombat : MonoBehaviour, IEnemyScalable
{
    [Header("Attack Settings")]
    [SerializeField] private int attackDamage = 25;
    [SerializeField] private Animator animator;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float attackDurationFallback = 0.6f;

    [Tooltip("Bật nếu muốn tấn công khi chạm Collider của Player")]
    [SerializeField] private bool attackOnColliderTouch = true;

    [Tooltip("Chỉ bật nếu muốn tự kiểm tra tầm đánh mà không qua EnemyAI")]
    [SerializeField] private bool useProximityAttack = false;
    [SerializeField] private float attackRange = 1.5f;

    [Tooltip("Độ rơ tối đa cho phép vượt attackRange ở đúng frame DealDamage. Player chạy xa hơn (attackRange + giá trị này) sẽ né được đòn.")]
    [SerializeField] private float damageRangeTolerance = 0.15f;

    [Header("Directional Hitbox Settings")]
    [SerializeField] private Transform hitboxOrigin;
    [SerializeField] private Vector2 hitboxSize = new Vector2(1.2f, 1.0f);
    [SerializeField] private Vector2 downOffset = new Vector2(0f, -0.8f);
    [SerializeField] private Vector2 upOffset = new Vector2(0f, 0.8f);
    [SerializeField] private Vector2 leftOffset = new Vector2(-0.9f, 0f);
    [SerializeField] private Vector2 rightOffset = new Vector2(0.9f, 0f);
    [SerializeField] private LayerMask playerLayer;

    private int baseAttackDamage;
    private float lastAttackTime = -999f;
    private float attackStartTime = 0f;
    private bool isAttacking = false;
    private bool hasDealtDamageThisAttack = false;
    private Vector2 currentAttackDir = Vector2.down;
    private Transform playerTransform;
    private EnemyMovement enemyMovement;
    private EnemyAI enemyAI;

    public float AttackRange => attackRange;
    public bool IsAttacking => isAttacking;

    private void Awake()
    {
        baseAttackDamage = attackDamage;

        if (animator == null)
            animator = GetComponent<Animator>() ?? GetComponentInChildren<Animator>();

        if (hitboxOrigin == null)
            hitboxOrigin = transform;

        enemyMovement = GetComponent<EnemyMovement>();
        enemyAI = GetComponent<EnemyAI>();

        if (enemyAI != null)
            enemyAI.SyncAttackRange();

        EnsurePlayerReference();
    }

    public void ApplyDifficultyScaling(float hpMult, float damageMult, float speedMult, float expMult, float goldMult)
    {
        attackDamage = Mathf.Max(1, Mathf.RoundToInt(baseAttackDamage * damageMult));
    }

    public void SetAttackRange(float range)
    {
        attackRange = Mathf.Max(0f, range);
    }

    private void Update()
    {
        if (isAttacking && Time.time >= attackStartTime + attackDurationFallback)
        {
            EndAttackAnimation();
            return;
        }

        if (!useProximityAttack || isAttacking || !EnsurePlayerReference()) return;

        float sqrDist = ((Vector2)playerTransform.position - (Vector2)transform.position).sqrMagnitude;
        if (sqrDist <= attackRange * attackRange)
        {
            TryStartAttack(playerTransform);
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

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (attackOnColliderTouch && collision.gameObject.CompareTag("Player"))
            TryStartAttack(collision.transform);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (attackOnColliderTouch && collision.gameObject.CompareTag("Player"))
            TryStartAttack(collision.transform);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (attackOnColliderTouch && other.CompareTag("Player"))
            TryStartAttack(other.transform);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (attackOnColliderTouch && other.CompareTag("Player"))
            TryStartAttack(other.transform);
    }

    public void TryStartAttack(Transform target)
    {
        if (isAttacking || Time.time < lastAttackTime + attackCooldown) return;

        lastAttackTime = Time.time;
        if (target != null) playerTransform = target;

        StartAttack();
    }

    private void StartAttack()
    {
        isAttacking = true;
        hasDealtDamageThisAttack = false;
        attackStartTime = Time.time;

        enemyMovement?.SetAttackLock(true);

        if (EnsurePlayerReference())
        {
            Vector2 direction = ((Vector2)playerTransform.position - (Vector2)transform.position).normalized;
            currentAttackDir = QuantizeCardinalDirection(direction, currentAttackDir);
        }
        else if (animator != null)
        {
            currentAttackDir = GetDirectionFromAnimator();
        }

        if (animator != null)
        {
            animator.SetFloat("DirectionX", currentAttackDir.x);
            animator.SetFloat("DirectionY", currentAttackDir.y);
            animator.SetBool("IsAttacking", true);
            animator.ResetTrigger("Attack");
            animator.SetTrigger("Attack");
        }
        else
        {
            DealDamage();
            EndAttackAnimation();
        }
    }

    public static Vector2 QuantizeCardinalDirection(Vector2 dir, Vector2 fallback)
    {
        if (dir.sqrMagnitude < 0.0001f) return fallback;

        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
            return dir.x > 0f ? Vector2.right : Vector2.left;

        return dir.y > 0f ? Vector2.up : Vector2.down;
    }

    private Vector2 GetDirectionFromAnimator()
    {
        Vector2 animDir = new Vector2(animator.GetFloat("DirectionX"), animator.GetFloat("DirectionY"));
        return QuantizeCardinalDirection(animDir, currentAttackDir);
    }

    private Vector2 GetOffsetForDirection(Vector2 dir)
    {
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
            return dir.x > 0f ? rightOffset : leftOffset;

        return dir.y > 0f ? upOffset : downOffset;
    }

    private void GetHitboxCenterAndSize(out Vector2 center, out Vector2 size)
    {
        // Luôn dùng hướng đã khóa ở StartAttack() để không tự xoay hitbox theo Player đang né
        Vector2 dir = currentAttackDir;
        center = (Vector2)hitboxOrigin.position + GetOffsetForDirection(dir);
        size = Mathf.Abs(dir.x) > Mathf.Abs(dir.y)
            ? new Vector2(hitboxSize.y, hitboxSize.x)
            : hitboxSize;
    }

    // Gọi qua Animation Event ở frame 4 (đúng frame tung đòn)
    public void DealDamage()
    {
        if (!isAttacking || hasDealtDamageThisAttack) return;

        Vector2 originPos = hitboxOrigin != null ? (Vector2)hitboxOrigin.position : (Vector2)transform.position;
        float maxAllowedDist = Mathf.Max(0.1f, attackRange + damageRangeTolerance);
        float maxAllowedSqrDist = maxAllowedDist * maxAllowedDist;

        GetHitboxCenterAndSize(out Vector2 center, out Vector2 size);
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, 0f, playerLayer);

        foreach (Collider2D hit in hits)
        {
            if (!hit.CompareTag("Player")) continue;

            // Kiểm tra khoảng cách thực tế tại đúng frame tung đòn: nếu Player đã chạy ra xa -> trượt
            Vector2 closestPoint = hit.ClosestPoint(originPos);
            if ((closestPoint - originPos).sqrMagnitude > maxAllowedSqrDist) continue;

            PlayerHealth playerHealth = hit.GetComponentInParent<PlayerHealth>();
            if (playerHealth != null)
            {
                hasDealtDamageThisAttack = true;
                playerHealth.TakeDamage(attackDamage);
                break;
            }
        }
    }

    // Gọi qua Animation Event ở frame 6 hoặc tự kích hoạt sau attackDurationFallback
    public void EndAttackAnimation()
    {
        if (!isAttacking) return;

        isAttacking = false;
        hasDealtDamageThisAttack = false;

        if (animator != null)
            animator.SetBool("IsAttacking", false);

        enemyMovement?.SetAttackLock(false);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.8f, 0f, 0.25f);
        Gizmos.DrawWireSphere(transform.position, attackRange + damageRangeTolerance);

        Transform origin = hitboxOrigin != null ? hitboxOrigin : transform;
        Vector2 dir = Application.isPlaying ? currentAttackDir : Vector2.down;

        Vector2 center = (Vector2)origin.position + GetOffsetForDirection(dir);
        Vector2 size = Mathf.Abs(dir.x) > Mathf.Abs(dir.y)
            ? new Vector2(hitboxSize.y, hitboxSize.x)
            : hitboxSize;

        Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.45f);
        Gizmos.DrawCube(center, size);

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(center, size);
    }
}
