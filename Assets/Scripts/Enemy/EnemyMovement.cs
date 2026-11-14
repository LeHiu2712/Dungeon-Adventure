using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed = 2f;

    private Rigidbody2D rb;
    // private Transform playerTransform;
    private Animator animator; // 1. Khai báo biến Animator

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        // GameObject playerObject =
        //     GameObject.FindGameObjectWithTag("Player");

        // if (playerObject != null)
        // {
        //     playerTransform = playerObject.transform;
        // }
    }

    private void FixedUpdate()
    {
        // if (playerTransform == null)
        // {
        //     return;
        // }

        // Vector2 direction =
        //     ((Vector2)playerTransform.position - rb.position).normalized;

        // Vector2 targetPosition =
        //     rb.position +
        //     direction * moveSpeed * Time.fixedDeltaTime;

        // rb.MovePosition(targetPosition);
        Vector2 direction = new Vector2(1, 0); 

    Vector2 targetPosition = rb.position + direction * moveSpeed * Time.fixedDeltaTime;
    rb.MovePosition(targetPosition);

        if (animator != null)
        {
            // Kiểm tra xem Enemy có đang thực sự di chuyển hay không dựa vào vận tốc hoặc khoảng cách
            bool isMoving = direction.magnitude > 0.01f; 
            
            // Gửi trạng thái sang Animator Controller (với điều kiện bạn đã tạo Parameter "IsMoving" kiểu Bool)
            animator.SetBool("IsMoving", isMoving);

            // Nếu muốn làm hoạt ảnh 4 hướng (Lên/Xuống/Trái/Phải) giống Player thì truyền thêm:
            animator.SetFloat("DirectionX", direction.x);
            animator.SetFloat("DirectionY", direction.y);
        }
    }
}
