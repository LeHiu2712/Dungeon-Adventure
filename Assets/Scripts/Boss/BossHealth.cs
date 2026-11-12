using UnityEngine;

public class BossHealth : MonoBehaviour
{
[SerializeField]
    private int maxHealth = 500; // Máu tối đa của quái

    [Header("EXP Reward Settings")]
    [SerializeField] private int expReward = 100; // Số EXP nhận được khi tiêu diệt quái này

    private int currentHealth;
    private bool isDead = false;

    [System.Obsolete]
    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
        {
            return;
        }

        currentHealth = Mathf.Max(currentHealth - damage, 0);

        Debug.Log("Enemy Health: " + currentHealth);

        if (currentHealth == 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;

        // 1. TÌM PLAYER VÀ CỘNG EXP KHI TIÊU DIỆT BOSS
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerExperience playerExp = player.GetComponent<PlayerExperience>();
            if (playerExp != null)
            {
                playerExp.GainExperience(expReward);
                Debug.Log("Tiêu diệt thành công, nhận được " + expReward + " EXP!");
            }
        }
        // 2. Hủy đối tượng BOSS khỏi Scene
        Destroy(gameObject);
    }
}
