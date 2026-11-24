using System;

[Serializable]
public class PermanentStatSaveData
{
    public float healthPercent;
    public float moveSpeedPercent;
    public float pickupRangePercent;
    public float expGainPercent;
    public float damagePercent;
    public float attackSpeedPercent;
    public float critRateFlat;
    public float critDamagePercent;
    public int projectileCountFlat;
    public float areaRangePercent;
}

[Serializable]
public class UpgradeSaveData
{
    public string upgradeID;
    public int level; // Cấp độ nâng cấp vĩnh viễn đã mua
}

[Serializable]
public class SaveData
{
    // Tiến trình tổng của người chơi (Meta-Progression)
    public int gold;
    public int highestScore;
    public int totalRuns;

    // Chỉ số cộng dồn vĩnh viễn để nạp vào PlayerStats đầu mỗi trận
    public PermanentStatSaveData permanentStats = new PermanentStatSaveData();

    // Danh sách ID các nâng cấp vĩnh viễn đã mở khóa (dùng cho UI Shop sau này)
    public UpgradeSaveData[] unlockedPermanentUpgrades = new UpgradeSaveData[0];
}
