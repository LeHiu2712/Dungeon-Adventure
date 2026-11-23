using UnityEngine;

public class ExpOrbSpawner : MonoBehaviour
{
    public static ExpOrbSpawner Instance;

    [Header("Orb Settings")]
    [SerializeField] private ExpOrb expOrbPrefab;
    [SerializeField] private int orbsPerEnemy = 5; // Cố định 5 viên mỗi kẻ địch

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void SpawnOrbs(int totalExp, Vector3 position)
    {
        if (expOrbPrefab == null || totalExp <= 0 || orbsPerEnemy <= 0) return;

        // Chia đều tổng EXP cho 5 viên, phần dư cộng dồn vào các viên đầu để không thất thoát EXP
        int baseValuePerOrb = totalExp / orbsPerEnemy;
        int remainder = totalExp % orbsPerEnemy;

        for (int i = 0; i < orbsPerEnemy; i++)
        {
            int orbValue = baseValuePerOrb + (i < remainder ? 1 : 0);
            if (orbValue <= 0) continue;

            ExpOrb orb = Instantiate(expOrbPrefab, position, Quaternion.identity);
            orb.Initialize(orbValue, position);
        }
    }
}
