using UnityEngine;

[RequireComponent(typeof(PlayerStats))]
public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [Tooltip("(Tùy chọn) Gắn TrailRenderer trên Player để tự động bật vệt sáng khi lướt.")]
    [SerializeField] private TrailRenderer dashTrail;

    [Header("Dash Settings")]
    [SerializeField] private KeyCode dashKey = KeyCode.Space;
    [Tooltip("Tốc độ khi lướt (nên gấp ~3 - 3.5 lần tốc độ chạy thường).")]
    [SerializeField] private float dashSpeed = 16f;
    [Tooltip("Thời gian thực hiện cú lướt (giây).")]
    [SerializeField] private float dashDuration = 0.18f;
    [Tooltip("Thời gian hồi chiêu giữa 2 lần lướt (giây).")]
    [SerializeField] private float dashCooldown = 1.2f;

    private PlayerStats stats;
    private Rigidbody2D rb;

    private Vector2 direction;
    private Vector2 lastDirection = Vector2.down;
    private Vector2 dashDirection;

    private bool isDashing;
    private float dashTimeRemaining;
    private float cooldownTimeRemaining;

    // Thuộc tính public để PlayerHealth (bất tử khi lướt) hoặc UI đọc trạng thái
    public bool IsDashing => isDashing;
    public float DashCooldownRemaining => Mathf.Max(0f, cooldownTimeRemaining);
    public float DashCooldownRatio => dashCooldown > 0f ? Mathf.Clamp01(1f - (cooldownTimeRemaining / dashCooldown)) : 1f;

    private void Awake()
    {
        stats = GetComponent<PlayerStats>();
        rb = GetComponent<Rigidbody2D>();

        if (animator == null)
            animator = GetComponent<Animator>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (dashTrail == null)
            dashTrail = GetComponentInChildren<TrailRenderer>();

        if (dashTrail != null)
            dashTrail.emitting = false;
    }

    private void Update()
    {
        // Bỏ qua input khi game đang Pause hoặc mở bảng chọn nâng cấp
        if (Time.timeScale == 0f) return;

        // Đếm ngược hồi chiêu Dash
        if (cooldownTimeRemaining > 0f)
        {
            cooldownTimeRemaining -= Time.deltaTime;
        }

        // Đọc input di chuyển WASD
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        direction = new Vector2(horizontal, vertical);
        if (direction.sqrMagnitude > 1f)
        {
            direction.Normalize();
        }

        // Cập nhật hướng nhìn khi không trong trạng thái lướt
        if (!isDashing && direction.sqrMagnitude > 0.01f)
        {
            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
                lastDirection = direction.x > 0 ? Vector2.right : Vector2.left;
            else
                lastDirection = direction.y > 0 ? Vector2.up : Vector2.down;
        }

        // Kiểm tra kích hoạt Dash
        if (Input.GetKeyDown(dashKey) && !isDashing && cooldownTimeRemaining <= 0f)
        {
            StartDash();
        }

        // Đếm ngược thời gian đang lướt
        if (isDashing)
        {
            dashTimeRemaining -= Time.deltaTime;
            if (dashTimeRemaining <= 0f)
            {
                EndDash();
            }
        }

        UpdateAnimation();
    }

    private void StartDash()
    {
        isDashing = true;
        dashTimeRemaining = dashDuration;
        cooldownTimeRemaining = dashCooldown;

        // Ưu tiên lướt theo hướng đang bấm WASD; nếu đứng yên thì lướt theo hướng mặt nhân vật
        dashDirection = direction.sqrMagnitude > 0.01f ? direction.normalized : lastDirection.normalized;

        if (dashTrail != null)
        {
            dashTrail.Clear();
            dashTrail.emitting = true;
        }
    }

    private void EndDash()
    {
        isDashing = false;

        if (dashTrail != null)
        {
            dashTrail.emitting = false;
        }
    }

    private void UpdateAnimation()
    {
        if (animator == null) return;

        animator.SetFloat("DirectionX", lastDirection.x);
        animator.SetFloat("DirectionY", lastDirection.y);
        animator.SetFloat("Speed", isDashing ? 1f : direction.magnitude);
    }

    private void FixedUpdate()
    {
        if (rb == null) return;

        if (isDashing)
        {
            Vector2 dashTarget = rb.position + (dashSpeed * Time.fixedDeltaTime * dashDirection);
            rb.MovePosition(dashTarget);
        }
        else
        {
            Vector2 targetPosition = rb.position + (stats.CurrentMoveSpeed * Time.fixedDeltaTime * direction);
            rb.MovePosition(targetPosition);
        }
    }
}
