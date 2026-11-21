using UnityEngine;
using TMPro;

public class DamagePopup : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private float lifeTime = 0.65f;       // Thời gian tồn tại vừa đủ (0.65s)
    [SerializeField] private float moveUpSpeed = 1.8f;     // Tốc độ bay lên
    [SerializeField] private float fadeStartRatio = 0.5f;  // Bắt đầu mờ dần từ 50% thời gian sống

    [Header("Color Palette by Crit Tier")]
    [SerializeField] private Color normalColor = Color.white;                    // Đánh thường: Trắng tinh
    [SerializeField] private Color critTier1Color = new Color(1f, 0.85f, 0.1f);  // 1CD: Vàng kim rực
    [SerializeField] private Color critTier2Color = new Color(1f, 0.45f, 0.05f); // 2CD: Cam cháy
    [SerializeField] private Color critTier3PlusColor = new Color(1f, 0.15f, 0.2f); // 3CD+: Đỏ rực

    private TextMeshPro textMesh;
    private float timer;
    private Color currentColor;
    private Vector3 moveVector;
    private float baseScale;

    private void Awake()
    {
        textMesh = GetComponent<TextMeshPro>();
    }

    /// <summary>
    /// Khởi tạo thông số cho số sát thương lấy từ Pool
    /// </summary>
    public void Setup(int damageAmount, int critTier, Vector3 spawnPosition)
    {
        // Đặt vị trí trên đầu kẻ địch + lệch ngẫu nhiên nhẹ để tránh đè chữ khi bắn liên thanh
        Vector3 randomOffset = new Vector3(Random.Range(-0.35f, 0.35f), Random.Range(0.3f, 0.6f), 0f);
        transform.position = spawnPosition + randomOffset;

        timer = 0f;

        // Thiết lập màu sắc, kích thước và định dạng chữ theo bậc chí mạng
        if (critTier <= 0)
        {
            textMesh.text = damageAmount.ToString();
            currentColor = normalColor;
            baseScale = 0.85f;
        }
        else if (critTier == 1)
        {
            textMesh.text = $"{damageAmount}!";
            currentColor = critTier1Color;
            baseScale = 1.05f;
        }
        else if (critTier == 2)
        {
            textMesh.text = $"{damageAmount}!!";
            currentColor = critTier2Color;
            baseScale = 1.25f;
        }
        else // Crit Tier 3 trở lên (300%+ Crit Rate)
        {
            textMesh.text = $"{damageAmount}!!!";
            currentColor = critTier3PlusColor;
            baseScale = 1.45f;
        }

        textMesh.color = currentColor;
        transform.localScale = Vector3.one * baseScale;

        // Hướng bay lên hơi chếch sang hai bên một chút cho tự nhiên
        moveVector = new Vector3(Random.Range(-0.4f, 0.4f), moveUpSpeed, 0f);

        gameObject.SetActive(true);
    }

    private void Update()
    {
        timer += Time.deltaTime;
        float progress = timer / lifeTime;

        if (progress >= 1f)
        {
            // Trả về Pool bằng cách tắt đi (tuyệt đối không Destroy)
            gameObject.SetActive(false);
            return;
        }

        // 1. Di chuyển bay lên và giảm dần vận tốc (hiệu ứng nổi bồng bềnh)
        transform.position += moveVector * Time.deltaTime;
        moveVector = Vector3.Lerp(moveVector, Vector3.zero, Time.deltaTime * 4f);

        // 2. Hiệu ứng nảy to nhẹ ở 20% thời gian đầu, sau đó thu nhỏ nhẹ
        if (progress < 0.2f)
        {
            float punch = Mathf.Lerp(0.7f, 1.15f, progress / 0.2f);
            transform.localScale = Vector3.one * (baseScale * punch);
        }
        else
        {
            float settle = Mathf.Lerp(1.15f, 0.9f, (progress - 0.2f) / 0.8f);
            transform.localScale = Vector3.one * (baseScale * settle);
        }

        // 3. Mờ dần (Fade out) ở nửa sau vòng đời
        if (progress >= fadeStartRatio)
        {
            float fadeProgress = (progress - fadeStartRatio) / (1f - fadeStartRatio);
            currentColor.a = Mathf.Lerp(1f, 0f, fadeProgress);
            textMesh.color = currentColor;
        }
    }
}
