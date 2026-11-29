using System.Collections.Generic;
using UnityEngine;

public class DamagePopupManager : MonoBehaviour
{
    public static DamagePopupManager Instance;

    [Header("Pool Settings")]
    [SerializeField] private DamagePopup popupPrefab;
    [SerializeField] private int initialPoolSize = 25;

    private List<DamagePopup> pool = new List<DamagePopup>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        // Khởi tạo sẵn 25 đối tượng trong bộ nhớ ngay từ đầu màn chơi
        for (int i = 0; i < initialPoolSize; i++)
        {
            CreateNewPopupInPool();
        }
    }

    private DamagePopup CreateNewPopupInPool()
    {
        DamagePopup newPopup = Instantiate(popupPrefab, transform);
        newPopup.gameObject.SetActive(false);
        pool.Add(newPopup);
        return newPopup;
    }

    /// <summary>
    /// Gọi hàm này tại bất kỳ nơi đâu gây sát thương lên Enemy/Boss
    /// </summary>
    public void ShowDamage(int damageAmount, Vector3 position, int critTier = 0)
    {
        if (popupPrefab == null) return;

        // Tìm một popup đang rảnh (tắt) trong Pool
        DamagePopup availablePopup = null;
        for (int i = 0; i < pool.Count; i++)
        {
            if (!pool[i].gameObject.activeInHierarchy)
            {
                availablePopup = pool[i];
                break;
            }
        }

        // Nếu cả 25 cái đều đang bay trên màn hình, mở rộng Pool thêm 1 cái
        if (availablePopup == null)
        {
            availablePopup = CreateNewPopupInPool();
        }

        availablePopup.Setup(damageAmount, critTier, position);
    }
}
