using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Settings")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int totalEnemiesToSpawn = 5; // Số quái cần diệt để gọi Boss
    [SerializeField] private float respawnDelay = 2f;

    [Header("Boss Settings")]
    [SerializeField] private GameObject bossPrefab;
    [SerializeField] private Transform bossSpawnPoint;

    [Header("Test / Endless Settings")]
    [SerializeField] private bool loopWavesAfterBoss = true; // Bật để lặp lại đợt quái mới sau khi diệt Boss
    [SerializeField] private int extraEnemiesPerWave = 2;    // Tăng thêm số quái ở mỗi đợt sau (tùy chọn)

    private int enemiesRemaining;
    private int enemiesSpawnedCount = 0;
    private bool bossSpawned = false;
    private int currentWave = 1;

    void Start()
    {
        StartNewWave();
    }

    private void StartNewWave()
    {
        enemiesRemaining = totalEnemiesToSpawn;
        enemiesSpawnedCount = 0;
        bossSpawned = false;

        if (enemyPrefab != null)
        {
            SpawnEnemyImmediately();
        }
        else
        {
            Debug.LogError("Chưa gán Enemy Prefab vào EnemySpawner!");
        }
    }

    public void SpawnEnemyImmediately()
    {
        if (enemiesSpawnedCount >= totalEnemiesToSpawn) return;

        GameObject enemy = Instantiate(
            enemyPrefab, transform.position, Quaternion.identity
        );

        enemiesSpawnedCount++;

        if (enemy.TryGetComponent<EnemyHealth>(out var enemyHealth))
        {
            enemyHealth.SetSpawner(this);
        }
    }

    private IEnumerator SpawnEnemyWithDelay()
    {
        yield return new WaitForSeconds(respawnDelay);
        SpawnEnemyImmediately();
    }

    public void SpawnEnemy()
    {
        if (enemiesSpawnedCount < totalEnemiesToSpawn)
        {
            StartCoroutine(SpawnEnemyWithDelay());
        }
    }

    public void OnEnemyKilled()
    {
        enemiesRemaining--;
        Debug.Log($"[Wave {currentWave}] Số quái thường còn lại: {enemiesRemaining}");

        if (enemiesRemaining <= 0 && !bossSpawned)
        {
            SpawnBoss();
        }
    }

    void SpawnBoss()
    {
        if (bossPrefab == null)
        {
            Debug.LogWarning("Đã tiêu diệt hết quái thường nhưng chưa gán Boss Prefab!");
            return;
        }

        bossSpawned = true;
        Vector3 spawnPos = bossSpawnPoint != null ? bossSpawnPoint.position : transform.position;

        GameObject boss = Instantiate(bossPrefab, spawnPos, Quaternion.identity);

        // Gán Spawner cho Boss để Boss báo lại khi chết
        if (boss.TryGetComponent<BossHealth>(out var bossHealth))
        {
            bossHealth.SetSpawner(this);
        }

        Debug.Log($"🔥 BOSS WAVE {currentWave} ĐÃ XUẤT HIỆN!");
    }

    /// <summary>
    /// Được BossHealth gọi khi Boss bị tiêu diệt
    /// </summary>
    public void OnBossKilled()
    {
        Debug.Log($"🏆 ĐÃ HẠ BOSS WAVE {currentWave}!");

        if (loopWavesAfterBoss)
        {
            currentWave++;
            totalEnemiesToSpawn += extraEnemiesPerWave;
            Debug.Log($"⚔️ Bắt đầu Wave {currentWave} ({totalEnemiesToSpawn} quái)...");
            StartCoroutine(StartNextWaveWithDelay());
        }
    }

    private IEnumerator StartNextWaveWithDelay()
    {
        yield return new WaitForSeconds(respawnDelay);
        StartNewWave();
    }
}
