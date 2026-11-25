using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerStats))]
public class PlayerExperience : MonoBehaviour
{
    [Header("Level & EXP Settings")]
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int currentExp = 0;
    [SerializeField] private int baseExpPerLevel = 100;

    [Header("Debug Settings")]
    [SerializeField] private bool enableDebugHotkeys = true;

    private PlayerStats stats;

    private void Awake()
    {
        stats = GetComponent<PlayerStats>();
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
