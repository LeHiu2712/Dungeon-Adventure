using UnityEngine;
using System.Collections.Generic;


[RequireComponent(typeof(PlayerStats))]
public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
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

    [Header("Phase Through Enemies (Lướt xuyên quái)")]
    [Tooltip("Tên các Layer của quái/Boss mà Player được phép lướt xuyên qua (KHÔNG điền Wall).")]
    [SerializeField] private string[] passThroughLayerNames = { "Enemy", "Boss" };

    [Header("Post-Dash Invincibility (Bất tử & Chớp sau khi lướt)")]
    [Tooltip("Thời gian bất tử thêm ngay sau khi kết thúc cú lướt (giây).")]
    [SerializeField] private float postDashInvincibleDuration = 0.3f;
    [Tooltip("Khoảng thời gian mỗi nhịp chớp (giây). Số càng nhỏ chớp càng nhanh.")]
    [SerializeField] private float blinkInterval = 0.05f;
    [Tooltip("Độ mờ của Sprite khi chớp (0.25 - 0.5 là vừa rõ).")]
    [Range(0.1f, 0.9f)]
    [SerializeField] private float blinkAlpha = 0.35f;

    [Header("Dash SFX")]
    [Tooltip("AudioSource riêng cho Dash (tránh tranh pitch với tiếng bắn súng). Nếu để trống sẽ dùng PlayClipAtPoint.")]
    [SerializeField] private AudioSource dashAudioSource;
    [SerializeField] private AudioClip dashSfx;
    [Range(0f, 1f)]
    [SerializeField] private float dashSfxVolume = 0.7f;
    [Tooltip("Biên độ random pitch nhẹ để tiếng lướt không bị lặp đơn điệu.")]
    [SerializeField] private Vector2 dashPitchRange = new Vector2(0.95f, 1.08f);

    private PlayerStats stats;
    private Rigidbody2D rb;

    private Vector2 direction;
    private Vector2 lastDirection = Vector2.down;
    private Vector2 dashDirection;

    private bool isDashing;
    private bool isIgnoringEnemyCollision;
    private readonly List<(int layerA, int layerB)> ignoredLayerPairs = new List<(int, int)>();

    private float dashTimeRemaining;
    private float cooldownTimeRemaining;
    private float postDashInvincibleRemaining;
    private float blinkTimer;
    private bool isBlinkDimmed;
    private Color originalSpriteColor = Color.white;

    // Thuộc tính public để PlayerHealth và UI đọc trạng thái
    public bool IsDashing => isDashing;
    public bool IsInvincible => isDashing || postDashInvincibleRemaining > 0f;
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

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
            originalSpriteColor = spriteRenderer.color;

        if (dashTrail == null)
            dashTrail = GetComponentInChildren<TrailRenderer>();

        if (dashTrail != null)
            dashTrail.emitting = false;

        if (dashAudioSource != null)
        {
            dashAudioSource.playOnAwake = false;
            dashAudioSource.spatialBlend = 0f;
        }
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
        else if (postDashInvincibleRemaining > 0f)
        {
            // Đếm ngược thời gian bất tử sau khi lướt & chạy hiệu ứng chớp nhanh
            postDashInvincibleRemaining -= Time.deltaTime;
            UpdateInvincibleBlink();

            if (postDashInvincibleRemaining <= 0f)
            {
                EndPostDashInvincibility();
            }
        }

        UpdateAnimation();
    }

    private void StartDash()
    {
        isDashing = true;
        dashTimeRemaining = dashDuration;
        cooldownTimeRemaining = dashCooldown;
        postDashInvincibleRemaining = 0f;

        // Trả lại độ rõ sprite gốc nếu đang chớp dở
        RestoreSpriteAlpha();

        // Tắt va chạm vật lý với bầy quái (vẫn va chạm tường bình thường)
        SetEnemyCollisionIgnored(true);

        // Ưu tiên lướt theo hướng đang bấm WASD; nếu đứng yên thì lướt theo hướng mặt nhân vật
        dashDirection = direction.sqrMagnitude > 0.01f ? direction.normalized : lastDirection.normalized;

        if (dashTrail != null)
        {
            dashTrail.Clear();
            dashTrail.emitting = true;
        }

        PlayDashSfx();
    }

    private void PlayDashSfx()
    {
        if (dashSfx == null) return;

        if (dashAudioSource != null)
        {
            float minPitch = Mathf.Min(dashPitchRange.x, dashPitchRange.y);
            float maxPitch = Mathf.Max(dashPitchRange.x, dashPitchRange.y);
            dashAudioSource.pitch = Random.Range(minPitch, maxPitch);
            dashAudioSource.PlayOneShot(dashSfx, dashSfxVolume);
        }
        else
        {
            AudioSource.PlayClipAtPoint(dashSfx, transform.position, dashSfxVolume);
        }
    }

    private void EndDash()
    {
        isDashing = false;

        if (dashTrail != null)
        {
            dashTrail.emitting = false;
        }

        // Bật lại va chạm với quái ngay khi kết thúc cú lướt
        SetEnemyCollisionIgnored(false);

        // Kích hoạt thời gian bất tử + chớp nhanh sau khi lướt
        if (postDashInvincibleDuration > 0f)
        {
            postDashInvincibleRemaining = postDashInvincibleDuration;
            blinkTimer = 0f;
            isBlinkDimmed = true;
            SetSpriteAlpha(blinkAlpha);
        }
    }

    private void UpdateInvincibleBlink()
    {
        if (spriteRenderer == null || blinkInterval <= 0f) return;

        blinkTimer += Time.deltaTime;
        if (blinkTimer >= blinkInterval)
        {
            blinkTimer = 0f;
            isBlinkDimmed = !isBlinkDimmed;
            SetSpriteAlpha(isBlinkDimmed ? blinkAlpha : originalSpriteColor.a);
        }
    }

    private void EndPostDashInvincibility()
    {
        postDashInvincibleRemaining = 0f;
        RestoreSpriteAlpha();
    }

    private void SetSpriteAlpha(float alpha)
    {
        if (spriteRenderer == null) return;
        Color c = spriteRenderer.color;
        c.a = alpha;
        spriteRenderer.color = c;
    }

    private void RestoreSpriteAlpha()
    {
        if (spriteRenderer == null) return;
        Color c = spriteRenderer.color;
        c.a = originalSpriteColor.a;
        spriteRenderer.color = c;
        isBlinkDimmed = false;
    }

    private void SetEnemyCollisionIgnored(bool ignore)
    {
        if (isIgnoringEnemyCollision == ignore) return;
        isIgnoringEnemyCollision = ignore;

        if (ignore)
        {
            ignoredLayerPairs.Clear();
            if (passThroughLayerNames == null) return;

            // Lấy toàn bộ Layer của các Collider trên Player (gồm cả Player và object con DropShadow)
            Collider2D[] playerColliders = GetComponentsInChildren<Collider2D>(false);
            HashSet<int> playerLayers = new HashSet<int> { gameObject.layer };
            for (int i = 0; i < playerColliders.Length; i++)
            {
                if (!playerColliders[i].isTrigger)
                    playerLayers.Add(playerColliders[i].gameObject.layer);
            }

            foreach (int myLayer in playerLayers)
            {
                for (int i = 0; i < passThroughLayerNames.Length; i++)
                {
                    int targetLayer = LayerMask.NameToLayer(passThroughLayerNames[i]);
                    if (targetLayer == -1) continue;

                    // Chỉ tắt những cặp vốn đang bật va chạm để khi bật lại không làm sai Matrix gốc
                    if (!Physics2D.GetIgnoreLayerCollision(myLayer, targetLayer))
                    {
                        Physics2D.IgnoreLayerCollision(myLayer, targetLayer, true);
                        ignoredLayerPairs.Add((myLayer, targetLayer));
                    }
                }
            }
        }
        else
        {
            for (int i = 0; i < ignoredLayerPairs.Count; i++)
            {
                var pair = ignoredLayerPairs[i];
                Physics2D.IgnoreLayerCollision(pair.layerA, pair.layerB, false);
            }
            ignoredLayerPairs.Clear();
        }
    }


    private void OnDisable()
    {
        // Đảm bảo luôn khôi phục va chạm & màu sprite nếu Player bị tắt hoặc chuyển Scene giữa lúc Dash
        SetEnemyCollisionIgnored(false);
        RestoreSpriteAlpha();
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
