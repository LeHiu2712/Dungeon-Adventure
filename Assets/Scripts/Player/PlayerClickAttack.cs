using UnityEngine;

[RequireComponent(typeof(PlayerStats))]
public class PlayerClickAttack : MonoBehaviour
{
    [Header("Projectile Settings")]
    [SerializeField] private GameObject projectilePrefab;
    [Tooltip("Khoảng cách dịch điểm bắn ra phía trước tâm Player để tránh đạn chạm trúng quái đứng sau lưng.")]
    [SerializeField] private float spawnOffset = 0.6f;

    [Header("Multishot Spread Settings")]
    [SerializeField] private float evenCenterHalfAngle = 1.5f;
    [SerializeField] private float outerSpreadStep = 7f;
    [SerializeField] private float bulletSpeedScaling = 0.5f;

    private PlayerStats stats;
    private float lastAttackTime;
    [Header("Audio Settings")]
    private GunController gunController;
    [SerializeField] private AudioSource sfxSource;       // Loa AudioSource
    [SerializeField] private AudioClip[] shootClips;      // Danh sách âm thanh bắn

    private void Awake()
    {
        currentAttackDamage = attackDamage;
        currentAttackCooldown = attackCooldown;
        currentCritRate = baseCritRate;
        currentCritDamage = baseCritDamage;
    }

    private void Update()
    {
        if (Time.time >= lastAttackTime + stats.CurrentClickCooldown)
        {
            PerformDirectionalAttack();
            lastAttackTime = Time.time;
        }
    }

    private void PerformDirectionalAttack()
    {
        if (Camera.main == null || projectilePrefab == null) return;

        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPosition.z = 0f;

        Vector2 attackDirection = (mouseWorldPosition - transform.position).normalized;

        if (projectilePrefab != null)
        {
            GameObject proj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);

            float angle = Mathf.Atan2(attackDirection.y, attackDirection.x) * Mathf.Rad2Deg;
            proj.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));

            // Tính sát thương cuối cùng theo bậc chí mạng
            int finalDamage = CalculateDamageWithCrit(out int critTier);

            Bullet bulletScript = proj.GetComponent<Bullet>();
            if (bulletScript != null)
            {
                float angleOffset = i * outerSpreadStep;
                SpawnSingleBullet(baseAngle + angleOffset, speedMultiplier);
            }
        }
        else
        {
            int halfCount = projectileCount / 2;
            for (int i = 0; i < halfCount; i++)
            {
                float angleOffset = evenCenterHalfAngle + (i * outerSpreadStep);
                SpawnSingleBullet(baseAngle - angleOffset, speedMultiplier);
                SpawnSingleBullet(baseAngle + angleOffset, speedMultiplier);
            }
        }
    }

    private void SpawnSingleBullet(float finalAngle, float speedMultiplier)
    {
        Quaternion rotation = Quaternion.Euler(0f, 0f, finalAngle);

        // Tính hướng bay của tia đạn hiện tại và đẩy điểm sinh đạn ra trước mặt Player
        float rad = finalAngle * Mathf.Deg2Rad;
        Vector3 bulletDir = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f);
        Vector3 spawnPos = transform.position + bulletDir * spawnOffset;

        GameObject proj = Instantiate(projectilePrefab, spawnPos, rotation);

        int finalDamage = stats.CalculateClickDamageWithCrit(out int critTier);

        Bullet bulletScript = proj.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.Initialize(finalDamage, critTier, speedMultiplier);
        }
    }
}
