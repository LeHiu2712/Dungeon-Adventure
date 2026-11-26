using UnityEngine;
using TMPro;

public class VictoryPanelUI : MonoBehaviour
{
    [Header("Text References")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI summaryStatsText;

    [Header("Display Settings")]
    [SerializeField] private string victoryTitle = "VICTORY!";

    /// <summary>
    /// Đổ dữ liệu tổng kết lượt Run lên VictoryPanel
    /// </summary>
    public void ShowSummary(float elapsedTime, int playerLevel, int runScore, int totalRunGold, int bonusGold)
    {
        if (titleText != null)
        {
            titleText.text = victoryTitle;
        }

        if (summaryStatsText != null)
        {
            int minutes = Mathf.FloorToInt(elapsedTime / 60f);
            int seconds = Mathf.FloorToInt(elapsedTime % 60f);

            string bonusNote = bonusGold > 0 ? $" <color=#FFD700>(+{bonusGold} Clear Bonus)</color>" : "";

            summaryStatsText.text =
                $"Time: {minutes:00}:{seconds:00}\n" +
                $"Final Level: Lv.{playerLevel}\n" +
                $"Score: {runScore:N0}\n" +
                $"Gold Earned: {totalRunGold:N0}{bonusNote}";
        }
    }
}
