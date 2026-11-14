using System.Collections.Generic;
using UnityEngine;

public class PlayerExperience : MonoBehaviour
{
    [Header("Level & EXP Settings")]
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int currentExp = 0;
    [SerializeField] private int baseExpPerLevel = 100; // Số EXP cơ bản cho mỗi mốc cấp (Cấp 1 = 1 * 100 = 100 EXP)

    // Hàm nhận kinh nghiệm (gọi khi nhặt Gem hoặc tiêu diệt Enemy/Boss)
    public void GainExperience(int amount)
    {
        if (amount <= 0) return;

        currentExp += amount;
        Debug.Log("Nhận được " + amount + " EXP. Tổng EXP: " + currentExp + " / Cần để lên cấp: " + GetExpNeededForNextLevel());

        // Kiểm tra xem đủ điều kiện lên cấp chưa (dùng vòng lặp while để phòng hỏa nhận lượng EXP quá lớn lên thẳng nhiều cấp)
        while (currentExp >= GetExpNeededForNextLevel())
        {
            // Trừ đi số EXP vừa đủ để hoàn thành cấp hiện tại, giữ lại phần dư cho cấp tiếp theo
            currentExp -= GetExpNeededForNextLevel();
            LevelUp();
        }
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
        Debug.Log("🎉 CHÚ MỪNG! Player đã lên cấp " + currentLevel + "! Mốc EXP tiếp theo cần: " + GetExpNeededForNextLevel());

        // (Tùy chọn) Tăng chỉ số cho Player tại đây khi lên cấp
        // 1. Dừng thời gian game lại
        Time.timeScale = 0f;

        // 2. Lấy 3 nâng cấp ngẫu nhiên từ UpgradeManager
        if (UpgradeManager.Instance != null)
        {
            List<UpgradeData> choices = UpgradeManager.Instance.GetRandomUpgrades(3);

            // 3. Hiển thị bảng chọn nâng cấp lên màn hình UI
            // UIManager.Instance.ShowUpgradeSelectionPanel(choices);
        }
        else
        {
            Debug.LogError("⚠️ Lỗi: Không tìm thấy UpgradeManager trong Scene hiện tại! Hãy chắc chắn ngài đã tạo một GameObject chứa UpgradeManager.");
        }
        // 3. Hiển thị bảng chọn nâng cấp lên màn hình UI
        // UIManager.Instance.ShowUpgradeSelectionPanel(choices);
    }

    // Các hàm getter để hỗ trợ hiển thị lên UI sau này
    public int GetCurrentLevel() { return currentLevel; }
    public int GetCurrentExp() { return currentExp; }
}