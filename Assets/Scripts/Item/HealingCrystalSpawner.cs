using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class HealingCrystalSpawner : MonoBehaviour
{
    [Header("Prefab & References")]
    [SerializeField] private HealingCrystal crystalPrefab;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Tilemap groundTilemap;
    [SerializeField] private Tilemap wallTilemap;
    [Tooltip("Chọn Layer của Tường và Vật cản (Wall, Props...).")]
    [SerializeField] private LayerMask obstacleLayer;

    [Header("Spawn Timing & Limits")]
    [Tooltip("Thời gian giữa các lần sinh tinh thạch mới (giây).")]
    [SerializeField] private float spawnInterval = 40f;
    [Tooltip("Thời gian chờ sinh viên tinh thạch đầu tiên sau khi vào trận.")]
    [SerializeField] private float initialSpawnDelay = 20f;
    [Tooltip("Số lượng tinh thạch tối đa được tồn tại cùng lúc trên bản đồ.")]
    [SerializeField] private int maxActiveCrystals = 3;

    [Header("Placement Rules (Kích thước 1.5x Player)")]
    [Tooltip("Bán kính kiểm tra vật cản xung quanh tâm tinh thạch (nên đặt ~1.0f - 1.2f vì đá to gấp 1.5x Player).")]
    [SerializeField] private float crystalCheckRadius = 1.1f;
    [Tooltip("Khoảng cách tối thiểu so với Player (tránh mọc ngay dưới chân Player).")]
    [SerializeField] private float minDistanceFromPlayer = 4f;
    [Tooltip("Khoảng cách tối đa so với Player (giúp đá mọc trong tầm khám phá của người chơi).")]
    [SerializeField] private float maxDistanceFromPlayer = 18f;
    [Tooltip("Khoảng cách tối thiểu giữa 2 tinh thạch với nhau.")]
    [SerializeField] private float minDistanceBetweenCrystals = 6f;

    private readonly List<HealingCrystal> activeCrystals = new List<HealingCrystal>();
    private float spawnTimer;

    private void Awake()
    {
        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) playerTransform = playerObj.transform;
        }
    }

    private void Start()
    {
        spawnTimer = initialSpawnDelay;
    }

    private void Update()
    {
        if (crystalPrefab == null || groundTilemap == null) return;

        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) playerTransform = playerObj.transform;
        }

        // Dọn dẹp các tham chiếu null phòng trường hợp object bị hủy ngoài luồng
        activeCrystals.RemoveAll(c => c == null);

        if (activeCrystals.Count >= maxActiveCrystals) return;

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            if (TrySpawnCrystal())
            {
                spawnTimer = spawnInterval;
            }
            else
            {
                // Nếu lần thử này chưa tìm được ô trống hợp lệ, thử lại sau 2 giây
                spawnTimer = 2f;
            }
        }
    }

    public bool TrySpawnCrystal()
    {
        if (!TryFindValidGroundPosition(out Vector3 spawnPos))
        {
            return false;
        }

        HealingCrystal crystal = Instantiate(crystalPrefab, spawnPos, Quaternion.identity);
        crystal.OnCrystalDestroyed += HandleCrystalDestroyed;
        activeCrystals.Add(crystal);

        Debug.Log($"<color=cyan>[HealingCrystalSpawner]</color> Đã sinh Tinh thạch hồi máu tại {spawnPos} (Đang có: {activeCrystals.Count}/{maxActiveCrystals})");
        return true;
    }

    private void HandleCrystalDestroyed(HealingCrystal crystal)
    {
        activeCrystals.Remove(crystal);
    }

    private bool TryFindValidGroundPosition(out Vector3 validPosition)
    {
        BoundsInt cellBounds = groundTilemap.cellBounds;
        const int maxAttempts = 40;

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            Vector3 candidateWorldPos;

            // Ưu tiên chọn điểm ngẫu nhiên trong vành đai xung quanh Player để người chơi dễ tiếp cận
            if (playerTransform != null && attempt < 30)
            {
                Vector2 randomDir = UnityEngine.Random.insideUnitCircle.normalized;
                if (randomDir == Vector2.zero) randomDir = Vector2.right;
                float randomDist = UnityEngine.Random.Range(minDistanceFromPlayer, maxDistanceFromPlayer);
                Vector3 rawPos = playerTransform.position + (Vector3)(randomDir * randomDist);

                Vector3Int cell = groundTilemap.WorldToCell(rawPos);
                candidateWorldPos = groundTilemap.GetCellCenterWorld(cell);
            }
            else
            {
                // Dự phòng: bốc ngẫu nhiên bất kỳ ô nào trên toàn bộ Ground Tilemap
                int randomX = UnityEngine.Random.Range(cellBounds.xMin, cellBounds.xMax);
                int randomY = UnityEngine.Random.Range(cellBounds.yMin, cellBounds.yMax);
                Vector3Int randomCell = new Vector3Int(randomX, randomY, 0);
                candidateWorldPos = groundTilemap.GetCellCenterWorld(randomCell);
            }

            candidateWorldPos.z = 0f;

            if (IsPositionValidForCrystal(candidateWorldPos))
            {
                validPosition = candidateWorldPos;
                return true;
            }
        }

        validPosition = Vector3.zero;
        return false;
    }

    private bool IsPositionValidForCrystal(Vector3 worldPos)
    {
        // 1. Phải nằm trên ô gạch Ground
        Vector3Int groundCell = groundTilemap.WorldToCell(worldPos);
        if (!groundTilemap.HasTile(groundCell)) return false;

        // 2. Không được nằm trên Wall Tilemap
        if (wallTilemap != null)
        {
            Vector3Int wallCell = wallTilemap.WorldToCell(worldPos);
            if (wallTilemap.HasTile(wallCell)) return false;
        }

        // 3. Không vướng tường Collider, cột Rune Pillar hoặc rìa sát tường (bán kính 1.5x Player)
        if (obstacleLayer.value != 0)
        {
            if (Physics2D.OverlapCircle(worldPos, crystalCheckRadius, obstacleLayer) != null)
                return false;
        }

        // 4. Không mọc quá sát Player
        if (playerTransform != null)
        {
            float distToPlayer = Vector2.Distance(worldPos, playerTransform.position);
            if (distToPlayer < minDistanceFromPlayer) return false;
        }

        // 5. Không mọc chồng lên tinh thạch khác đang có trên sân
        for (int i = 0; i < activeCrystals.Count; i++)
        {
            if (activeCrystals[i] == null) continue;
            if (Vector2.Distance(worldPos, activeCrystals[i].transform.position) < minDistanceBetweenCrystals)
                return false;
        }

        return true;
    }

    private void OnDrawGizmosSelected()
    {
        if (playerTransform == null) return;

        Gizmos.color = new Color(0f, 1f, 0.5f, 0.35f);
        Gizmos.DrawWireSphere(playerTransform.position, minDistanceFromPlayer);
        Gizmos.DrawWireSphere(playerTransform.position, maxDistanceFromPlayer);
    }
}
