using System.Collections;
using UnityEngine;

public class HitFlashEffect : MonoBehaviour
{
    [Header("Flash Settings")]
    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private float flashDuration = 0.1f; // Thời gian chớp sáng (0.08s - 0.12s là vừa đẹp)

    private SpriteRenderer spriteRenderer;
    private MaterialPropertyBlock propBlock;
    private Coroutine flashRoutine;

    private static readonly int FlashColorID = Shader.PropertyToID("_FlashColor");
    private static readonly int FlashAmountID = Shader.PropertyToID("_FlashAmount");

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
        propBlock = new MaterialPropertyBlock();
    }

    /// <summary>
    /// Gọi hàm này mỗi khi kẻ địch nhận sát thương
    /// </summary>
    public void TriggerFlash()
    {
        if (spriteRenderer == null) return;

        // Nếu đang chớp dở mà dính đòn tiếp thì reset lại thời gian chớp
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }
        flashRoutine = StartCoroutine(FlashCoroutine());
    }

    private IEnumerator FlashCoroutine()
    {
        SetFlash(1f);
        yield return new WaitForSeconds(flashDuration);
        SetFlash(0f);
        flashRoutine = null;
    }

    private void SetFlash(float amount)
    {
        spriteRenderer.GetPropertyBlock(propBlock);
        propBlock.SetColor(FlashColorID, flashColor);
        propBlock.SetFloat(FlashAmountID, amount);
        spriteRenderer.SetPropertyBlock(propBlock);
    }
}
