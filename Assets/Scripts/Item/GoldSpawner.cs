using UnityEngine;

public class GoldSpawner : MonoBehaviour
{
    public static GoldSpawner Instance;

    [Header("Gold Prefab")]
    [SerializeField] private GoldCoin goldCoinPrefab;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    /// <summary>
    /// Sinh ra đúng số lượng đồng vàng tương ứng với goldReward (mỗi đồng = 1 Gold)
    /// </summary>
    public void SpawnGold(int goldAmount, Vector3 position)
    {
        if (goldCoinPrefab == null || goldAmount <= 0) return;

        for (int i = 0; i < goldAmount; i++)
        {
            GoldCoin coin = Instantiate(goldCoinPrefab, position, Quaternion.identity);
            coin.Initialize(position);
        }
    }
}
