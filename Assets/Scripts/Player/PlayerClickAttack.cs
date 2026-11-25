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
    [Header("Attack & Crit Fallback")]
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float attackCooldown = 0.5f;
    [SerializeField] private float baseCritRate = 0.1f;
    [SerializeField] private float baseCritDamage = 1.5f;
    [SerializeField] private int projectileCount = 1;
    [SerializeField] private float speedMultiplier = 1f;

    private float currentAttackDamage;
    private float currentAttackCooldown;
    private float currentCritRate;
    private float currentCritDamage;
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
        if (gunController == null)
    {
        gunController = GetComponentInChildren<GunController>();
    }

    stats = GetComponent<PlayerStats>();

    }

    private void Update()
    {
        float cooldown = stats != null ? stats.CurrentClickCooldown : 0.5f;

        if (Time.time >= lastAttackTime + cooldown)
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
        Vector3 spawnPosition = (Vector2)transform.position + attackDirection * spawnOffset;

        GameObject proj = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);

        float angle = Mathf.Atan2(attackDirection.y, attackDirection.x) * Mathf.Rad2Deg;
        proj.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));

        // Nếu PlayerStats của bạn có thuộc tính sát thương (ví dụ CurrentClickDamage / attackDamage),
        // bạn có thể gán vào Bullet tại đây (tùy theo tên biến/hàm trong Bullet.cs và PlayerStats.cs).
        Bullet bulletScript = proj.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            // Ví dụ: bulletScript.SetDirection(attackDirection); hoặc bulletScript.damage = ...
        }
    }}