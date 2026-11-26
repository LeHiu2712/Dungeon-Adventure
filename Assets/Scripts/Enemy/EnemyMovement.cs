using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float stopDistance = 0f;

    private Rigidbody2D rb;
    private Transform playerTransform;

    [SerializeField] private Animator animator;

    private Vector2 movementDirection;
    private Vector2 lookDirection = Vector2.down;
    private Vector2 lastDirection = Vector2.down;
    private bool isAttackLocked = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (animator == null)
            animator = GetComponent<Animator>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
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

        Vector2 toPlayer = (Vector2)playerTransform.position - rb.position;
        float sqrDistance = toPlayer.sqrMagnitude;

        if (sqrDistance > 0.0001f)
        {
            lookDirection = toPlayer.normalized;
        }

        if (stopDistance > 0f && sqrDistance <= stopDistance * stopDistance)
        {
            movementDirection = Vector2.zero;
            rb.linearVelocity = Vector2.zero;
            return;
        }

        movementDirection = lookDirection;
        Vector2 targetPosition = rb.position + movementDirection * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(targetPosition);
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
}