using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float baseMoveSpeed = 5f;
    private float currentMoveSpeed;
    private float totalSpeedBonusPercent = 0f; // Cộng dồn % tốc độ
    [SerializeField] private Animator animator;
    private Rigidbody2D rb;
    private Vector2 direction;
    private Vector2 lastDirection = Vector2.down;
    private void UpdateAnimation()
    {
        if (animator == null) return;

        if (direction.sqrMagnitude > 0.01f)
        {
            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            {
                lastDirection = direction.x > 0
                ? Vector2.right
                : Vector2.left;
            }
            else
            {
                lastDirection = direction.y > 0
                ? Vector2.up
                : Vector2.down;
            }
        }

        animator.SetFloat("DirectionX", lastDirection.x);
        animator.SetFloat("DirectionY", lastDirection.y);
        animator.SetFloat("Speed", direction.magnitude);
    }
    void Update()
    {
        // 1. Nhận input từ bàn phím WASD / Mũi tên
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        direction = new(horizontal, vertical);
        if (direction.sqrMagnitude > 1f)
        {
            direction.Normalize();
        }
        UpdateAnimation();
    }
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // QUAN TRỌNG: Khởi tạo tốc độ thực tế bằng tốc độ gốc ngay khi bắt đầu
        currentMoveSpeed = baseMoveSpeed;

        if (animator == null)
            animator = GetComponent<Animator>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    public void ApplySpeedUpgrade(float percentBonus)
    {
        totalSpeedBonusPercent += percentBonus;
        // Công thức: 5 + (5 * (5 + 15) / 100) = 5 + 1 = 6
        currentMoveSpeed = baseMoveSpeed * (1f + totalSpeedBonusPercent / 100f);

        Debug.Log($"[Đạp Gió] +{percentBonus}% (Tổng bonus: +{totalSpeedBonusPercent}%) -> Tốc độ hiện tại: {currentMoveSpeed}");
    }
    void FixedUpdate()
    {
        if (rb != null)
        {
            // Dùng currentMoveSpeed thay cho moveSpeed cũ
            Vector2 targetPosition = rb.position + (currentMoveSpeed * Time.fixedDeltaTime * direction);
            rb.MovePosition(targetPosition);
        }
    }
}
