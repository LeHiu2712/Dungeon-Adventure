using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerStats))]
public class PlayerExperience : MonoBehaviour
{
    [Header("Level & EXP Settings")]
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int currentExp = 0;
    [SerializeField] private int baseExpPerLevel = 100;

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
        return currentLevel * baseExpPerLevel;
    }

    private void LevelUp()
    {
        currentLevel++;
        Debug.Log($"🎉 Player đã lên cấp {currentLevel}! Mốc EXP tiếp theo: {GetExpNeededForNextLevel()}");

        // Hồi một lượng máu nhỏ khi lên cấp
        if (playerHealth != null && levelUpHealPercent > 0f)
        {
            playerHealth.HealPercent(levelUpHealPercent);
        }

        if (UpgradeManager.Instance != null)
        {
            List<UpgradeOffer> choices = UpgradeManager.Instance.GetRandomUpgradeOffers(3);
            if (choices.Count > 0 && UpgradeUI.Instance != null)
            {
                Time.timeScale = 0f;
                UpgradeUI.Instance.ShowUpgradeOptions(choices);
            }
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
}
