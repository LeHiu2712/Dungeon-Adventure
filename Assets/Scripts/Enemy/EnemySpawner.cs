using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

public class EnemySpawner : MonoBehaviour
{
    public enum LevelPhase
    {
        Farming,
        BossFight,
        Cleared
    }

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
    [Tooltip("Kéo Tilemap 'Ground' trong Grid của Level vào đây.")]
    [SerializeField] private Tilemap groundTilemap;
    [Tooltip("Kéo Tilemap 'Wall' trong Grid của Level vào đây.")]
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

    [Header("Enemy Stat Scaling (Theo Màn & Theo Thời Gian)")]
    [Tooltip("Hệ số gốc của màn hiện tại (VD: Level 1 = 1.0, Level 2 = 1.25, Level 3 = 1.5...).")]
    [SerializeField] private float levelHpMultiplier = 1.0f;
    [SerializeField] private float levelDamageMultiplier = 1.0f;
    [SerializeField] private float levelSpeedMultiplier = 1.0f;
    [SerializeField] private float levelExpMultiplier = 1.0f;
    [SerializeField] private float levelGoldMultiplier = 1.0f;

    [Tooltip("Tỉ lệ cộng thêm sau mỗi bậc 30s trong màn (VD: 0.1 = +10% mỗi 30s).")]
    [SerializeField] private float hpBonusPerTier = 0.10f;
    [SerializeField] private float damageBonusPerTier = 0.05f;
    [SerializeField] private float speedBonusPerTier = 0.02f;
    [SerializeField] private float expBonusPerTier = 0.10f;
    [SerializeField] private float goldBonusPerTier = 0.10f;

    [Header("Timed Boss & Boss Fight Pacing")]
    [SerializeField] private bool enableTimedBoss = true;
    [SerializeField] private GameObject bossPrefab;
    [FormerlySerializedAs("bossSpawnInterval")]
    [Tooltip("Thời gian kể từ đầu màn cho đến khi Boss xuất hiện (giây). VD: 120s = 2 phút.")]
    [SerializeField] private float bossSpawnTime = 120f;
    [Tooltip("Bật nếu muốn áp dụng Level Scaling lên Boss (tắt nếu đồng đội tự cân bằng từng Prefab Boss).")]
    [SerializeField] private bool applyScalingToBoss = false;

    [Tooltip("Hệ số giảm số quái mỗi đợt khi đang đánh Boss (0.5 = giảm 50%).")]
    [Range(0.2f, 0.8f)]
    [SerializeField] private float bossFightBatchMultiplier = 0.5f;
    [Tooltip("Hệ số giãn thời gian giữa các đợt spawn khi đang đánh Boss (1.5 = chậm hơn 50%).")]
    [Range(1.0f, 2.5f)]
    [SerializeField] private float bossFightIntervalMultiplier = 1.5f;
    [Tooltip("Tỉ lệ giới hạn quái tối đa trên sân khi đang đánh Boss (0.5 = tối đa 50% trần gốc).")]
    [Range(0.2f, 1.0f)]
    [SerializeField] private float bossFightMaxEnemiesMultiplier = 0.5f;
    [Tooltip("Tự động dọn dẹp quái thường còn sót lại ngay khi hạ Boss để người chơi an toàn đi vào Altar.")]
    [SerializeField] private bool clearRemainingEnemiesOnBossDeath = true;

    [Header("Phase Events (Kết nối UI / Altar / Victory)")]
    public UnityEvent onBossSpawned;
    public UnityEvent onLevelCleared;

    // C# Events để các Manager (Altar, Banner UI, Victory) đăng ký bằng code
    public event Action OnBossSpawnedEvent;
    public event Action OnLevelClearedEvent;

    [Header("Runtime Debug Info (Read-Only)")]
    [SerializeField] private LevelPhase currentPhase = LevelPhase.Farming;
    [SerializeField] private float survivalTimer = 0f;
    [SerializeField] private int difficultyTier = 0;
    [SerializeField] private int activeEnemiesCount = 0;
    [SerializeField] private int activeBossesCount = 0;
    [SerializeField] private bool hasBossSpawned = false;

    private readonly List<SpawnNode> spawnNodes = new List<SpawnNode>();
    private readonly List<GameObject> activeRegularEnemies = new List<GameObject>();
    private float spawnTimer = 0f;
    private float nextEscalationTime;

