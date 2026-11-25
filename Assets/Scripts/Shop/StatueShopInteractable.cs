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

    public void OpenShop()
    {
        if (shopPanel == null) return;

        isShopOpen = true;
        shopPanel.SetActive(true);
        if (interactPromptUI != null) interactPromptUI.SetActive(false);

        if (pauseGameWhenOpen)
            Time.timeScale = 0f;

        // Refresh lại UI tiền Gold và cấp độ nâng cấp mỗi lần mở
        PermanentUpgradeShopUI shopUI = shopPanel.GetComponent<PermanentUpgradeShopUI>();
        if (shopUI != null)
            shopUI.RefreshUI();
    }

    public void CloseShop()
    {
        isShopOpen = false;
        if (shopPanel != null) shopPanel.SetActive(false);
        if (isPlayerInRange && interactPromptUI != null)
            interactPromptUI.SetActive(true);

        if (pauseGameWhenOpen)
            Time.timeScale = 1f;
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