using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public class EnemySpawnEntry
    {
        [Tooltip("Prefab của loại kẻ địch (VD: Skeleton, Ranger Skeleton, Goblin...).")]
        public GameObject enemyPrefab;

        [Tooltip("Trọng số tỉ lệ xuất hiện. Số càng lớn càng dễ spawn (VD: Quái thường = 70, Quái đánh xa = 30).")]
        [Min(0f)]
        public float spawnWeight = 10f;

        [Tooltip("Bậc độ khó tối thiểu (mỗi bậc = 30s) để loại quái này bắt đầu xuất hiện. 0 = xuất hiện ngay từ đầu.")]
        [Min(0)]
        public int minDifficultyTier = 0;
    }

    [System.Serializable]
    public class SpawnNode
    {
        public string name;
        public Transform pointTransform;
        public Vector2 direction;
        public bool isActive;
        public string blockReason;
    }

    [Header("Target & Camera Settings")]
    [Tooltip("Để trống sẽ tự tìm GameObject có tag 'Player'.")]
    [SerializeField] private Transform playerTransform;
    [Tooltip("Để trống sẽ tự dùng Camera.main.")]
    [SerializeField] private Camera targetCamera;
    [Tooltip("Khoảng đệm thêm ra ngoài mép màn hình Camera để quái không hiện hình đột ngột.")]
    [SerializeField] private float viewportPadding = 1.8f;

    [Header("Spawner Ring Settings")]
    [Tooltip("Số lượng điểm spawn vệ tinh bố trí xung quanh Player (mặc định 8 hướng).")]
    [Range(4, 16)]
    [SerializeField] private int spawnPointCount = 8;

    [Header("Tilemap & Obstacle Validation (Error-Proof)")]
    [Tooltip("Kéo Tilemap 'Ground' trong Grid của Level 1 vào đây.")]
    [SerializeField] private Tilemap groundTilemap;
    [Tooltip("Kéo Tilemap 'Wall' trong Grid của Level 1 vào đây.")]
    [SerializeField] private Tilemap wallTilemap;
    [Tooltip("Chọn Layer của Tường và Vật cản (VD: Wall, Obstacle, Props).")]
    [SerializeField] private LayerMask obstacleLayer;
    [Tooltip("Bán kính kiểm tra va chạm vật cản tại điểm spawn (nên bằng ~0.5f - 0.7f theo kích thước quái).")]
    [SerializeField] private float obstacleCheckRadius = 0.6f;

    [Header("Enemy Pool Settings (Danh sách các loại quái)")]
    [Tooltip("Thêm nhiều loại Prefab quái vào danh sách này.")]
    [SerializeField] private List<EnemySpawnEntry> enemyTypes = new List<EnemySpawnEntry>();

    [Tooltip("Số lượng quái sinh ra trong mỗi đợt ở mốc 0 giây đầu trận.")]
    [SerializeField] private int baseEnemiesPerBatch = 2;
    [Tooltip("Thời gian chờ giữa các đợt sinh quái ban đầu (giây).")]
    [SerializeField] private float baseSpawnInterval = 3.0f;
    [Tooltip("Giới hạn thời gian chờ tối thiểu giữa các đợt khi về cuối game.")]
    [SerializeField] private float minSpawnInterval = 1.0f;
    [Tooltip("Số lượng quái tối đa được phép tồn tại cùng lúc trên bản đồ để giữ ổn định FPS.")]
    [SerializeField] private int maxActiveEnemies = 60;

    [Header("Time-Based Difficulty Escalation (Mỗi 30s)")]
    [Tooltip("Chu kỳ tăng độ khó (mặc định 30 giây).")]
    [SerializeField] private float escalationInterval = 30f;
    [Tooltip("Số quái cộng thêm vào mỗi đợt sau mỗi chu kỳ 30s.")]
    [SerializeField] private int extraEnemiesPerTier = 1;
    [Tooltip("Giảm thời gian chờ giữa các đợt sau mỗi chu kỳ 30s (0 nếu muốn giữ nguyên nhịp).")]
    [SerializeField] private float intervalReductionPerTier = 0.15f;

    [Header("Timed Boss Settings")]
    [SerializeField] private bool enableTimedBoss = true;
    [SerializeField] private GameObject bossPrefab;
    [Tooltip("Chu kỳ xuất hiện Boss theo thời gian (giây). VD: 120s = 2 phút.")]
    [SerializeField] private float bossSpawnInterval = 120f;
    [Tooltip("Số Boss tối đa cùng tồn tại trên sân.")]
    [SerializeField] private int maxActiveBosses = 1;

    [Header("Runtime Debug Info (Read-Only)")]
    [SerializeField] private float survivalTimer = 0f;
    [SerializeField] private int difficultyTier = 0;
    [SerializeField] private int activeEnemiesCount = 0;
    [SerializeField] private int activeBossesCount = 0;

    private readonly List<SpawnNode> spawnNodes = new List<SpawnNode>();
    private float spawnTimer = 0f;
    private float nextEscalationTime;
    private float nextBossTime;

    private void Awake()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                playerTransform = playerObj.transform;
            }
        }

        InitializeSpawnNodes();
    }

    private void Start()
    {
        if (enemyTypes == null || enemyTypes.Count == 0)
        {
            Debug.LogError("[EnemySpawner] Danh sách Enemy Types đang trống! Hãy thêm ít nhất 1 Enemy Prefab vào Inspector.");
        }

        if (groundTilemap == null)
        {
            Debug.LogWarning("[EnemySpawner] Chưa gán Ground Tilemap! Hệ thống sẽ không kiểm tra được rìa ngoài bản đồ.");
        }

        nextEscalationTime = escalationInterval;
        nextBossTime = bossSpawnInterval;
        spawnTimer = 0.5f;
    }

    private void InitializeSpawnNodes()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
        spawnNodes.Clear();

        float angleStep = 360f / spawnPointCount;

        for (int i = 0; i < spawnPointCount; i++)
        {
            float angleDeg = i * angleStep;
            float angleRad = angleDeg * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad)).normalized;

            GameObject nodeObj = new GameObject($"SpawnPoint_{i + 1}_{Mathf.RoundToInt(angleDeg)}deg");
            nodeObj.transform.SetParent(transform);

            SpawnNode node = new SpawnNode
            {
                name = nodeObj.name,
                pointTransform = nodeObj.transform,
                direction = dir,
                isActive = false,
                blockReason = "Initializing"
            };

            spawnNodes.Add(node);
        }
    }

    private void Update()
    {
        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) playerTransform = playerObj.transform;
            else return;
        }

        UpdateSpawnerRingPositions();

        survivalTimer += Time.deltaTime;
        HandleDifficultyEscalation();
        HandleTimedBossSpawn();

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            SpawnEnemyBatch();
            spawnTimer = GetCurrentSpawnInterval();
        }
    }

    private void UpdateSpawnerRingPositions()
    {
        transform.position = playerTransform.position;

        if (targetCamera == null) targetCamera = Camera.main;

        float halfHeight = targetCamera != null ? targetCamera.orthographicSize : 5f;
        float halfWidth = targetCamera != null ? halfHeight * targetCamera.aspect : 9f;

        float radiusX = halfWidth + viewportPadding;
        float radiusY = halfHeight + viewportPadding;

        for (int i = 0; i < spawnNodes.Count; i++)
        {
            SpawnNode node = spawnNodes[i];
            Vector3 offset = new Vector3(
                node.direction.x * radiusX,
                node.direction.y * radiusY,
                0f
            );

            Vector3 worldPos = playerTransform.position + offset;
            worldPos.z = 0f;
            node.pointTransform.position = worldPos;

            node.isActive = IsPositionWalkable(worldPos, out node.blockReason);
        }
    }

    private bool IsPositionWalkable(Vector3 worldPos, out string reason)
    {
        if (groundTilemap != null)
        {
            Vector3Int groundCell = groundTilemap.WorldToCell(worldPos);
            if (!groundTilemap.HasTile(groundCell))
            {
                reason = "Ngoài rìa map (Không có Ground Tile)";
                return false;
            }
        }

        if (wallTilemap != null)
        {
            Vector3Int wallCell = wallTilemap.WorldToCell(worldPos);
            if (wallTilemap.HasTile(wallCell))
            {
                reason = "Chạm Wall Tilemap";
                return false;
            }
        }

        if (obstacleLayer.value != 0)
        {
            Collider2D hit = Physics2D.OverlapCircle(worldPos, obstacleCheckRadius, obstacleLayer);
            if (hit != null)
            {
                reason = $"Vướng vật cản ({hit.name})";
                return false;
            }
        }

        reason = "Hợp lệ";
        return true;
    }

    private void HandleDifficultyEscalation()
    {
        if (escalationInterval <= 0f) return;

        if (survivalTimer >= nextEscalationTime)
        {
            difficultyTier++;
            nextEscalationTime += escalationInterval;

            Debug.Log($"<color=yellow>[DIFFICULTY UP - Tier {difficultyTier}]</color> " +
                      $"Thời gian: {Mathf.FloorToInt(survivalTimer)}s | " +
                      $"Quái mỗi đợt: {GetCurrentBatchSize()} | " +
                      $"Nhịp spawn: {GetCurrentSpawnInterval():F2}s");
        }
    }

    private void HandleTimedBossSpawn()
    {
        if (!enableTimedBoss || bossPrefab == null || bossSpawnInterval <= 0f) return;

        if (survivalTimer >= nextBossTime)
        {
            nextBossTime += bossSpawnInterval;

            if (activeBossesCount < maxActiveBosses)
            {
                SpawnBoss();
            }
        }
    }

    public int GetCurrentBatchSize()
    {
        return Mathf.Max(1, baseEnemiesPerBatch + (difficultyTier * extraEnemiesPerTier));
    }

    public float GetCurrentSpawnInterval()
    {
        float interval = baseSpawnInterval - (difficultyTier * intervalReductionPerTier);
        return Mathf.Max(minSpawnInterval, interval);
    }

    /// <summary>
    /// Chọn ngẫu nhiên 1 Prefab quái từ danh sách dựa theo trọng số (Weighted Random)
    /// và điều kiện mốc độ khó hiện tại.
    /// </summary>
    private GameObject GetRandomEnemyPrefab()
    {
        if (enemyTypes == null || enemyTypes.Count == 0) return null;

        float totalWeight = 0f;
        List<EnemySpawnEntry> eligibleEntries = new List<EnemySpawnEntry>();

        for (int i = 0; i < enemyTypes.Count; i++)
        {
            EnemySpawnEntry entry = enemyTypes[i];
            if (entry == null || entry.enemyPrefab == null) continue;
            if (difficultyTier < entry.minDifficultyTier) continue;

            float weight = Mathf.Max(0f, entry.spawnWeight);
            if (weight > 0f)
            {
                eligibleEntries.Add(entry);
                totalWeight += weight;
            }
        }

        if (eligibleEntries.Count == 0) return null;

        float randomValue = Random.Range(0f, totalWeight);
        float cumulativeWeight = 0f;

        for (int i = 0; i < eligibleEntries.Count; i++)
        {
            cumulativeWeight += eligibleEntries[i].spawnWeight;
            if (randomValue <= cumulativeWeight)
            {
                return eligibleEntries[i].enemyPrefab;
            }
        }

        return eligibleEntries[eligibleEntries.Count - 1].enemyPrefab;
    }

    public void SpawnEnemyBatch()
    {
        if (enemyTypes == null || enemyTypes.Count == 0) return;
        if (activeEnemiesCount >= maxActiveEnemies) return;

        List<SpawnNode> validNodes = new List<SpawnNode>();
        for (int i = 0; i < spawnNodes.Count; i++)
        {
            if (spawnNodes[i].isActive)
            {
                validNodes.Add(spawnNodes[i]);
            }
        }

        if (validNodes.Count == 0)
        {
            Debug.LogWarning("[EnemySpawner] Tất cả các điểm spawn ngoài camera đều đang chạm tường hoặc ngoài rìa map. Tạm hoãn đợt spawn này.");
            return;
        }

        int batchCount = GetCurrentBatchSize();
        int remainingCapacity = maxActiveEnemies - activeEnemiesCount;
        int actualToSpawn = Mathf.Min(batchCount, remainingCapacity);

        for (int i = 0; i < actualToSpawn; i++)
        {
            // Mỗi con quái trong đợt sẽ được bốc ngẫu nhiên loại Prefab riêng
            GameObject selectedPrefab = GetRandomEnemyPrefab();
            if (selectedPrefab == null) continue;

            SpawnNode chosenNode = validNodes[Random.Range(0, validNodes.Count)];

            Vector2 jitter = Random.insideUnitCircle * 0.35f;
            Vector3 candidatePos = chosenNode.pointTransform.position + (Vector3)jitter;
            Vector3 finalPos = IsPositionWalkable(candidatePos, out _) ? candidatePos : chosenNode.pointTransform.position;

            GameObject enemy = Instantiate(selectedPrefab, finalPos, Quaternion.identity);
            activeEnemiesCount++;

            if (enemy.TryGetComponent<EnemyHealth>(out var enemyHealth))
            {
                enemyHealth.SetSpawner(this);
            }
        }
    }

    public void SpawnBoss()
    {
        if (bossPrefab == null) return;

        List<SpawnNode> validNodes = new List<SpawnNode>();
        for (int i = 0; i < spawnNodes.Count; i++)
        {
            if (spawnNodes[i].isActive)
            {
                validNodes.Add(spawnNodes[i]);
            }
        }

        if (validNodes.Count == 0)
        {
            Debug.LogWarning("[EnemySpawner] Không tìm thấy điểm spawn hợp lệ ngoài camera để gọi Boss!");
            return;
        }

        SpawnNode chosenNode = validNodes[Random.Range(0, validNodes.Count)];
        GameObject boss = Instantiate(bossPrefab, chosenNode.pointTransform.position, Quaternion.identity);
        activeBossesCount++;

        if (boss.TryGetComponent<BossHealth>(out var bossHealth))
        {
            bossHealth.SetSpawner(this);
        }

        Debug.Log($"🔥 BOSS ĐÃ XUẤT HIỆN tại {chosenNode.name} (Mốc {Mathf.FloorToInt(survivalTimer)}s)!");
    }

    // Giữ lại để tương thích ngược với EnemyHealth và BossHealth hiện tại
    public void SpawnEnemy() { }

    public void OnEnemyKilled()
    {
        activeEnemiesCount = Mathf.Max(0, activeEnemiesCount - 1);
    }

    public void OnBossKilled()
    {
        activeBossesCount = Mathf.Max(0, activeBossesCount - 1);
        Debug.Log($"🏆 ĐÃ HẠ BOSS tại mốc {Mathf.FloorToInt(survivalTimer)}s!");
    }

    private void OnDrawGizmos()
    {
        if (spawnNodes == null || spawnNodes.Count == 0) return;

        for (int i = 0; i < spawnNodes.Count; i++)
        {
            SpawnNode node = spawnNodes[i];
            if (node.pointTransform == null) continue;

            Gizmos.color = node.isActive ? Color.green : Color.red;
            Gizmos.DrawWireSphere(node.pointTransform.position, obstacleCheckRadius);
            Gizmos.DrawSphere(node.pointTransform.position, 0.2f);

            if (playerTransform != null)
            {
                Gizmos.color = node.isActive ? new Color(0f, 1f, 0f, 0.25f) : new Color(1f, 0f, 0f, 0.15f);
                Gizmos.DrawLine(playerTransform.position, node.pointTransform.position);
            }
        }
    }
}
