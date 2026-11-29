using UnityEngine;

public class DropShadow2D : MonoBehaviour
{
    [Header("Shadow Appearance")]
    [Tooltip("Để trống sẽ tự tạo bóng oval pixel mặc định dùng chung cho toàn project.")]
    [SerializeField] private Sprite customShadowSprite;
    [SerializeField] private Color shadowColor = new Color(0f, 0f, 0f, 0.45f);

    [Header("Auto Size & Position")]
    [Tooltip("Tự động căn kích thước bóng theo chiều rộng Sprite gốc.")]
    [SerializeField] private bool autoFitToSprite = true;
    [Range(0.2f, 1.5f)]
    [SerializeField] private float widthMultiplier = 0.85f;
    [Range(0.1f, 0.8f)]
    [SerializeField] private float heightMultiplier = 0.32f;
    [Tooltip("Tinh chỉnh vị trí bóng (Y âm để hạ thấp xuống chân đế).")]
    [SerializeField] private Vector2 positionOffset = new Vector2(0f, 0.04f);

    [Header("Sorting Settings")]
    [Tooltip("Nên để cùng Sorting Layer với nhân vật nhưng Order nhỏ hơn (VD: Characters, Order = -5).")]
    [SerializeField] private string shadowSortingLayer = "Characters";
    [SerializeField] private int shadowOrderInLayer = -5;

    [Header("Collision Settings")]
    [Tooltip("Tên Layer riêng cho bóng (khớp với Tags & Layers và Physics 2D Collision Matrix).")]
    [SerializeField] private string shadowLayerName = "DropShadow";
    [SerializeField] private bool enableCollider = true;
    [Tooltip("Bật nếu chỉ muốn bóng dò vùng chạm/trigger mà không đẩy vật lý.")]
    [SerializeField] private bool isTriggerCollider = false;
    [Tooltip("Tự động tính bán kính collider theo kích thước bóng; tắt để tự nhập thủ công.")]
    [SerializeField] private bool autoSizeCollider = true;
    [Tooltip("Hệ số phóng to/thu nhỏ bán kính collider khi bật Auto Size Collider.")]
    [Range(0.2f, 3.0f)]
    [SerializeField] private float colliderRadiusMultiplier = 1.25f;
    [Min(0.01f)]
    [SerializeField] private float manualColliderRadius = 0.25f;
    private Sprite lastSprite;

    private Transform shadowTransform;
    private SpriteRenderer shadowRenderer;
    private SpriteRenderer targetRenderer;
    private CircleCollider2D shadowCollider;

    private Vector3 baseLocalScale;
    private Vector3 baseLocalPosition;
    private float currentHeightOffset = 0f;

    // Cache 1 Sprite bóng duy nhất trong RAM cho toàn bộ object trong game
    private static Sprite cachedDefaultShadowSprite;

