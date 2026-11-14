using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 direction;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("Thiếu Rigidbody2D trên Player!");
        }
    }

    void Update()
    {
        // 1. Nhận input từ bàn phím WASD / Mũi tên
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        // Chuẩn hóa vector hướng để đi chéo không bị nhanh hơn
        direction = new Vector2(horizontal, vertical).normalized;
    }

    void FixedUpdate()
    {
        // 2. Di chuyển vật lý bằng Rigidbody2D trong FixedUpdate để chống giật hình
        if (rb != null)
        {
            Vector2 targetPosition = rb.position + (moveSpeed * Time.fixedDeltaTime * direction);
            rb.MovePosition(targetPosition);
        }
    }
}
    