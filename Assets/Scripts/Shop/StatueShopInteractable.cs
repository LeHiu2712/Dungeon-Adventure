using UnityEngine;
using TMPro;

public class StatueShopInteractable : MonoBehaviour
{
    [Header("UI & Prompt")]
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private GameObject interactPromptUI;
    [SerializeField] private TextMeshProUGUI promptText;
    [SerializeField] private string promptMessage = "[F] Open Upgrade Shop";
    [SerializeField] private KeyCode interactKey = KeyCode.F;
    [SerializeField] private bool pauseGameWhenOpen = true;

    [Header("Pause Blocking")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private CanvasGroup shopCanvasGroup;

    private bool isPlayerInRange;
    private bool isShopOpen;
    private bool isPromptShownByMe;
    private bool didPauseTime;
    private float previousTimeScale = 1f;
    private bool isCrosshairLockedByShop;

    private CrosshairController crosshairController;
    private PermanentUpgradeShopUI cachedShopUI;

    public bool IsShopOpen => isShopOpen;

    private void Awake()
    {
        crosshairController = FindFirstObjectByType<CrosshairController>();

        if (promptText == null && interactPromptUI != null)
            promptText = interactPromptUI.GetComponentInChildren<TextMeshProUGUI>(true);

        if (shopPanel != null)
        {
            if (shopCanvasGroup == null)
                shopCanvasGroup = shopPanel.GetComponent<CanvasGroup>();

            cachedShopUI = shopPanel.GetComponent<PermanentUpgradeShopUI>();
        }
    }

    private void Start()
    {
        if (shopPanel != null) shopPanel.SetActive(false);
        if (interactPromptUI != null) interactPromptUI.SetActive(false);
        SetShopInteractable(false);
    }

    private void Update()
    {
        // Chống kẹt trạng thái nếu nút [X] trên ShopPanel tự gọi SetActive(false)
        if (isShopOpen && (shopPanel == null || !shopPanel.activeSelf))
        {
            CleanupAfterShopClosed();
        }

        // Chỉ xử lý khi Player ở trong vùng tương tác hoặc Shop đang mở
        if (!isPlayerInRange && !isShopOpen) return;

        RefreshPrompt();

        if (IsPauseOpen() || !isPlayerInRange) return;

        if (Input.GetKeyDown(interactKey))
        {
            if (isShopOpen)
                CloseShop();
            else
                OpenShop();
        }
    }

    public bool IsPauseOpen()
    {
        if (pausePanel != null && pausePanel.activeInHierarchy) return true;
        if (GameManager.Instance != null && GameManager.Instance.IsPaused) return true;
        return false;
    }

    public bool TryCloseShop()
    {
        if (!isShopOpen) return false;
        CloseShop();
        return true;
    }

    public void RefreshPrompt()
    {
        if (interactPromptUI == null) return;

        bool shouldShow = isPlayerInRange && !isShopOpen && !IsPauseOpen();

        if (shouldShow)
        {
            if (promptText != null && promptText.text != promptMessage)
                promptText.text = promptMessage;

            if (!interactPromptUI.activeSelf)
                interactPromptUI.SetActive(true);

            isPromptShownByMe = true;
        }
        else if (isPromptShownByMe)
        {
            if (interactPromptUI.activeSelf)
                interactPromptUI.SetActive(false);

            isPromptShownByMe = false;
        }
    }

    public void OpenShop()
    {
        if (IsPauseOpen() || shopPanel == null || isShopOpen) return;

        isShopOpen = true;
        shopPanel.SetActive(true);
        SetShopInteractable(true);
        RefreshPrompt();

        if (pauseGameWhenOpen && Time.timeScale > 0f)
        {
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            didPauseTime = true;
        }

        if (crosshairController == null)
            crosshairController = FindFirstObjectByType<CrosshairController>();

        if (crosshairController != null && !isCrosshairLockedByShop)
        {
            crosshairController.PushUIMode();
            isCrosshairLockedByShop = true;
        }

        if (cachedShopUI == null)
            cachedShopUI = shopPanel.GetComponent<PermanentUpgradeShopUI>();

        if (cachedShopUI != null)
            cachedShopUI.RefreshUI();
    }

    public void CloseShop()
    {
        if (!isShopOpen) return;

        if (shopPanel != null && shopPanel.activeSelf)
            shopPanel.SetActive(false);

        CleanupAfterShopClosed();
    }

    private void CleanupAfterShopClosed()
    {
        isShopOpen = false;
        SetShopInteractable(false);
        RefreshPrompt();

        if (didPauseTime)
        {
            Time.timeScale = previousTimeScale > 0f ? previousTimeScale : 1f;
            didPauseTime = false;
        }

        if (crosshairController != null && isCrosshairLockedByShop)
        {
            crosshairController.PopUIMode();
            isCrosshairLockedByShop = false;
        }
    }

    public void SetShopInteractable(bool canInteract)
    {
        if (shopCanvasGroup != null)
        {
            shopCanvasGroup.interactable = canInteract;
            shopCanvasGroup.blocksRaycasts = canInteract;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerInRange = true;
        RefreshPrompt();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerInRange = false;
        if (isShopOpen)
            CloseShop();
        else
            RefreshPrompt();
    }

    private void OnDisable()
    {
        isPlayerInRange = false;
        if (isShopOpen)
            CloseShop();
        else
            RefreshPrompt();
    }
}
