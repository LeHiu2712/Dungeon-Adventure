using System.Collections.Generic;
using UnityEngine;

public class PlayerExperience : MonoBehaviour
{
    [Header("Level & EXP Settings")]
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int currentExp = 0;
    [SerializeField] private int baseExpPerLevel = 100; // Số EXP cơ bản cho mỗi mốc cấp (Cấp 1 = 1 * 100 = 100 EXP)

    [Header("Debug Settings")]
    [SerializeField] private bool enableDebugHotkeys = true;

    // Hàm nhận kinh nghiệm (gọi khi nhặt Gem hoặc tiêu diệt Enemy/Boss)
    [Header("EXP Multiplier Settings")]
    private float totalExpBonusPercent = 0f; // Tổng % EXP cộng thêm từ nâng cấp

    // Hàm nhận kinh nghiệm từ ExpOrb (tự động nhân với hệ số EXP Multiplier)
    public void GainExperience(int baseAmount)
    {
        if (baseAmount <= 0) return;

        int finalAmount = Mathf.RoundToInt(baseAmount * (1f + totalExpBonusPercent / 100f));
        currentExp += finalAmount;

        Debug.Log($"Nhận {finalAmount} EXP (Gốc: {baseAmount}, Bonus: +{totalExpBonusPercent}%). Tổng: {currentExp}/{GetExpNeededForNextLevel()}");

        while (currentExp >= GetExpNeededForNextLevel())
        {
            currentExp -= GetExpNeededForNextLevel();
            LevelUp();
        }
    }

    // Hàm nhận nâng cấp từ UpgradeManager
    public void ApplyExpMultiplierUpgrade(float percentBonus)
    {
        totalExpBonusPercent += percentBonus;
        Debug.Log($"[Scholar's Wisdom] EXP Gain +{percentBonus}% (Total Bonus: +{totalExpBonusPercent}%)");
    }

    // Tính toán lượng EXP cần thiết dựa vào cấp độ hiện tại
    // Cấp 1 -> Cấp 2: 1 * 100 = 100 EXP
    // Cấp 2 -> Cấp 3: 2 * 100 = 200 EXP
    // Cấp 3 -> Cấp 4: 3 * 100 = 300 EXP,...
    public int GetExpNeededForNextLevel()
    {
        return currentLevel * baseExpPerLevel;
    }

    void LevelUp()
    {
        currentLevel++;
        Debug.Log("🎉 CHÚC MỪNG! Player đã lên cấp " + currentLevel + "! Mốc EXP tiếp theo cần: " + GetExpNeededForNextLevel());

        if (UpgradeManager.Instance != null)
        {
            List<UpgradeOffer> choices = UpgradeManager.Instance.GetRandomUpgradeOffers(3);


            // Nếu còn thẻ nâng cấp để chọn thì mới dừng game và hiện UI
            if (choices.Count > 0 && UpgradeUI.Instance != null)
            {
                Time.timeScale = 0f;
                UpgradeUI.Instance.ShowUpgradeOptions(choices);
            }
        }
    }


    // Các hàm getter để hỗ trợ hiển thị lên UI sau này
    public int GetCurrentLevel() { return currentLevel; }
    public int GetCurrentExp() { return currentExp; }

    public int CurrentExp => currentExp;
    public int CurrentLevel => currentLevel;

    public void SetExpData(int exp, int level)
    {
        currentLevel = Mathf.Max(1, level);
        currentExp = Mathf.Max(0, exp);

        // Gọi hàm cập nhật giao diện EXP / Level của bạn tại đây, ví dụ:
        // UpdateExpUI();
    }

    private void Update()
    {
#if UNITY_EDITOR
        if (enableDebugHotkeys && Input.GetKeyDown(KeyCode.L))
        {
            int maxExp = GetExpNeededForNextLevel();
            // Tính đúng số EXP còn thiếu để làm đầy thanh kinh nghiệm hiện tại
            // (Lưu ý: Đổi tên biến maxExp / expToNextLevel và currentExp cho khớp với biến trong file của bạn)
            int expNeeded = maxExp - currentExp;
            if (expNeeded > 0)
            {
                Debug.Log($"<color=yellow>[DEBUG]</color> Bơm đầy {expNeeded} EXP để lên cấp!");
                GainExperience(expNeeded);
            }
        }
#endif
    }
}