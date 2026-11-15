using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;

    private Rigidbody2D rb;
    private Transform playerTransform;

    [SerializeField] private Animator animator;

    // Hướng di chuyển thực tế của Enemy
    private Vector2 movementDirection;
    private Vector2 lastDirection = Vector2.down;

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
        // Cập nhật Animation dựa trên hướng di chuyển hiện tại của Enemy
        UpdateAnimation();
    }

    void FixedUpdate()
    {
        // Nếu chưa tìm thấy player, thử tìm lại
        if (playerTransform == null)
        {
            FindPlayer();
            if (playerTransform == null) return;
        }

        // Tính toán hướng di chuyển hướng về phía Player
        movementDirection = ((Vector2)playerTransform.position - rb.position).normalized;

        // Di chuyển Rigidbody2D
        Vector2 targetPosition = rb.position + movementDirection * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(targetPosition);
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

        // Nếu Enemy đang di chuyển (có hướng)
        if (movementDirection.sqrMagnitude > 0.01f)
        {
            if (Mathf.Abs(movementDirection.x) > Mathf.Abs(movementDirection.y))
            {
                lastDirection = movementDirection.x > 0 ? Vector2.right : Vector2.left;
            }
            else
            {
                lastDirection = movementDirection.y > 0 ? Vector2.up : Vector2.down;
            }
        }

        // Truyền tham số cho Animator Controller
        animator.SetFloat("DirectionX", lastDirection.x);
        animator.SetFloat("DirectionY", lastDirection.y);
        animator.SetFloat("Speed", movementDirection.magnitude);
    }
}