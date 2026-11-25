using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class EnemySpawner : MonoBehaviour
{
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

    [Header("Enemy Spawn Settings")]
    [SerializeField] private GameObject enemyPrefab;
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
        if (enemyPrefab == null)
        {
            Debug.LogError("[EnemySpawner] Chưa gán Enemy Prefab vào Inspector!");
        }

        if (groundTilemap == null)
        {
            Debug.LogWarning("[EnemySpawner] Chưa gán Ground Tilemap! Hệ thống sẽ không kiểm tra được rìa ngoài bản đồ.");
        }

        nextEscalationTime = escalationInterval;
        nextBossTime = bossSpawnInterval;
        spawnTimer = 0.5f; // Sinh đợt quái đầu tiên ngay sau 0.5s vào trận
    }

    /// <summary>
    /// Tạo tự động các GameObject điểm spawn vệ tinh xung quanh Spawner
    /// </summary>
    private void InitializeSpawnNodes()
    {
        // Dọn dẹp node cũ nếu có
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
        // Tự tìm lại Player nếu Player được spawn muộn
        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) playerTransform = playerObj.transform;
            else return;
        }

        // 1. Di chuyển cụm Spawner bám theo vị trí Player và cập nhật trạng thái 8 điểm vệ tinh
        UpdateSpawnerRingPositions();

        // 2. Cập nhật đồng hồ sinh tồn & leo thang độ khó mỗi 30s
        survivalTimer += Time.deltaTime;
        HandleDifficultyEscalation();

        // 3. Kiểm tra gọi Boss theo mốc thời gian
        HandleTimedBossSpawn();

        // 4. Đếm ngược sinh quái thường theo chu kỳ
        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            SpawnEnemyBatch();
            spawnTimer = GetCurrentSpawnInterval();
        }
    }

    /// <summary>
    /// Cập nhật vị trí các Spawner vệ tinh nằm ngay ngoài rìa khung nhìn Camera
    /// và tự bật/tắt dựa trên Ground, Wall và Vật cản.
    /// </summary>
    private void UpdateSpawnerRingPositions()
    {
        transform.position = playerTransform.position;

        if (targetCamera == null) targetCamera = Camera.main;

        float halfHeight = targetCamera != null ? targetCamera.orthographicSize : 5f;
        float halfWidth = targetCamera != null ? halfHeight * targetCamera.aspect : 9f;

        // Bán kính hình elip bao sát bên ngoài khung chữ nhật của Camera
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

            // Đánh giá điểm spawn có hợp lệ để kích hoạt không
            node.isActive = IsPositionWalkable(worldPos, out node.blockReason);
        }
    }

    /// <summary>
    /// Kiểm tra 3 lớp để đảm bảo điểm spawn không nằm ở tường hoặc ngoài rìa map
    /// </summary>
    private bool IsPositionWalkable(Vector3 worldPos, out string reason)
    {
        // Lớp 1: Kiểm tra phải nằm trên ô gạch Ground (loại bỏ vùng trống ngoài rìa map)
        if (groundTilemap != null)
        {
            Vector3Int groundCell = groundTilemap.WorldToCell(worldPos);
            if (!groundTilemap.HasTile(groundCell))
            {
                reason = "Ngoài rìa map (Không có Ground Tile)";
                return false;
            }
        }

        // Lớp 2: Kiểm tra không được nằm đè lên ô gạch Wall
        if (wallTilemap != null)
        {
            Vector3Int wallCell = wallTilemap.WorldToCell(worldPos);
            if (wallTilemap.HasTile(wallCell))
            {
                reason = "Chạm Wall Tilemap";
                return false;
            }
        }

        // Lớp 3: Kiểm tra va chạm vật lý 2D (tường Collider hoặc cột trụ Rune Pillar)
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
    /// Sinh một đợt quái tại các Spawner vệ tinh đang ở trạng thái kích hoạt (isActive == true)
    /// </summary>
    public void SpawnEnemyBatch()
    {
        if (enemyPrefab == null) return;
        if (activeEnemiesCount >= maxActiveEnemies) return;

        // Lọc danh sách các điểm vệ tinh đang kích hoạt
        List<SpawnNode> validNodes = new List<SpawnNode>();
        for (int i = 0; i < spawnNodes.Count; i++)
        {
            if (spawnNodes[i].isActive)
            {
                validNodes.Add(spawnNodes[i]);
            }
        }

        // Nếu người chơi đang đứng ở góc kín mà toàn bộ điểm ngoài camera đều chạm tường/rìa map -> bỏ qua nhịp này an toàn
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
            SpawnNode chosenNode = validNodes[Random.Range(0, validNodes.Count)];

            // Thêm độ lệch nhỏ (jitter) trong phạm vi an toàn và kiểm tra lại lần cuối
            Vector2 jitter = Random.insideUnitCircle * 0.35f;
            Vector3 candidatePos = chosenNode.pointTransform.position + (Vector3)jitter;
            Vector3 finalPos = IsPositionWalkable(candidatePos, out _) ? candidatePos : chosenNode.pointTransform.position;

            GameObject enemy = Instantiate(enemyPrefab, finalPos, Quaternion.identity);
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

    // =========================================================================
    // CÁC HÀM TƯƠNG THÍCH NGƯỢC VỚI EnemyHealth.cs VÀ BossHealth.cs HIỆN TẠI
    // =========================================================================

    /// <summary>
    /// Giữ lại để tương thích với EnemyHealth.Die() hiện tại (không gây spawn đúp)
    /// </summary>
    public void SpawnEnemy()
    {
        // Nhịp sinh quái được điều phối tập trung theo thời gian trong Update()
    }

    /// <summary>
    /// Được EnemyHealth.Die() gọi khi quái thường bị tiêu diệt
    /// </summary>
    public void OnEnemyKilled()
    {
        activeEnemiesCount = Mathf.Max(0, activeEnemiesCount - 1);
    }

    /// <summary>
    /// Được BossHealth.Die() gọi khi Boss bị tiêu diệt
    /// </summary>
    public void OnBossKilled()
    {
        activeBossesCount = Mathf.Max(0, activeBossesCount - 1);
        Debug.Log($"🏆 ĐÃ HẠ BOSS tại mốc {Mathf.FloorToInt(survivalTimer)}s!");
    }

    // =========================================================================
    // TRỰC QUAN HÓA GIZMOS TRÊN CỬA SỔ SCENE VIEW
    // =========================================================================
    private void OnDrawGizmos()
    {
        if (spawnNodes == null || spawnNodes.Count == 0) return;

        for (int i = 0; i < spawnNodes.Count; i++)
        {
            SpawnNode node = spawnNodes[i];
            if (node.pointTransform == null) continue;

            // Xanh lá = Kích hoạt (Đang trên sàn Ground hợp lệ)
            // Đỏ = Tự ngắt kích hoạt (Chạm tường hoặc lọt ra ngoài rìa map)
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