    private void Awake()
    {
        targetRenderer = GetComponent<SpriteRenderer>();
        if (targetRenderer == null)
        {
            targetRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        CreateShadowObject();
        RecalculateShadowTransform();
    }

    private void CreateShadowObject()
    {
        Transform existing = transform.Find("DropShadow");
        if (existing != null)
        {
            shadowTransform = existing;
            shadowRenderer = existing.GetComponent<SpriteRenderer>();
            if (shadowRenderer == null)
            {
                shadowRenderer = existing.gameObject.AddComponent<SpriteRenderer>();
            }
        }
        else
        {
            GameObject shadowObj = new GameObject("DropShadow");
            shadowObj.transform.SetParent(transform, false);
            shadowTransform = shadowObj.transform;
            shadowRenderer = shadowObj.AddComponent<SpriteRenderer>();
        }

        ApplyLayerToShadow(shadowTransform.gameObject);

        shadowRenderer.sprite = customShadowSprite != null
            ? customShadowSprite
            : GetOrCreateDefaultOvalSprite();

        shadowRenderer.color = shadowColor;
        shadowRenderer.sortingLayerName = shadowSortingLayer;
        shadowRenderer.sortingOrder = shadowOrderInLayer;

        SetupShadowCollider(shadowTransform.gameObject);
    }

    private void ApplyLayerToShadow(GameObject shadowObj)
    {
        if (string.IsNullOrWhiteSpace(shadowLayerName)) return;

        int layerIndex = LayerMask.NameToLayer(shadowLayerName);
        if (layerIndex != -1)
        {
            shadowObj.layer = layerIndex;
        }
        else
        {
            Debug.LogWarning($"[DropShadow2D] Layer '{shadowLayerName}' chưa tồn tại trong Tags & Layers. Đang giữ Layer mặc định.", this);
        }
    }

    private void SetupShadowCollider(GameObject shadowObj)
    {
        shadowCollider = shadowObj.GetComponent<CircleCollider2D>();

        if (!enableCollider)
        {
            if (shadowCollider != null)
            {
                shadowCollider.enabled = false;
            }
            return;
        }

        if (shadowCollider == null)
        {
            shadowCollider = shadowObj.AddComponent<CircleCollider2D>();
        }

        shadowCollider.enabled = true;
        shadowCollider.isTrigger = isTriggerCollider;
        shadowCollider.offset = Vector2.zero;
        UpdateColliderRadius();
    }

    private void UpdateColliderRadius()
    {
        if (shadowCollider == null || !shadowCollider.enabled || shadowRenderer == null || shadowRenderer.sprite == null)
            return;

        if (autoSizeCollider)
        {
            Vector2 spriteSize = shadowRenderer.sprite.bounds.size;
            float baseRadius = Mathf.Max(spriteSize.x, spriteSize.y) * 0.5f;
            shadowCollider.radius = Mathf.Max(0.01f, baseRadius * colliderRadiusMultiplier);
        }
        else
        {
            shadowCollider.radius = Mathf.Max(0.01f, manualColliderRadius);
        }
    }

    /// <summary>
    /// Tính toán kích thước và vị trí bóng nằm ngay dưới đáy Sprite (tự bù trừ Scale của object cha).
    /// </summary>
    public void RecalculateShadowTransform()
    {
        if (shadowTransform == null || shadowRenderer == null || shadowRenderer.sprite == null) return;

        Vector3 lossy = transform.lossyScale;
        float parentScaleX = Mathf.Max(0.0001f, Mathf.Abs(lossy.x));
        float parentScaleY = Mathf.Max(0.0001f, Mathf.Abs(lossy.y));

        if (autoFitToSprite && targetRenderer != null && targetRenderer.sprite != null)
        {
            Bounds worldBounds = targetRenderer.bounds;
            Vector2 spriteUnitSize = shadowRenderer.sprite.bounds.size;

            float desiredWorldWidth = worldBounds.size.x * widthMultiplier;
            float desiredWorldHeight = worldBounds.size.x * heightMultiplier;

            baseLocalScale = new Vector3(
                (desiredWorldWidth / spriteUnitSize.x) / parentScaleX,
                (desiredWorldHeight / spriteUnitSize.y) / parentScaleY,
                1f
            );

            Vector3 footWorldPos = new Vector3(worldBounds.center.x, worldBounds.min.y, transform.position.z);
            Vector3 footLocalPos = transform.InverseTransformPoint(footWorldPos);
            baseLocalPosition = new Vector3(
                footLocalPos.x + (positionOffset.x / parentScaleX),
                footLocalPos.y + (positionOffset.y / parentScaleY),
                0f
            );
        }
        else
        {
            baseLocalScale = new Vector3(widthMultiplier / parentScaleX, heightMultiplier / parentScaleY, 1f);
            baseLocalPosition = new Vector3(positionOffset.x / parentScaleX, positionOffset.y / parentScaleY, 0f);
        }

        shadowTransform.localScale = baseLocalScale;
        shadowTransform.localPosition = baseLocalPosition;
        UpdateColliderRadius();
    }

    /// <summary>
    /// Dùng cho vật thể bay/nhấp nhô (VD: ExpOrb nảy lên hoặc Tinh thể lơ lửng) để giữ bóng bám sát mặt đất.
    /// </summary>
    public void SetHeightOffset(float worldHeight)
    {
        currentHeightOffset = Mathf.Max(0f, worldHeight);
        if (shadowTransform == null) return;

        float parentScaleY = Mathf.Max(0.0001f, Mathf.Abs(transform.lossyScale.y));
        shadowTransform.localPosition = baseLocalPosition - new Vector3(0f, currentHeightOffset / parentScaleY, 0f);

        // Vật thể càng bay cao, bóng trên mặt đất càng thu nhỏ nhẹ
        float shrinkFactor = Mathf.Clamp(1f - currentHeightOffset * 0.15f, 0.55f, 1f);
        shadowTransform.localScale = baseLocalScale * shrinkFactor;
    }

    private void LateUpdate()
    {
        if (shadowTransform == null) return;

        if (autoFitToSprite && targetRenderer != null && targetRenderer.sprite != lastSprite)
        {
            lastSprite = targetRenderer.sprite;
            RecalculateShadowTransform();
        }

        float signX = transform.localScale.x < 0f ? -1f : 1f;
        Vector3 s = shadowTransform.localScale;
        s.x = Mathf.Abs(s.x) * signX;
        shadowTransform.localScale = s;
    }

    private static Sprite GetOrCreateDefaultOvalSprite()
    {
        if (cachedDefaultShadowSprite != null) return cachedDefaultShadowSprite;

        const int width = 32;
        const int height = 16;
        Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };

        Vector2 center = new Vector2((width - 1) * 0.5f, (height - 1) * 0.5f);
        float rx = width * 0.5f;
        float ry = height * 0.5f;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float dx = (x - center.x) / rx;
                float dy = (y - center.y) / ry;
                float distSq = dx * dx + dy * dy;

                if (distSq <= 0.72f)
                    tex.SetPixel(x, y, Color.white);
                else if (distSq <= 1.0f)
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, 0.5f)); // Viền bán trong suốt kiểu pixel
                else
                    tex.SetPixel(x, y, Color.clear);
            }
        }

        tex.Apply();
        cachedDefaultShadowSprite = Sprite.Create(
            tex,
            new Rect(0, 0, width, height),
            new Vector2(0.5f, 0.5f),
            32f
        );

        return cachedDefaultShadowSprite;
    }
}
