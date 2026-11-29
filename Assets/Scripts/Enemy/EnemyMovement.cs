using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float stopDistance = 0f;
    [SerializeField] private Animator animator;

    [Header("Pathfinding Settings")]
    [Tooltip("CHỈ tích chọn Layer tường/vật cản (Wall, Obstacle). KHÔNG chọn Gem.")]
    [SerializeField] private LayerMask obstacleLayer;
    [Tooltip("Bán kính quét tầm nhìn thẳng (nên nhỏ hơn hoặc bằng một nửa chiều rộng Collider).")]
    [SerializeField] private float lineOfSightRadius = 0.3f;
    [Tooltip("Chu kỳ tính lại đường đi khi bị tường chắn (giây).")]
    [SerializeField] private float repathInterval = 0.3f;
    [Tooltip("Khoảng cách coi như đã đi tới 1 điểm mốc (waypoint).")]
    [SerializeField] private float waypointReachDistance = 0.25f;

    private Rigidbody2D rb;
    private Transform playerTransform;

    private Vector2 movementDirection;
    private Vector2 lookDirection = Vector2.down;
    private Vector2 lastDirection = Vector2.down;
    private bool isAttackLocked = false;

    private List<Vector2> currentPath;
    private int currentWaypointIndex = 0;
    private float repathTimer = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (animator == null)
            animator = GetComponent<Animator>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        // Lệch nhịp ngẫu nhiên để hàng chục quái không tính A* cùng 1 frame
        repathTimer = Random.Range(0f, repathInterval);
    }

    void Start()
    {
        FindPlayer();
    }

    void Update()
    {
        if (isAttackLocked) return;
        UpdateAnimation();
    }

    void FixedUpdate()
    {
        if (playerTransform == null)
        {
            FindPlayer();
            if (playerTransform == null)
            {
                movementDirection = Vector2.zero;
                return;
            }
        }

        if (isAttackLocked)
        {
            movementDirection = Vector2.zero;
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 playerPos = playerTransform.position;
        Vector2 toPlayer = playerPos - rb.position;
        float sqrDistance = toPlayer.sqrMagnitude;

        if (sqrDistance > 0.0001f)
        {
            lookDirection = toPlayer.normalized;
        }

        // Nếu đã vào tầm dừng (ví dụ Ranger Skeleton) -> đứng yên nhưng vẫn quay mặt về Player
        if (stopDistance > 0f && sqrDistance <= stopDistance * stopDistance)
        {
            movementDirection = Vector2.zero;
            rb.linearVelocity = Vector2.zero;
            currentPath = null;
            return;
        }

        // 1. Kiểm tra đường thẳng tới Player có bị tường chắn không
        if (HasClearLineOfSight(rb.position, playerPos))
        {
            currentPath = null;
            movementDirection = lookDirection;
        }
        else
        {
            // 2. Bị tường chắn -> Tính đường vòng ngắn nhất bằng Pathfinding2D
            UpdatePath(playerPos);
            movementDirection = GetPathDirection();

            // Quay mặt theo hướng đang vòng qua tường để animation đi bộ tự nhiên
            if (movementDirection.sqrMagnitude > 0.0001f)
            {
                lookDirection = movementDirection;
            }
        }

        Vector2 targetPosition = rb.position + movementDirection * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(targetPosition);
    }

    private bool HasClearLineOfSight(Vector2 from, Vector2 to)
    {
        if (obstacleLayer.value == 0) return true;

        Vector2 dir = to - from;
        float dist = dir.magnitude;
        if (dist <= 0.05f) return true;

        RaycastHit2D hit = Physics2D.CircleCast(from, lineOfSightRadius, dir.normalized, dist, obstacleLayer);
        return hit.collider == null;
    }

    private void UpdatePath(Vector2 targetPos)
    {
        repathTimer -= Time.fixedDeltaTime;
        if (repathTimer > 0f && currentPath != null && currentWaypointIndex < currentPath.Count)
            return;

        repathTimer = repathInterval;

        if (Pathfinding2D.Instance != null)
        {
            currentPath = Pathfinding2D.Instance.FindPath(rb.position, targetPos);
            currentWaypointIndex = 0;
        }
    }

    private Vector2 GetPathDirection()
    {
        if (currentPath == null || currentWaypointIndex >= currentPath.Count)
            return lookDirection;

        while (currentWaypointIndex < currentPath.Count)
        {
            Vector2 toWaypoint = currentPath[currentWaypointIndex] - rb.position;
            if (toWaypoint.sqrMagnitude <= waypointReachDistance * waypointReachDistance)
            {
                currentWaypointIndex++;
            }
            else
            {
                return toWaypoint.normalized;
            }
        }

        return lookDirection;
    }

    public void SetAttackLock(bool locked)
    {
        isAttackLocked = locked;
        if (locked)
        {
            movementDirection = Vector2.zero;
            if (rb != null) rb.linearVelocity = Vector2.zero;
            if (animator != null) animator.SetFloat("Speed", 0f);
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

    private void UpdateAnimation()
    {
        if (animator == null) return;

        if (lookDirection.sqrMagnitude > 0.01f)
        {
            if (Mathf.Abs(lookDirection.x) > Mathf.Abs(lookDirection.y))
            {
                lastDirection = lookDirection.x > 0 ? Vector2.right : Vector2.left;
            }
            else
            {
                lastDirection = lookDirection.y > 0 ? Vector2.up : Vector2.down;
            }
        }

        animator.SetFloat("DirectionX", lastDirection.x);
        animator.SetFloat("DirectionY", lastDirection.y);
        animator.SetFloat("Speed", movementDirection.magnitude);
    }

    private void OnDrawGizmosSelected()
    {
        if (currentPath == null || currentPath.Count == 0) return;

        Gizmos.color = Color.green;
        Vector3 prev = transform.position;
        for (int i = currentWaypointIndex; i < currentPath.Count; i++)
        {
            Vector3 next = currentPath[i];
            Gizmos.DrawLine(prev, next);
            Gizmos.DrawSphere(next, 0.1f);
            prev = next;
        }
    }
}
