using UnityEngine;

public class LevelExitAltar : MonoBehaviour
{
    [Header("References (Auto-Find if Empty)")]
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private InteractableZone interactableZone;
    [Tooltip("Kéo CircleCollider2D (Is Trigger) vào đây. Nếu để trống sẽ tự tìm Collider có Is Trigger.")]
    [SerializeField] private Collider2D triggerCollider;

    [Header("Rune Activation Visuals")]
    [Tooltip("Kéo object con 'Rune' bên trong PF Props - Altar 01 vào đây (để trống sẽ tự tìm theo tên 'Rune').")]
    [SerializeField] private GameObject runeObject;
    [Tooltip("Bật để chữ Rune phát sáng nhịp thở nhẹ nhàng sau khi Altar kích hoạt.")]
    [SerializeField] private bool pulseRuneGlow = true;
    [SerializeField] private float pulseSpeed = 3.0f;
    [Range(0.2f, 1f)]
    [SerializeField] private float minRuneAlpha = 0.55f;
    [Range(0.2f, 1f)]
    [SerializeField] private float maxRuneAlpha = 1.0f;

    [Header("Extra Effects (Tùy chọn)")]
    [Tooltip("Thêm ParticleSystem hoặc Light 2D khác nếu muốn bật kèm cùng Rune.")]
    [SerializeField] private GameObject[] extraActivatedEffects;

    [Header("Settings")]
    [Tooltip("Để false cho Level 1 -> Level 4. Riêng Level 5 (Final Boss) bật true để không mở cổng qua màn.")]
    [SerializeField] private bool isFinalLevel = false;
    [SerializeField] private OffscreenTarget offscreenTarget;

    private SpriteRenderer[] runeRenderers;
    private bool isActivated = false;

    public bool IsActivated => isActivated;

    private void Awake()
    {
        if (enemySpawner == null)
            enemySpawner = FindFirstObjectByType<EnemySpawner>();

        if (interactableZone == null)
            interactableZone = GetComponent<InteractableZone>();

        // Tự động tìm đúng Collider có tích Is Trigger (tránh tắt nhầm BoxCollider2D vật cản)
        if (triggerCollider == null)
        {
            Collider2D[] colliders = GetComponents<Collider2D>();
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i].isTrigger)
                {
                    triggerCollider = colliders[i];
                    break;
                }
            }
        }

        // Tự động tìm object con 'Rune' bên trong PF Props - Altar 01
        if (runeObject == null)
        {
            Transform runeTransform = transform.Find("Rune");
            if (runeTransform != null)
                runeObject = runeTransform.gameObject;
        }

        if (runeObject != null)
        {
            runeRenderers = runeObject.GetComponentsInChildren<SpriteRenderer>(true);
        }

        if (offscreenTarget == null)
            offscreenTarget = GetComponent<OffscreenTarget>();

    }

    private void Start()
    {
        // Mặc định tắt Rune & khóa tương tác khi mới vào màn
        SetAltarState(false);
    }

    private void OnEnable()
    {
        if (enemySpawner == null)
            enemySpawner = FindFirstObjectByType<EnemySpawner>();

        if (enemySpawner != null)
        {
            enemySpawner.OnLevelClearedEvent += HandleLevelCleared;
        }
    }

    private void OnDisable()
    {
        if (enemySpawner != null)
        {
            enemySpawner.OnLevelClearedEvent -= HandleLevelCleared;
        }
    }

    private void Update()
    {
        if (!isActivated || !pulseRuneGlow || runeRenderers == null || runeRenderers.Length == 0)
            return;

        // Hiệu ứng chữ Rune sáng mờ nhịp nhàng tạo cảm giác cổng ma thuật đã mở
        float t = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;
        float alpha = Mathf.Lerp(minRuneAlpha, maxRuneAlpha, t);

        for (int i = 0; i < runeRenderers.Length; i++)
        {
            if (runeRenderers[i] == null) continue;
            Color c = runeRenderers[i].color;
            c.a = alpha;
            runeRenderers[i].color = c;
        }
    }

    private void HandleLevelCleared()
    {
        if (isFinalLevel) return;
        ActivateAltar();
    }

    public void ActivateAltar()
    {
        if (isActivated) return;
        SetAltarState(true);
        Debug.Log("<color=cyan>[LevelExitAltar]</color> Rune đã phát sáng! Altar kích hoạt — nhấn [F] để sang màn tiếp theo.");
    }

    private void SetAltarState(bool active)
    {
        isActivated = active;

        // 1. Bật / Tắt chữ Rune phát sáng
        if (runeObject != null)
        {
            runeObject.SetActive(active);
        }

        // 2. Bật / Tắt các hiệu ứng phụ (nếu có)
        if (extraActivatedEffects != null)
        {
            for (int i = 0; i < extraActivatedEffects.Length; i++)
            {
                if (extraActivatedEffects[i] != null)
                    extraActivatedEffects[i].SetActive(active);
            }
        }

        // 3. Khóa / Mở khóa vùng tương tác [F]
        if (interactableZone != null)
        {
            if (!active) interactableZone.SetPromptVisible(false);
            interactableZone.enabled = active;
        }

        if (triggerCollider != null)
        {
            triggerCollider.enabled = active;
        }

        if (offscreenTarget != null)
            offscreenTarget.enabled = active;

    }
}
