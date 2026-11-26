using System.Collections;
using UnityEngine;

[RequireComponent(typeof(PlayerStats))]
public class PlayerInteraction : MonoBehaviour
{
    [Header("EXP & Pickup Settings")]
    [SerializeField] private int expPerGem = 25;
    [SerializeField] private float orbMagnetSpeed = 10f;

    [Header("Level Cleared Map-Wide Vacuum")]
    [SerializeField] private float clearVacuumRadius = 100f;
    [SerializeField] private float clearVacuumSpeed = 25f;
    [SerializeField] private float clearVacuumDuration = 2.5f;

    private PlayerStats stats;
    private PlayerExperience playerExp;
    private EnemySpawner enemySpawner;

    private bool isMapVacuumActive = false;
    private Coroutine vacuumRoutine;

    private void Awake()
    {
        stats = GetComponent<PlayerStats>();
        playerExp = GetComponent<PlayerExperience>();

        if (playerExp == null)
        {
            Debug.LogWarning("Không tìm thấy component PlayerExperience trên Player!");
        }
        enemySpawner = FindFirstObjectByType<EnemySpawner>();
    }

    private void OnEnable()
    {
        if (enemySpawner == null) enemySpawner = FindFirstObjectByType<EnemySpawner>();
        if (enemySpawner != null)
        {
            enemySpawner.OnLevelClearedEvent += HandleLevelCleared;
        }
    }

    private void OnDisable()
    {
        if (enemySpawner != null)
        {
            enemySpawner.OnLevelClearedEvent -= HandleLevelCleared;
        }

        isMapVacuumActive = false;
        vacuumRoutine = null;
    }

    private void HandleLevelCleared()
    {
        if (vacuumRoutine != null) StopCoroutine(vacuumRoutine);
        vacuumRoutine = StartCoroutine(MapWideVacuumRoutine());
    }

    private IEnumerator MapWideVacuumRoutine()
    {
        isMapVacuumActive = true;
        yield return new WaitForSeconds(clearVacuumDuration);
        isMapVacuumActive = false;
        vacuumRoutine = null;
    }

    private void Update()
    {
        AttractNearbyOrbs();
    }

    private void AttractNearbyOrbs()
    {
        float pickupRange = isMapVacuumActive ? clearVacuumRadius : stats.CurrentPickupRange;
        float magnetSpeed = isMapVacuumActive ? clearVacuumSpeed : orbMagnetSpeed;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, pickupRange);

        for (int i = 0; i < hits.Length; i++)
        {
            // 1. Hút EXP Orb
            if (hits[i].CompareTag("Gem"))
            {
                ExpOrb orb = hits[i].GetComponent<ExpOrb>();
                if (orb != null && !orb.CanBePickedUp) continue;

                hits[i].transform.position = Vector3.MoveTowards(
                    hits[i].transform.position,
                    transform.position,
                    magnetSpeed * Time.deltaTime
                );
            }
            // 2. Hút Gold Coin
            else if (hits[i].CompareTag("Gold"))
            {
                GoldCoin coin = hits[i].GetComponent<GoldCoin>();
                if (coin != null && !coin.CanBePickedUp) continue;

                hits[i].transform.position = Vector3.MoveTowards(
                    hits[i].transform.position,
                    transform.position,
                    magnetSpeed * Time.deltaTime
                );
            }
        }
    }

    public float GetCurrentPickupRange() => isMapVacuumActive ? clearVacuumRadius : stats.CurrentPickupRange;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Gem"))
        {
            ExpOrb orb = collision.GetComponent<ExpOrb>();
            if (orb != null && !orb.CanBePickedUp) return;

            int gainedExp = (orb != null) ? orb.ExpValue : expPerGem;
            if (playerExp != null)
            {
                playerExp.GainExperience(gainedExp);
            }

            Destroy(collision.gameObject);
        }
        else if (collision.CompareTag("Gold"))
        {
            GoldCoin coin = collision.GetComponent<GoldCoin>();
            if (coin != null && !coin.CanBePickedUp) return;

            int gainedGold = (coin != null) ? coin.GoldValue : 1;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddRunGold(gainedGold);
            }

            Destroy(collision.gameObject);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = isMapVacuumActive ? Color.yellow : Color.cyan;
        float displayRange = (Application.isPlaying && stats != null) ? GetCurrentPickupRange() : 1f;
        Gizmos.DrawWireSphere(transform.position, displayRange);
    }
}
