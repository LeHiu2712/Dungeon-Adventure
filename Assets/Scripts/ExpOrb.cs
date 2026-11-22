using UnityEngine;

public class ExpOrb : MonoBehaviour
{
    [Header("EXP Settings")]
    [SerializeField] private int expValue = 5; // Có thể chỉnh tay trên Inspector hoặc tự ghi đè khi quái rơi ra

    [Header("Toss Animation Settings")]
    [SerializeField] private float tossDuration = 0.35f;
    [SerializeField] private float tossRadiusMin = 0.5f;
    [SerializeField] private float tossRadiusMax = 1.3f;
    [SerializeField] private float arcHeight = 0.6f;

    public int ExpValue => expValue;
    public bool CanBePickedUp => !isTossing;

    private Vector3 startPos;
    private Vector3 targetPos;
    private float tossTimer = 0f;
    private bool isTossing = false; // Mặc định false để các orb đặt sẵn trên map có thể nhặt ngay

    public void Initialize(int value, Vector3 spawnPosition)
    {
        expValue = Mathf.Max(1, value);
        transform.position = spawnPosition;

        Vector2 randomDir = Random.insideUnitCircle.normalized;
        if (randomDir == Vector2.zero) randomDir = Vector2.right;
        float randomDist = Random.Range(tossRadiusMin, tossRadiusMax);

        startPos = spawnPosition;
        targetPos = spawnPosition + (Vector3)(randomDir * randomDist);

        tossTimer = 0f;
        isTossing = true;
    }

    private void Update()
    {
        if (!isTossing) return;

        tossTimer += Time.deltaTime;
        float progress = Mathf.Clamp01(tossTimer / tossDuration);

        Vector3 currentPos = Vector3.Lerp(startPos, targetPos, progress);
        currentPos.y += Mathf.Sin(progress * Mathf.PI) * arcHeight;
        transform.position = currentPos;

        if (progress >= 1f)
        {
            isTossing = false;
        }
    }
}
