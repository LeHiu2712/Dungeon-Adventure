using System.Collections.Generic;
using UnityEngine;

public class Pathfinding2D : MonoBehaviour
{
    public static Pathfinding2D Instance { get; private set; }

    [Header("Grid Settings")]
    [Tooltip("Kích thước 1 ô lưới (khớp với Cell Size của Grid, mặc định 1).")]
    [SerializeField] private float cellSize = 1f;
    [Tooltip("Bán kính quét vật cản tại mỗi ô (nên từ 0.35 - 0.45 để Boss không kẹt mép tường).")]
    [SerializeField] private float obstacleCheckRadius = 0.4f;
    [Tooltip("CHỈ tích chọn Layer tường/vật cản (Wall, Obstacle). KHÔNG chọn Gem, Player, Enemy.")]
    [SerializeField] private LayerMask obstacleLayer;

    [Header("Performance Limits")]
    [Tooltip("Số bước duyệt tối đa mỗi lần tìm đường (tránh lag nếu Player đứng ngoài vùng kín).")]
    [SerializeField] private int maxIterations = 400;

    // 8 hướng di chuyển (4 hướng chính + 4 hướng chéo)
    private static readonly Vector2Int[] Directions =
    {
        new Vector2Int(1, 0),  new Vector2Int(-1, 0),
        new Vector2Int(0, 1),  new Vector2Int(0, -1),
        new Vector2Int(1, 1),  new Vector2Int(1, -1),
        new Vector2Int(-1, 1), new Vector2Int(-1, -1)
    };

    private class Node
    {
        public Vector2Int GridPos;
        public Node Parent;
        public int G; // Chi phí từ điểm bắt đầu
        public int H; // Chi phí ước lượng tới đích
        public int F => G + H;
    }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public Vector2Int WorldToGrid(Vector2 worldPos)
    {
        return new Vector2Int(
            Mathf.FloorToInt(worldPos.x / cellSize),
            Mathf.FloorToInt(worldPos.y / cellSize)
        );
    }

    public Vector2 GridToWorld(Vector2Int gridPos)
    {
        return new Vector2(
            (gridPos.x + 0.5f) * cellSize,
            (gridPos.y + 0.5f) * cellSize
        );
    }

    public bool IsWalkable(Vector2Int gridPos)
    {
        Vector2 worldPos = GridToWorld(gridPos);
        return Physics2D.OverlapCircle(worldPos, obstacleCheckRadius, obstacleLayer) == null;
    }

    /// <summary>
    /// Tìm đường đi ngắn nhất từ startWorld đến targetWorld bằng thuật toán A*
    /// </summary>
    public List<Vector2> FindPath(Vector2 startWorld, Vector2 targetWorld)
    {
        Vector2Int startGrid = WorldToGrid(startWorld);
        Vector2Int targetGrid = WorldToGrid(targetWorld);

        if (startGrid == targetGrid) return null;

        // Nếu ô mục tiêu sát tường bị đánh dấu không đi được, tìm ô trống gần nhất xung quanh
        if (!IsWalkable(targetGrid))
        {
            targetGrid = FindNearestWalkable(targetGrid);
        }

        List<Node> openList = new List<Node>();
        Dictionary<Vector2Int, Node> openMap = new Dictionary<Vector2Int, Node>();
        HashSet<Vector2Int> closedSet = new HashSet<Vector2Int>();

        Node startNode = new Node
        {
            GridPos = startGrid,
            G = 0,
            H = GetHeuristic(startGrid, targetGrid)
        };

        openList.Add(startNode);
        openMap[startGrid] = startNode;

        Node closestNode = startNode;
        int iterations = 0;

        while (openList.Count > 0 && iterations < maxIterations)
        {
            iterations++;

            // Lấy node có F nhỏ nhất (ưu tiên H nhỏ hơn nếu F bằng nhau)
            int bestIndex = 0;
            for (int i = 1; i < openList.Count; i++)
            {
                if (openList[i].F < openList[bestIndex].F ||
                    (openList[i].F == openList[bestIndex].F && openList[i].H < openList[bestIndex].H))
                {
                    bestIndex = i;
                }
            }

            Node current = openList[bestIndex];
            openList.RemoveAt(bestIndex);
            openMap.Remove(current.GridPos);
            closedSet.Add(current.GridPos);

            if (current.H < closestNode.H)
            {
                closestNode = current;
            }

            if (current.GridPos == targetGrid)
            {
                return RetracePath(current);
            }

            for (int i = 0; i < Directions.Length; i++)
            {
                Vector2Int dir = Directions[i];
                Vector2Int neighborPos = current.GridPos + dir;

                if (closedSet.Contains(neighborPos)) continue;
                if (!IsWalkable(neighborPos)) continue;

                // Chống cắt góc tường khi đi chéo (giúp quái không bị mắc kẹt Collider vào góc tường)
                bool isDiagonal = dir.x != 0 && dir.y != 0;
                if (isDiagonal)
                {
                    if (!IsWalkable(new Vector2Int(current.GridPos.x + dir.x, current.GridPos.y)) ||
                        !IsWalkable(new Vector2Int(current.GridPos.x, current.GridPos.y + dir.y)))
                    {
                        continue;
                    }
                }

                int moveCost = isDiagonal ? 14 : 10;
                int newG = current.G + moveCost;

                if (openMap.TryGetValue(neighborPos, out Node existingNode))
                {
                    if (newG < existingNode.G)
                    {
                        existingNode.G = newG;
                        existingNode.Parent = current;
                    }
                }
                else
                {
                    Node neighborNode = new Node
                    {
                        GridPos = neighborPos,
                        Parent = current,
                        G = newG,
                        H = GetHeuristic(neighborPos, targetGrid)
                    };
                    openList.Add(neighborNode);
                    openMap[neighborPos] = neighborNode;
                }
            }
        }

        // Nếu vượt quá maxIterations, trả về đường tới điểm gần Player nhất tìm được
        return closestNode != startNode ? RetracePath(closestNode) : null;
    }

    private Vector2Int FindNearestWalkable(Vector2Int origin)
    {
        for (int i = 0; i < Directions.Length; i++)
        {
            Vector2Int check = origin + Directions[i];
            if (IsWalkable(check)) return check;
        }
        return origin;
    }

    private List<Vector2> RetracePath(Node endNode)
    {
        List<Vector2> path = new List<Vector2>();
        Node current = endNode;

        while (current != null && current.Parent != null)
        {
            path.Add(GridToWorld(current.GridPos));
            current = current.Parent;
        }

        path.Reverse();
        return path;
    }

    private int GetHeuristic(Vector2Int a, Vector2Int b)
    {
        int dx = Mathf.Abs(a.x - b.x);
        int dy = Mathf.Abs(a.y - b.y);
        return 14 * Mathf.Min(dx, dy) + 10 * Mathf.Abs(dx - dy);
    }
}
