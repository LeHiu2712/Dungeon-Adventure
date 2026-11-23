using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class PlayerStat : MonoBehaviour
{
    // [Header("References")]
    // public PlayerStat playerStatUI;

    // [Header("Health Settings")]
    // public float maxHealth = 100f;
    // public float currentHealth;

    // [Header("Level and Experience Settings")]
    // public float currentlevel = 1f;
    // public float currentExp = 0f;
    // public float expToNextLevel = 100f;
    // public float expMultiplier = 1.5f;
    // void Start()
    // {
    //     currentHealth = maxHealth;
    //     if (playerStatUI != null)
    //     {
    //         playerStatUI.UpdateHealthUI(currentHealth, maxHealth);
    //         playerStatUI.UpdateExpUI(currentExp, expToNextLevel);
    //         playerStatUI.UpdateLevelText((int)currentlevel);
    //     }
    // }
    // public void TakeDamage(float damage)
    // {
    //     currentHealth -= damage;
    //     currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
    //     if (playerStatUI != null)
    //     {
    //         playerStatUI.UpdateHealthUI(currentHealth, maxHealth);
    //     }
    //     if (currentHealth <= 0)
    //     {
    //         Die();
    //     }
    // }
    // public void Die()
    // {
    //     Debug.Log("Player has died.");
    //     gameObject.SetActive(false);
    // }
    // public void Heal(float healAmount)
    // {
    //     currentHealth += healAmount;
    //     currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
    //     if (playerStatUI != null)
    //     {
    //         playerStatUI.UpdateHealthUI(currentHealth, maxHealth);
    //     }
    // }
    // public void GainExp(float exp)
    // {
    //     currentExp += exp;
    //     if (playerStatUI != null)
    //     {
    //         playerStatUI.UpdateExpUI(currentExp, expToNextLevel);
    //     }
    //     if (currentExp >= expToNextLevel)
    //     {
    //         LevelUp();
    //     }
    // }
    // public void LevelUp()
    // {
    //     currentlevel++;
    //     currentExp -= expToNextLevel;
    //     expToNextLevel *= expMultiplier;
    //     if (playerStatUI != null)
    //     {
    //         playerStatUI.UpdateLevelText((int)currentlevel);
    //         playerStatUI.UpdateExpUI(currentExp, expToNextLevel);
    //     }
    // }
    // void Update()
    // {
    //     if (Input.GetKeyDown(KeyCode.H))
    //     {
    //         Heal(10f);
    //     }
    //     if (Input.GetKeyDown(KeyCode.J))
    //     {
    //         TakeDamage(10f);
    //     }
    //     if (Input.GetKeyDown(KeyCode.K))
    //     {
    //         GainExp(50f);
    //     }
    // }
}
