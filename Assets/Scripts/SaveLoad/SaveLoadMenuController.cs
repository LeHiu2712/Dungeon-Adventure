using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SaveSlotMenuController : MonoBehaviour
{
    [Header("System & Scenes")]
    [SerializeField] private SaveSystem saveSystem;
    [SerializeField] private string homeBaseSceneName = "Home(Base).unity";
    [SerializeField] private string fallbackSavedSceneName = "Level1";
    [SerializeField] private string mainMenuSceneName = "MainMenuScene";

    [Header("4 Fixed Slot UIs")]
    [SerializeField] private SaveSlotItemUI[] slotUIs = new SaveSlotItemUI[4];

    [Header("New Save Name Popup (Optional)")]
    [SerializeField] private GameObject newSlotPopup;
    [SerializeField] private TMP_InputField nameInputField;

    private int pendingCreateSlotIndex = -1;
    private readonly SaveData[] loadedSlots = new SaveData[SaveSystem.MAX_SLOTS];

    private void Start()
    {
        if (SaveSystem.Instance != null) saveSystem = SaveSystem.Instance;
        else if (saveSystem == null) saveSystem = FindFirstObjectByType<SaveSystem>();

        if (newSlotPopup != null) newSlotPopup.SetActive(false);

        RefreshAllSlots();
    }

    public void RefreshAllSlots()
    {
        for (int i = 0; i < slotUIs.Length; i++)
        {
            if (slotUIs[i] == null) continue;

            int index = i;
            if (saveSystem != null)
            {
                saveSystem.LoadSlotFromServer(index, data =>
                {
                    loadedSlots[index] = data;
                    if (slotUIs[index] != null)
                    {
                        slotUIs[index].Bind(index, data, OnSlotClicked, OnDeleteSlotClicked);
                    }
                });
            }
            else
            {
                loadedSlots[index] = null;
                slotUIs[index].Bind(index, null, OnSlotClicked, OnDeleteSlotClicked);
            }
        }
    }

    private void OnSlotClicked(int slotIndex)
    {
        if (saveSystem == null) return;

        SaveData existingData = loadedSlots[slotIndex];
        Debug.Log($"[SaveSlotMenu] Clicked slotIndex={slotIndex} | hasData={existingData != null} | Gold={(existingData != null ? existingData.gold : 0)}");

        if (existingData != null)
        {
            // Đã có file lưu -> nạp dữ liệu và tiếp tục ở scene đã lưu
            saveSystem.SelectSlotWithData(slotIndex, existingData);

            string targetScene = !string.IsNullOrWhiteSpace(existingData.currentSceneName)
                ? existingData.currentSceneName
                : fallbackSavedSceneName;

            Time.timeScale = 1f;
            SceneManager.LoadScene(targetScene);
        }
        else
        {
            // Chưa có file lưu -> tạo mới và bắt đầu từ Home (Base) Scene
            if (newSlotPopup != null && nameInputField != null)
            {
                pendingCreateSlotIndex = slotIndex;
                nameInputField.text = $"Adventurer {slotIndex + 1}";
                newSlotPopup.SetActive(true);
            }
            else
            {
                CreateNewSlotAndEnterHome(slotIndex, $"Adventurer {slotIndex + 1}");
            }
        }
    }

    public void ConfirmCreateNewSlot()
    {
        if (pendingCreateSlotIndex < 0) return;

        string chosenName = string.IsNullOrWhiteSpace(nameInputField.text)
            ? $"Adventurer {pendingCreateSlotIndex + 1}"
            : nameInputField.text.Trim();

        CreateNewSlotAndEnterHome(pendingCreateSlotIndex, chosenName);
    }

    public void CancelCreateNewSlot()
    {
        pendingCreateSlotIndex = -1;
        if (newSlotPopup != null) newSlotPopup.SetActive(false);
    }

    private void CreateNewSlotAndEnterHome(int slotIndex, string playerName)
    {
        SaveData newData = new SaveData
        {
            playerName = playerName,
            currentSceneName = homeBaseSceneName,
            gold = 0,
            highestScore = 0,
            totalRuns = 0,
            totalPlayTimeSeconds = 0f
        };

        saveSystem.SelectSlotWithData(slotIndex, newData);

        Time.timeScale = 1f;
        saveSystem.SaveSlot(slotIndex, newData, _ =>
        {
            SceneManager.LoadScene(homeBaseSceneName);
        });
    }

    private void OnDeleteSlotClicked(int slotIndex)
    {
        if (saveSystem == null) return;

        saveSystem.DeleteSlot(slotIndex, _ =>
        {
            RefreshAllSlots();
        });
    }

    public void BackToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}