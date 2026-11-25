using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SaveSlotItemUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button slotButton;
    [SerializeField] private Button deleteButton;
    [SerializeField] private TextMeshProUGUI slotIndexText;

    [Header("Occupied Data Views")]
    [SerializeField] private GameObject occupiedContainer; // Gom 3 nhóm MainInfo, MetaInfo, TimeInfo
    [SerializeField] private TextMeshProUGUI playerNameText;
    [SerializeField] private TextMeshProUGUI runStatsText;
    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private TextMeshProUGUI upgradesText;
    [SerializeField] private TextMeshProUGUI lastSaveText;
    [SerializeField] private TextMeshProUGUI playTimeText;

    [Header("Empty View")]
    [SerializeField] private GameObject emptySlotLabel;

    public void Bind(int slotIndex, SaveData data, Action<int> onSelectCallback, Action<int> onDeleteCallback)
    {
        if (slotIndexText != null)
            slotIndexText.text = (slotIndex + 1).ToString();

        bool hasData = (data != null);

        if (occupiedContainer != null) occupiedContainer.SetActive(hasData);
        if (emptySlotLabel != null) emptySlotLabel.SetActive(!hasData);
        if (deleteButton != null) deleteButton.gameObject.SetActive(hasData);

        if (hasData)
        {
            if (playerNameText != null)
                playerNameText.text = string.IsNullOrEmpty(data.playerName) ? $"Adventurer {slotIndex + 1}" : data.playerName;

            if (runStatsText != null)
                runStatsText.text = $"Runs: {data.totalRuns}   •   Best: {data.highestScore:N0}";

            if (goldText != null)
                goldText.text = $"Gold: {data.gold:N0}";

            if (upgradesText != null)
            {
                int unlockedCount = data.unlockedPermanentUpgrades != null ? data.unlockedPermanentUpgrades.Length : 0;
                upgradesText.text = $"Upgrades: {unlockedCount}";
            }

            if (lastSaveText != null)
                lastSaveText.text = string.IsNullOrEmpty(data.lastSaveTime) ? "--/--/----" : data.lastSaveTime;

            if (playTimeText != null)
            {
                float hours = data.totalPlayTimeSeconds / 3600f;
                playTimeText.text = $"Playtime: {hours:F1} hrs";
            }
        }

        if (slotButton != null)
        {
            slotButton.onClick.RemoveAllListeners();
            slotButton.onClick.AddListener(() => onSelectCallback?.Invoke(slotIndex));
        }

        if (deleteButton != null)
        {
            deleteButton.onClick.RemoveAllListeners();
            deleteButton.onClick.AddListener(() => onDeleteCallback?.Invoke(slotIndex));
        }
    }
}
