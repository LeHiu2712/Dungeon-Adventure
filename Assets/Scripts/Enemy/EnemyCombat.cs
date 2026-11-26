using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private int attackDamage = 25;
    [SerializeField] private Animator animator;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float attackDurationFallback = 0.6f;

    [Tooltip("Bật nếu muốn tấn công khi chạm Collider của Player (OnCollision / OnTrigger)")]
    [SerializeField] private bool attackOnColliderTouch = true;

    [Tooltip("Chỉ bật nếu muốn tự tấn công theo khoảng cách mà không cần chạm Collider")]
    [SerializeField] private bool useProximityAttack = false;
    [SerializeField] private float attackRange = 1.5f;

    [Header("Directional Hitbox Settings")]
    [SerializeField] private Transform hitboxOrigin;
    [SerializeField] private Vector2 hitboxSize = new Vector2(1.2f, 1.0f);
    [SerializeField] private Vector2 downOffset = new Vector2(0f, -0.8f);
    [SerializeField] private Vector2 upOffset = new Vector2(0f, 0.8f);
    [SerializeField] private Vector2 leftOffset = new Vector2(-0.9f, 0f);
    [SerializeField] private Vector2 rightOffset = new Vector2(0.9f, 0f);
    [SerializeField] private LayerMask playerLayer;

    private float lastAttackTime = -999f;
    private float attackStartTime = 0f;
    private bool isAttacking = false;
    private bool hasDealtDamageThisAttack = false;
    private Vector2 currentAttackDir = Vector2.down;
    private Transform playerTransform;
    private EnemyMovement enemyMovement;

    public bool IsAttacking => isAttacking;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (hitboxOrigin == null)
            hitboxOrigin = transform;

        enemyMovement = GetComponent<EnemyMovement>();
        FindPlayer();
    }

    private void Update()
    {
        if (isAttacking && Time.time >= attackStartTime + attackDurationFallback)
        {
            EndAttackAnimation();
            return;
        }

        if (!useProximityAttack || isAttacking) return;

        FindPlayer();
        if (playerTransform == null) return;

        float sqrDist = ((Vector2)playerTransform.position - (Vector2)transform.position).sqrMagnitude;
        if (sqrDist <= attackRange * attackRange)
        {
            TryStartAttack(playerTransform);
        }
    }

    private void FindPlayer()
    {
        if (playerTransform != null) return;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            playerTransform = playerObject.transform;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!attackOnColliderTouch) return;
        if (collision.gameObject.CompareTag("Player"))
        {
            TryStartAttack(collision.transform);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!attackOnColliderTouch) return;
        if (collision.gameObject.CompareTag("Player"))
        {
            TryStartAttack(collision.transform);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!attackOnColliderTouch) return;
        if (other.CompareTag("Player"))
        {
            TryStartAttack(other.transform);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!attackOnColliderTouch) return;
        if (other.CompareTag("Player"))
        {
            TryStartAttack(other.transform);
        }
    }

    // Chỉ bắt đầu animation tấn công, KHÔNG gây sát thương ở đây
    public void TryStartAttack(Transform target)
    {
        if (isAttacking) return;
        if (Time.time < lastAttackTime + attackCooldown) return;

        lastAttackTime = Time.time;
        if (target != null)
        {
            playerTransform = target;
        }

        StartAttack();
    }

    private void StartAttack()
    {
        isAttacking = true;
        hasDealtDamageThisAttack = false;
        attackStartTime = Time.time;

        if (enemyMovement != null)
        {
            enemyMovement.SetAttackLock(true);
        }

        FindPlayer();

        if (playerTransform != null)
        {
            Vector2 direction = (playerTransform.position - transform.position).normalized;

            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            {
                currentAttackDir = direction.x > 0 ? Vector2.right : Vector2.left;
            }
            else
            {
                currentAttackDir = direction.y > 0 ? Vector2.up : Vector2.down;
            }

            if (animator != null)
            {
                animator.SetFloat("DirectionX", currentAttackDir.x);
                animator.SetFloat("DirectionY", currentAttackDir.y);
            }
        }
        else if (animator != null)
        {
            currentAttackDir = GetDirectionFromAnimator();
        }

        if (animator != null)
        {
            animator.SetBool("IsAttacking", true);
            animator.SetTrigger("Attack");
        }
        else
        {
            DealDamage();
            EndAttackAnimation();
        }
    }

    private Vector2 GetDirectionFromAnimator()
    {
        float x = animator.GetFloat("DirectionX");
        float y = animator.GetFloat("DirectionY");

        if (Mathf.Abs(x) > Mathf.Abs(y))
            return x >= 0 ? Vector2.right : Vector2.left;

        return y >= 0 ? Vector2.up : Vector2.down;
    }

    private Vector2 GetOffsetForDirection(Vector2 dir)
    {
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            return dir.x > 0 ? rightOffset : leftOffset;
        }

        return dir.y > 0 ? upOffset : downOffset;
    }

    private void GetHitboxCenterAndSize(out Vector2 center, out Vector2 size)
    {
        Vector2 dir = animator != null ? GetDirectionFromAnimator() : currentAttackDir;
        Vector2 offset = GetOffsetForDirection(dir);
        center = (Vector2)hitboxOrigin.position + offset;

        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            size = new Vector2(hitboxSize.y, hitboxSize.x);
        }
        else
        {
            size = hitboxSize;
        }
    }

    // Chỉ chạy khi được gọi từ Animation Event ở đúng frame vung đòn
    public void DealDamage()
    {
        if (!isAttacking || hasDealtDamageThisAttack) return;

        GetHitboxCenterAndSize(out Vector2 center, out Vector2 size);

        Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, 0f, playerLayer);
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                PlayerHealth playerHealth = hit.GetComponentInParent<PlayerHealth>();
                if (playerHealth != null)
                {
                    hasDealtDamageThisAttack = true;
                    playerHealth.TakeDamage(attackDamage);
                    Debug.Log($"Enemy tung đòn trúng Player ở hướng {currentAttackDir}, gây {attackDamage} sát thương!");
                    break;
                }
            }
        }
    }

    // Gọi ở cuối clip animation attack (hoặc tự chạy sau attackDurationFallback)
    public void EndAttackAnimation()
    {
        if (!isAttacking) return;

        isAttacking = false;
        hasDealtDamageThisAttack = false;

        if (animator != null)
        {
            animator.SetBool("IsAttacking", false);
        }

        if (enemyMovement != null)
        {
            enemyMovement.SetAttackLock(false);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (useProximityAttack)
        {
            Gizmos.color = new Color(1f, 0.8f, 0f, 0.25f);
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }

        Transform origin = hitboxOrigin != null ? hitboxOrigin : transform;
        Vector2 dir = (Application.isPlaying && animator != null)
            ? GetDirectionFromAnimator()
            : currentAttackDir;

        Vector2 offset = GetOffsetForDirection(dir);
        Vector2 center = (Vector2)origin.position + offset;
        Vector2 size = Mathf.Abs(dir.x) > Mathf.Abs(dir.y)
            ? new Vector2(hitboxSize.y, hitboxSize.x)
            : hitboxSize;

        Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.45f);
        Gizmos.DrawCube(center, size);

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(center, size);
    }
}