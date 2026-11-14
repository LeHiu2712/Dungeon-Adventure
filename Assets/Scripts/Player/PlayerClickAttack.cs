using UnityEngine;

public class PlayerClickAttack : MonoBehaviour
{
    [Header("Auto-Aim Attack Settings")]
    [SerializeField] private GameObject projectilePrefab; // Prefab đạn
    [SerializeField] private float attackDamage = 15;
    [SerializeField] private float attackCooldown = 0.5f;
    
    private float lastAttackTime;

    void Update()
    {
        // Tự động tấn công theo thời gian cooldown (không cần click chuột)
        if (Time.time >= lastAttackTime + attackCooldown)
        {
            PerformDirectionalAttack();
            lastAttackTime = Time.time;
        }
    }

    void PerformDirectionalAttack()
    {
        if (Camera.main == null) return;

        // 1. Lấy vị trí chuột trong thế giới game (2D)
        Vector3 mouseScreenPosition = Input.mousePosition;
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPosition);
        mouseWorldPosition.z = 0f;

        // 2. Tính hướng từ Player đến vị trí chuột
        Vector2 attackDirection = (mouseWorldPosition - transform.position).normalized;

        // 3. Khai hỏa đạn hướng về phía chuột
        if (projectilePrefab != null)
        {
            GameObject proj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            
            // Xoay viên đạn hướng về phía chuột
            float angle = Mathf.Atan2(attackDirection.y, attackDirection.x) * Mathf.Rad2Deg;
            proj.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));

            // (Tùy chọn) Truyền sát thương hoặc hướng bay vào script của viên đạn nếu cần
        }
    }
}
