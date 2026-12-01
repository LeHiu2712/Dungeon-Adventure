using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerStats))]
public class PlayerExperience : MonoBehaviour
{
    [Header("Level & EXP Settings")]
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int currentExp = 0;
    [SerializeField] private int baseExpPerLevel = 95;
    [Tooltip("Số mũ tăng trưởng EXP theo cấp (1.35 giúp Default đạt ~Lv60 và Build EXP đạt ~Lv90 với mật độ Swarm 4 màn).")]
    [SerializeField] private float expExponent = 1.35f;

    [Header("Level Up Heal Settings")]
    [Tooltip("Phần trăm máu tối đa được hồi mỗi khi nhân vật lên cấp.")]
    [SerializeField] private float levelUpHealPercent = 15f;

    [Header("Debug Settings")]
    [SerializeField] private bool enableDebugHotkeys = true;

    private PlayerStats stats;
    private PlayerHealth playerHealth;

    private void Awake()
    {
        stats = GetComponent<PlayerStats>();
        playerHealth = GetComponent<PlayerHealth>();
    }

    public void GainExperience(int baseAmount)
    {
        if (baseAmount <= 0) return;

        int finalAmount = Mathf.RoundToInt(baseAmount * stats.CurrentExpMultiplier);
        currentExp += finalAmount;

        while (currentExp >= GetExpNeededForNextLevel())
        {
            currentExp -= GetExpNeededForNextLevel();
            LevelUp();
        }
    }

    public int GetExpNeededForNextLevel()
    {
        float required = baseExpPerLevel * Mathf.Pow(Mathf.Max(1, currentLevel), expExponent);
        return Mathf.Max(1, Mathf.RoundToInt(required));
    }

    private void LevelUp()
    {
        currentLevel++;
        Debug.Log($"🎉 Player đã lên cấp {currentLevel}! Mốc EXP tiếp theo: {GetExpNeededForNextLevel()}");

        if (playerHealth != null && levelUpHealPercent > 0f)
        {
            playerHealth.HealPercent(levelUpHealPercent);
        }

        // Đẩy vào hàng đợi thay vì mở đè trực tiếp
        if (UpgradeUI.Instance != null)
        {
            UpgradeUI.Instance.EnqueueLevelUpUpgrade();
        }
    }

    public int GetCurrentLevel() => currentLevel;
    public int GetCurrentExp() => currentExp;
    public int CurrentExp => currentExp;
    public int CurrentLevel => currentLevel;

    private void Update()
    {
#if UNITY_EDITOR
        if (enableDebugHotkeys && Input.GetKeyDown(KeyCode.L))
        {
            int expNeeded = GetExpNeededForNextLevel() - currentExp;
            if (expNeeded > 0)
            {
                GainExperience(expNeeded);
            }
        }
#endif
    }

    public void RestoreRunExperience(int savedLevel, int savedExp)
    {
        currentLevel = Mathf.Max(1, savedLevel);
        currentExp = Mathf.Max(0, savedExp);
    }
}
