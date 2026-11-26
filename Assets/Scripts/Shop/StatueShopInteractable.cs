using UnityEngine;

public class StatueShopInteractable : MonoBehaviour
{
    [Header("UI & Prompt")]
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private GameObject interactPromptUI; // VD: chữ "[F] Nâng cấp"
    [SerializeField] private KeyCode interactKey = KeyCode.F;
    [SerializeField] private bool pauseGameWhenOpen = false;

    [Header("Pause Blocking")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private CanvasGroup shopCanvasGroup;

    private bool isPlayerInRange;
    private bool isShopOpen;
    private bool didPauseTime;
    private float previousTimeScale = 1f;
    private CrosshairController crosshairController;
    private bool isCrosshairLockedByShop;

    public bool IsShopOpen => isShopOpen;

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
        if (interactPromptUI.activeSelf != shouldShow)
            interactPromptUI.SetActive(shouldShow);
    }

    private void Awake()
    {
        crosshairController = FindFirstObjectByType<CrosshairController>();
        if (shopCanvasGroup == null && shopPanel != null)
            shopCanvasGroup = shopPanel.GetComponent<CanvasGroup>();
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

        PermanentUpgradeShopUI shopUI = shopPanel.GetComponent<PermanentUpgradeShopUI>();
        if (shopUI != null)
            shopUI.RefreshUI();
    }

    public void CloseShop()
    {
        if (!isShopOpen) return;

        isShopOpen = false;
        SetShopInteractable(false);
        if (shopPanel != null) shopPanel.SetActive(false);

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

    private void OnDisable()
    {
        if (isShopOpen)
            CloseShop();

        isPlayerInRange = false;
        if (interactPromptUI != null && interactPromptUI.activeSelf)
            interactPromptUI.SetActive(false);
    }

    private void Start()
    {
        if (shopPanel != null) shopPanel.SetActive(false);
        if (interactPromptUI != null) interactPromptUI.SetActive(false);
        SetShopInteractable(false);
    }

    private void Update()
    {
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
        RefreshPrompt();

        if (isShopOpen)
            CloseShop();
    }
}