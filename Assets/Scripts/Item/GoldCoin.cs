using UnityEngine;

public class GoldCoin : MonoBehaviour
{
    [Header("Gold Settings")]
    [SerializeField] private int goldValue = 1; // Cố định 1 Gold mỗi đồng

    [Header("Toss Animation Settings")]
    [SerializeField] private float tossDuration = 0.35f;
    [SerializeField] private float tossRadiusMin = 0.5f;
    [SerializeField] private float tossRadiusMax = 1.3f;
    [SerializeField] private float arcHeight = 0.6f;

    public int GoldValue => goldValue;
    public bool CanBePickedUp => !isTossing;

    private Vector3 startPos;
    private Vector3 targetPos;
    private float tossTimer = 0f;
    private bool isTossing = false;

    public void Initialize(Vector3 spawnPosition)
    {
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
