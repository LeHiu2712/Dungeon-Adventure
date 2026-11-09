using UnityEngine;

public class PlayerClickAttack : MonoBehaviour
{
    [Header("Click Attack Settings")]
    [SerializeField] private GameObject projectilePrefab; // Prefab đạn hoặc hiệu ứng chém (nếu có)
    [SerializeField] private float attackDamage = 15;
    [SerializeField] private float attackCooldown = 0.5f;
    
    private float lastAttackTime;

    void Update()
    {
        // Kiểm tra khi click chuột trái (0)

            if (Time.time >= lastAttackTime + attackCooldown)
            {
                PerformDirectionalAttack();
                lastAttackTime = Time.time;
            }
    }

    void PerformDirectionalAttack()
    {
        // 1. Lấy vị trí chuột trong thế giới game (2D)
        Vector3 mouseScreenPosition = Input.mousePosition;
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPosition);
        mouseWorldPosition.z = 0f; // Đảm bảo z bằng 0 trong game 2D

        // 2. Tính hướng từ Player đến vị trí chuột
        Vector2 attackDirection = (mouseWorldPosition - transform.position).normalized;

        Debug.Log("Tấn công theo hướng: " + attackDirection);

        // 3. Xử lý tấn công tùy theo cơ chế game của bạn:
        
        // TRƯỜNG HỢP A: Bắn đạn/phép thuật theo hướng chuột
        if (projectilePrefab != null)
        {
            GameObject proj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            
            // Xoay viên đạn hướng về phía chuột
            float angle = Mathf.Atan2(attackDirection.y, attackDirection.x) * Mathf.Rad2Deg;
            proj.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));

            // Giả sử Prefab đạn có script xử lý bay, hoặc bạn gán tốc độ ở đây nếu cần.
        }

        // TRƯỜNG HỢP B: Tấn công cận chiến dạng hình nón/tia (Raycast hoặc OverlapBox) theo hướng chuột
        // Bạn có thể dùng Physics2D.Raycast hoặc Raycast theo hướng attackDirection ở đây.
    }
}
