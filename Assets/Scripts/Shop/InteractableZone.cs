using UnityEngine;
using UnityEngine.Events;
using TMPro;

[RequireComponent(typeof(Collider2D))]
public class InteractableZone : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private KeyCode interactKey = KeyCode.F;
    [SerializeField] private string promptMessage = "[F] Interact";
    [Tooltip("Bật nếu muốn cho phép bấm F cả khi Time.timeScale = 0.")]
    [SerializeField] private bool allowWhenPaused = false;

    [Header("UI Prompt (Dùng chung được cho nhiều vật thể)")]
    [SerializeField] private GameObject promptObject;
    [SerializeField] private TextMeshProUGUI promptText;

    [Header("Panels ẩn chữ [F] & chặn tương tác khi đang mở")]
    [Tooltip("Kéo ShopPanel, PausePanel, UpgradePanel, GameOverPanel, VictoryPanel vào đây.")]
    [SerializeField] private GameObject[] blockingPanels;

    [Header("Events")]
    public UnityEvent onInteract;
    public UnityEvent onPlayerEnter;
    public UnityEvent onPlayerExit;

    private bool isPlayerInRange;
    private bool isPromptShownByMe;

    private void Awake()
    {
        if (promptText == null && promptObject != null)
            promptText = promptObject.GetComponentInChildren<TextMeshProUGUI>(true);
    }

    private void Start()
    {
        GameObject targetObj = GetPromptTargetObject();
        if (targetObj != null && targetObj.activeSelf)
            targetObj.SetActive(false);
    }

    private void Update()
    {
        if (!isPlayerInRange) return;

        bool isBlocked = IsBlocked();
        SetPromptVisible(!isBlocked);

        if (isBlocked) return;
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
        SetPromptVisible(!IsBlocked());
        onPlayerEnter?.Invoke();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerInRange = false;
        SetPromptVisible(false);
        onPlayerExit?.Invoke();
    }

    private void OnDisable()
    {
        isPlayerInRange = false;
        SetPromptVisible(false);
    }

    private bool IsBlocked()
    {
        if (GameManager.Instance != null && (GameManager.Instance.IsPaused || GameManager.Instance.IsRunEnded))
            return true;

        if (blockingPanels == null) return false;

        for (int i = 0; i < blockingPanels.Length; i++)
        {
            if (blockingPanels[i] != null && blockingPanels[i].activeInHierarchy)
                return true;
        }
        return false;
    }

    private GameObject GetPromptTargetObject()
    {
        return promptObject != null
            ? promptObject
            : (promptText != null ? promptText.gameObject : null);
    }

    public void SetPromptVisible(bool visible)
    {
        GameObject targetObj = GetPromptTargetObject();
        if (targetObj == null) return;

        if (visible)
        {
            if (promptText != null && promptText.text != promptMessage)
                promptText.text = promptMessage;

            if (!targetObj.activeSelf)
                targetObj.SetActive(true);

            isPromptShownByMe = true;
        }
        else if (isPromptShownByMe)
        {
            if (targetObj.activeSelf)
                targetObj.SetActive(false);

            isPromptShownByMe = false;
        }
    }
}
