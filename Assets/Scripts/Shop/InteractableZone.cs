using UnityEngine;
using UnityEngine.Events;
using TMPro;

[RequireComponent(typeof(Collider2D))]
public class InteractableZone : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private KeyCode interactKey = KeyCode.F;
    [SerializeField] private string promptMessage = "[F] Interact";
    [Tooltip("Bật nếu muốn cho phép bấm F cả khi Time.timeScale = 0 (VD: để đóng Shop bằng phím F).")]
    [SerializeField] private bool allowWhenPaused = false;

    [Header("UI Prompt (Dùng chung được cho nhiều vật thể)")]
    [SerializeField] private GameObject promptObject;
    [SerializeField] private TextMeshProUGUI promptText;

    [Header("Panels ẩn chữ [F] khi đang mở")]
    [Tooltip("Kéo ShopPanel, PausePanel, UpgradePanel, GameOverPanel vào đây.")]
    [SerializeField] private GameObject[] blockingPanels;

    [Header("Events")]
    public UnityEvent onInteract;
    public UnityEvent onPlayerEnter;
    public UnityEvent onPlayerExit;

    private bool isPlayerInRange;

    private void Start()
    {
        if (promptText == null && promptObject != null)
            promptText = promptObject.GetComponentInChildren<TextMeshProUGUI>(true);

        SetPromptVisible(false);
    }

    private void Update()
    {
        if (!isPlayerInRange) return;

        // Luôn hiện [F] khi đứng gần và không có panel nào đang bật; tự ẩn khi có panel mở
        bool anyPanelOpen = IsAnyBlockingPanelOpen();
        SetPromptVisible(!anyPanelOpen);

        if (!allowWhenPaused && Time.timeScale <= 0f) return;

        if (Input.GetKeyDown(interactKey))
        {
            onInteract?.Invoke();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerInRange = true;
        SetPromptVisible(!IsAnyBlockingPanelOpen());
        onPlayerEnter?.Invoke();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerInRange = false;
        SetPromptVisible(false);
        onPlayerExit?.Invoke();
    }

    private bool IsAnyBlockingPanelOpen()
    {
        if (blockingPanels == null) return false;

        for (int i = 0; i < blockingPanels.Length; i++)
        {
            if (blockingPanels[i] != null && blockingPanels[i].activeInHierarchy)
                return true;
        }
        return false;
    }

    public void SetPromptVisible(bool visible)
    {
        if (visible && promptText != null && promptText.text != promptMessage)
            promptText.text = promptMessage;

        GameObject targetObj = promptObject != null
            ? promptObject
            : (promptText != null ? promptText.gameObject : null);

        if (targetObj != null && targetObj.activeSelf != visible)
            targetObj.SetActive(visible);
    }
}
