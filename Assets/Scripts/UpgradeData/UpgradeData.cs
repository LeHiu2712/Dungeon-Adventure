using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class UpgradeLevel
{
    [Tooltip("Cấp độ của nâng cấp (1 đến 5).")]
    public int level;

    [Tooltip("Mô tả chi tiết hiệu ứng ở cấp độ này.")]
    [TextArea] public string description;

    [Tooltip("Giá trị gia tăng hoặc biến số sửa đổi (Modifier value).")]
    public float modifierValue;
}

[CreateAssetMenu(fileName = "NewUpgradeData", menuName = "Dungeon Adventure/Upgrade Data")]
public class UpgradeData : ScriptableObject
{
    [Header("General Info")]
    [SerializeField] private string upgradeID;
    [SerializeField] private string upgradeName;
    [SerializeField] private Sprite upgradeIcon;

    [Header("Levels Configuration (Max 5 Levels)")]
    [SerializeField] private List<UpgradeLevel> upgradeLevels = new List<UpgradeLevel>();

    // Các thuộc tính (Properties) công khai viết hoa để các Manager truy xuất an toàn
    public string UpgradeID => upgradeID;
    public string UpgradeName => upgradeName;
    public Sprite UpgradeIcon => upgradeIcon;
    public List<UpgradeLevel> UpgradeLevels => upgradeLevels;

    /// <summary>
    /// Lấy giá trị gia tăng theo cấp độ chỉ định
    /// </summary>
    public float GetValueForLevel(int targetLevel)
    {
        foreach (var lvl in upgradeLevels)
        {
            if (lvl.level == targetLevel)
            {
                return lvl.modifierValue;
            }
        }
        return 0f;
    }
}
