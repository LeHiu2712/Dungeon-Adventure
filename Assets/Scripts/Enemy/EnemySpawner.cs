using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Settings")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int totalEnemiesToSpawn = 5; // Số lượng quái thường cần tiêu diệt để gọi Boss
    [SerializeField] private float respawnDelay = 2f;

    [Header("Boss Settings")]
    [SerializeField] private GameObject bossPrefab;
    [SerializeField] private Transform bossSpawnPoint;

    private int enemiesRemaining;
    private int enemiesSpawnedCount = 0;
    private bool bossSpawned = false;

    void Start()
    {
        enemiesRemaining = totalEnemiesToSpawn;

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

        // Gán Spawner cho con quái vừa được sinh ra để nó biết đường gọi lại khi chết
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
        // Vẫn tiếp tục sinh quái thường nếu chưa đạt giới hạn
        if (enemiesSpawnedCount < totalEnemiesToSpawn)
        {
            StartCoroutine(SpawnEnemyWithDelay());
        }
    }

    public void OnEnemyKilled()
    {
        enemiesRemaining--;
        Debug.Log("Số quái thường còn lại cần tiêu diệt: " + enemiesRemaining);

        // Khi tiêu diệt sạch quái thường thì gọi Boss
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

        Instantiate(bossPrefab, spawnPos, Quaternion.identity);
        Debug.Log("🔥 BOSS ĐÃ XUẤT HIỆN!");
    }
}
