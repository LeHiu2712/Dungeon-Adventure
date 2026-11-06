using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 direction;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector2 direction = new(horizontal, vertical);
        Vector3 movement = new(direction.x, direction.y, 0f);

        transform.position += moveSpeed * Time.deltaTime * movement;
    }

    void FixedUpdate()
    {
        Vector2 targetPosition =
            rb.position + (moveSpeed * Time.fixedDeltaTime * direction);

        rb.MovePosition(targetPosition);
    }

}