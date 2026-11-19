using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    [SerializeField] private int attackDamage = 25;
    [SerializeField] private Animator animator;
    [SerializeField] private float attackCooldown = 1.5f;
    private float lastAttackTime = 0f;
    private Transform playerTransform;

    void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        // Tìm Player trong Scene dựa vào Tag
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            playerTransform = playerObject.transform;
        }
    }

    // Khi vẫn đang đứng sát/va chạm với Player
    private void OnCollisionStay2D(Collision2D collision)
    {
        TryAttackPlayer(collision);
    }

    private void TryAttackPlayer(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Kiểm tra xem đã đủ thời gian cooldown chưa
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                // Cập nhật lại mốc thời gian tấn công
                lastAttackTime = Time.time;

                // Thực hiện tấn công và hoạt ảnh
                Attack();

                // Gây sát thương
                PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(attackDamage);
                    Debug.Log("Enemy đã tấn công và gây " + attackDamage + " sát thương cho Player!");
                }
            }
        }
    }

    private void Attack()
    {
        if (animator == null) return;

        // Nếu chưa tìm thấy player, thử tìm lại
        if (playerTransform == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null) playerTransform = playerObject.transform;
        }

        if (playerTransform != null)
        {
            // Tính vector hướng từ Enemy tới Player
            Vector2 direction = (playerTransform.position - transform.position).normalized;

            // Xác định trục chiếm ưu thế (Ngang hay Dọc) để gán hướng chính xác giống hệ thống di chuyển
            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            {
                animator.SetFloat("DirectionX", direction.x > 0 ? 1f : -1f);
                animator.SetFloat("DirectionY", 0f);
            }
            else
            {
                animator.SetFloat("DirectionX", 0f);
                animator.SetFloat("DirectionY", direction.y > 0 ? 1f : -1f);
            }
        }

        // Kích hoạt animation tấn công
        animator.SetBool("IsAttacking", true);
        animator.SetTrigger("Attack");
    }

    public void EndAttackAnimation()
    {
        if (animator != null)
        {
            animator.SetBool("IsAttacking", false);
        }
    }
}