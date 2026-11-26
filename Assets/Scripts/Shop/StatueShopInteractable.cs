using UnityEngine;

public class StatueShopInteractable : MonoBehaviour
{
    [Header("UI & Prompt")]
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private GameObject interactPromptUI; // VD: chữ "[F] Nâng cấp"
    [SerializeField] private KeyCode interactKey = KeyCode.F;
    [SerializeField] private bool pauseGameWhenOpen = false;

    private bool isPlayerInRange;
    private bool isShopOpen;
    private bool didPauseTime;
    private float previousTimeScale = 1f;
    private CrosshairController crosshairController;
    private bool isCrosshairLockedByShop;

    private void Awake()
    {
        crosshairController = FindFirstObjectByType<CrosshairController>();
    }

    public void OpenShop()
    {
        if (shopPanel == null || isShopOpen) return;

        isShopOpen = true;
        shopPanel.SetActive(true);
        if (interactPromptUI != null) interactPromptUI.SetActive(false);

        if (pauseGameWhenOpen)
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
        if (shopPanel != null) shopPanel.SetActive(false);
        if (isPlayerInRange && interactPromptUI != null)
            interactPromptUI.SetActive(true);

        if (didPauseTime)
        {
            Time.timeScale = previousTimeScale;
            didPauseTime = false;
        }

        if (crosshairController != null && isCrosshairLockedByShop)
        {
            crosshairController.PopUIMode();
            isCrosshairLockedByShop = false;
        }
    }

    private void OnDisable()
    {
        if (isShopOpen)
            CloseShop();
    }

    private void Start()
    {
        if (shopPanel != null) shopPanel.SetActive(false);
        if (interactPromptUI != null) interactPromptUI.SetActive(false);
    }

    private void Update()
    {
        if (!isPlayerInRange) return;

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
        if (!isShopOpen && interactPromptUI != null)
            interactPromptUI.SetActive(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerInRange = false;
        if (interactPromptUI != null)
            interactPromptUI.SetActive(false);

        if (isShopOpen)
            CloseShop();
    }
}
