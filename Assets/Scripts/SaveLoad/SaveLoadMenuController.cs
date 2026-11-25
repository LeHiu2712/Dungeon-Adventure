using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SaveSlotMenuController : MonoBehaviour
{
    [Header("System & Scene")]
    [SerializeField] private SaveSystem saveSystem;
    [SerializeField] private string gameplaySceneName = "Level1";
    [SerializeField] private string mainMenuSceneName = "MainMenuScene";

    [Header("4 Fixed Slot UIs")]
    [SerializeField] private SaveSlotItemUI[] slotUIs = new SaveSlotItemUI[4];

    [Header("New Save Name Popup (Optional)")]
    [SerializeField] private GameObject newSlotPopup;
    [SerializeField] private TMP_InputField nameInputField;

    private int pendingCreateSlotIndex = -1;

    private void Start()
    {
        if (saveSystem == null) saveSystem = FindFirstObjectByType<SaveSystem>();
        if (newSlotPopup != null) newSlotPopup.SetActive(false);

        RefreshAllSlots();
    }

    public void RefreshAllSlots()
    {
        for (int i = 0; i < slotUIs.Length; i++)
        {
            if (slotUIs[i] == null) continue;
            SaveData data = saveSystem != null ? saveSystem.LoadSlot(i) : null;
            slotUIs[i].Bind(i, data, OnSlotClicked, OnDeleteSlotClicked);
        }
    }

    private void OnSlotClicked(int slotIndex)
    {
        SaveData existingData = saveSystem.LoadSlot(slotIndex);

        if (existingData != null)
        {
            // Slot đã có dữ liệu -> Chọn slot và vào game ngay
            saveSystem.SelectSlot(slotIndex);
            SceneManager.LoadScene(gameplaySceneName);
        }
        else
        {
            // Slot trống -> Mở popup nhập tên (nếu có) hoặc tạo nhanh và vào game
            if (newSlotPopup != null && nameInputField != null)
            {
                pendingCreateSlotIndex = slotIndex;
                nameInputField.text = $"Adventurer {slotIndex + 1}";
                newSlotPopup.SetActive(true);
            }
            else
            {
                CreateNewSlotAndPlay(slotIndex, $"Adventurer {slotIndex + 1}");
            }
        }
    }

    // Gắn hàm này vào nút "Confirm / Start" trên NewSlotPopup
    public void ConfirmCreateNewSlot()
    {
        if (pendingCreateSlotIndex < 0) return;

        string chosenName = string.IsNullOrWhiteSpace(nameInputField.text)
            ? $"Adventurer {pendingCreateSlotIndex + 1}"
            : nameInputField.text.Trim();

        CreateNewSlotAndPlay(pendingCreateSlotIndex, chosenName);
    }

    public void CancelCreateNewSlot()
    {
        pendingCreateSlotIndex = -1;
        if (newSlotPopup != null) newSlotPopup.SetActive(false);
    }

    private void CreateNewSlotAndPlay(int slotIndex, string playerName)
    {
        SaveData newData = new SaveData
        {
            playerName = playerName
        };

        saveSystem.SelectSlot(slotIndex);
        saveSystem.SaveSlot(slotIndex, newData);
        SceneManager.LoadScene(gameplaySceneName);
    }

    private void OnDeleteSlotClicked(int slotIndex)
    {
        saveSystem.DeleteSlot(slotIndex);
        RefreshAllSlots();
    }

    // Gắn vào nút BACK
    public void BackToMainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