    // --- PUBLIC PROPERTIES CHO UI & CÁC HỆ THỐNG KHÁC ---
    public LevelPhase CurrentPhase => currentPhase;
    public bool IsBossTimerEnabled => enableTimedBoss && bossPrefab != null && bossSpawnTime > 0f;
    public bool HasBossSpawned => hasBossSpawned;
    public bool IsLevelCleared => currentPhase == LevelPhase.Cleared;
    public float BossArrivalProgress => (bossSpawnTime > 0f) ? Mathf.Clamp01(survivalTimer / bossSpawnTime) : 1f;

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

        currentPhase = LevelPhase.Farming;
        nextEscalationTime = escalationInterval;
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
        // Đã hoàn thành màn chơi -> ngừng toàn bộ nhịp spawn
        if (currentPhase == LevelPhase.Cleared) return;

        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) playerTransform = playerObj.transform;
            else return;
        }

        UpdateSpawnerRingPositions();

        survivalTimer += Time.deltaTime;

        // Chỉ leo thang độ khó và đếm giờ gọi Boss trong pha Farming
        if (currentPhase == LevelPhase.Farming)
        {
            HandleDifficultyEscalation();
            HandleTimedBossSpawn();
        }

        // Vẫn spawn quái thường ở cả pha Farming và BossFight (pha BossFight sẽ tự giảm lưu lượng)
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
                      $"HP x{GetCurrentHpMultiplier():F2} | DMG x{GetCurrentDamageMultiplier():F2} | " +
                      $"Quái mỗi đợt: {GetCurrentBatchSize()} | " +
                      $"Nhịp spawn: {GetCurrentSpawnInterval():F2}s");
        }
    }

    private void HandleTimedBossSpawn()
    {
        if (!IsBossTimerEnabled || hasBossSpawned) return;

        if (survivalTimer >= bossSpawnTime)
        {
            SpawnBoss();
        }
    }

    // --- TÍNH TOÁN HỆ SỐ SCALING HIỆN TẠI ---
    public float GetCurrentHpMultiplier() => levelHpMultiplier * (1f + difficultyTier * hpBonusPerTier);
    public float GetCurrentDamageMultiplier() => levelDamageMultiplier * (1f + difficultyTier * damageBonusPerTier);
    public float GetCurrentSpeedMultiplier() => levelSpeedMultiplier * (1f + difficultyTier * speedBonusPerTier);
    public float GetCurrentExpMultiplier() => levelExpMultiplier * (1f + difficultyTier * expBonusPerTier);
    public float GetCurrentGoldMultiplier() => levelGoldMultiplier * (1f + difficultyTier * goldBonusPerTier);

    private void ApplyScalingToInstance(GameObject enemyObj)
    {
        float hpMult = GetCurrentHpMultiplier();
        float dmgMult = GetCurrentDamageMultiplier();
        float spdMult = GetCurrentSpeedMultiplier();
        float expMult = GetCurrentExpMultiplier();
        float goldMult = GetCurrentGoldMultiplier();

        IEnemyScalable[] scalables = enemyObj.GetComponents<IEnemyScalable>();
        for (int i = 0; i < scalables.Length; i++)
        {
            scalables[i].ApplyDifficultyScaling(hpMult, dmgMult, spdMult, expMult, goldMult);
        }
    }

    // --- ĐIỀU TIẾT SỐ LƯỢNG QUÁI THEO PHA ---
    public int GetCurrentBatchSize()
    {
        int normalBatch = Mathf.Max(1, baseEnemiesPerBatch + (difficultyTier * extraEnemiesPerTier));
        if (currentPhase == LevelPhase.BossFight)
        {
            return Mathf.Max(1, Mathf.RoundToInt(normalBatch * bossFightBatchMultiplier));
        }
        return normalBatch;
    }

    public float GetCurrentSpawnInterval()
    {
        float interval = baseSpawnInterval - (difficultyTier * intervalReductionPerTier);
        interval = Mathf.Max(minSpawnInterval, interval);

        if (currentPhase == LevelPhase.BossFight)
        {
            return interval * bossFightIntervalMultiplier;
        }
        return interval;
    }

    public int GetCurrentMaxActiveEnemies()
    {
        if (currentPhase == LevelPhase.BossFight)
        {
            return Mathf.Max(1, Mathf.RoundToInt(maxActiveEnemies * bossFightMaxEnemiesMultiplier));
        }
        return maxActiveEnemies;
    }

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
        if (currentPhase == LevelPhase.Cleared) return;
        if (enemyTypes == null || enemyTypes.Count == 0) return;

        CleanupNullEnemies();
        int currentCap = GetCurrentMaxActiveEnemies();
        if (activeEnemiesCount >= currentCap) return;

        List<SpawnNode> validNodes = GetValidNodes();
        if (validNodes.Count == 0)
        {
            Debug.LogWarning("[EnemySpawner] Tất cả các điểm spawn ngoài camera đều đang chạm tường hoặc ngoài rìa map. Tạm hoãn đợt spawn này.");
            return;
        }

        int batchCount = GetCurrentBatchSize();
        int remainingCapacity = currentCap - activeEnemiesCount;
        int actualToSpawn = Mathf.Min(batchCount, remainingCapacity);

        for (int i = 0; i < actualToSpawn; i++)
        {
            GameObject selectedPrefab = GetRandomEnemyPrefab();
            if (selectedPrefab == null) continue;

            SpawnNode chosenNode = validNodes[Random.Range(0, validNodes.Count)];

            Vector2 jitter = Random.insideUnitCircle * 0.35f;
            Vector3 candidatePos = chosenNode.pointTransform.position + (Vector3)jitter;
            Vector3 finalPos = IsPositionWalkable(candidatePos, out _) ? candidatePos : chosenNode.pointTransform.position;

            GameObject enemy = Instantiate(selectedPrefab, finalPos, Quaternion.identity);
            activeRegularEnemies.Add(enemy);
            activeEnemiesCount++;

            if (enemy.TryGetComponent<EnemyHealth>(out var enemyHealth))
            {
                enemyHealth.SetSpawner(this);
            }

            ApplyScalingToInstance(enemy);
        }
    }

    public void SpawnBoss()
    {
        if (bossPrefab == null || hasBossSpawned) return;

        List<SpawnNode> validNodes = GetValidNodes();
        if (validNodes.Count == 0)
        {
            Debug.LogWarning("[EnemySpawner] Không tìm thấy điểm spawn hợp lệ ngoài camera để gọi Boss! Sẽ thử lại ở khung hình tiếp theo.");
            return;
        }

        hasBossSpawned = true;
        currentPhase = LevelPhase.BossFight;

        SpawnNode chosenNode = validNodes[Random.Range(0, validNodes.Count)];
        GameObject boss = Instantiate(bossPrefab, chosenNode.pointTransform.position, Quaternion.identity);
        activeBossesCount++;

        if (boss.TryGetComponent<BossHealth>(out var bossHealth))
        {
            bossHealth.SetSpawner(this);
        }

        if (applyScalingToBoss)
        {
            ApplyScalingToInstance(boss);
        }

        Debug.Log($"<color=red>🔥 [BOSS FIGHT]</color> Boss xuất hiện tại {chosenNode.name} (Mốc {Mathf.FloorToInt(survivalTimer)}s)! " +
                  $"Giảm quái thường còn {GetCurrentBatchSize()}/đợt, nhịp {GetCurrentSpawnInterval():F2}s.");

        onBossSpawned?.Invoke();
        OnBossSpawnedEvent?.Invoke();
    }

    private List<SpawnNode> GetValidNodes()
    {
        List<SpawnNode> validNodes = new List<SpawnNode>();
        for (int i = 0; i < spawnNodes.Count; i++)
        {
            if (spawnNodes[i].isActive)
            {
                validNodes.Add(spawnNodes[i]);
            }
        }
        return validNodes;
    }

    private void CleanupNullEnemies()
    {
        for (int i = activeRegularEnemies.Count - 1; i >= 0; i--)
        {
            if (activeRegularEnemies[i] == null)
            {
                activeRegularEnemies.RemoveAt(i);
            }
        }
        activeEnemiesCount = activeRegularEnemies.Count;
    }

    private void ClearAllRemainingRegularEnemies()
    {
        for (int i = activeRegularEnemies.Count - 1; i >= 0; i--)
        {
            if (activeRegularEnemies[i] != null)
            {
                Destroy(activeRegularEnemies[i]);
            }
        }
        activeRegularEnemies.Clear();
        activeEnemiesCount = 0;
    }

    // Giữ lại để tương thích ngược với EnemyHealth hiện tại
    public void SpawnEnemy() { }

    public void OnEnemyKilled()
    {
        activeEnemiesCount = Mathf.Max(0, activeEnemiesCount - 1);
    }

    public void OnBossKilled()
    {
        activeBossesCount = Mathf.Max(0, activeBossesCount - 1);
        Debug.Log($"<color=green>🏆 [LEVEL CLEARED]</color> Đã hạ Boss tại mốc {Mathf.FloorToInt(survivalTimer)}s!");

        if (activeBossesCount <= 0 && currentPhase == LevelPhase.BossFight)
        {
            currentPhase = LevelPhase.Cleared;

            if (clearRemainingEnemiesOnBossDeath)
            {
                ClearAllRemainingRegularEnemies();
            }

            onLevelCleared?.Invoke();
            OnLevelClearedEvent?.Invoke();
        }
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
