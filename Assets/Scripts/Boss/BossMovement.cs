using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]

[RequireComponent(typeof(BossAI))]

public class BossMovement : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed = 2f;

    private BossAI bossAI;

    private Rigidbody2D rb;
    private Transform playerTransform;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bossAI = GetComponent<BossAI>();
        if (bossAI != null)
        {
            playerTransform = bossAI.Player;
        }
        else
        {
            Debug.LogWarning("BossAI component not found on " + gameObject.name);
        }
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            playerTransform = playerObject.transform;
        }
    }

    private void FixedUpdate()
    {
        if (!bossAI.IsChasing) return;
        Transform player = bossAI.Player;
        if (player == null) return;

        Vector2 direction =
        ((Vector2)player.position - rb.position)
        .normalized;

        Vector2 targetPosition =
        rb.position +
        moveSpeed * Time.fixedDeltaTime * direction;

        rb.MovePosition(targetPosition);
    }
}
