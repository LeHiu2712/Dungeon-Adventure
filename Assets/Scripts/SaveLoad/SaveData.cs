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
    public int level;
}

[Serializable]
public class SaveData
{
    public string playerName = "Adventurer";
    public string lastSaveTime = "";
    public float totalPlayTimeSeconds = 0f;

    // Scene để tiếp tục khi load slot đã có dữ liệu
    public string currentSceneName = "";

    // Tiến trình tổng của người chơi (Meta-Progression)
    public int gold;
    public int highestScore;
    public int totalRuns;

    public PermanentStatSaveData permanentStats = new PermanentStatSaveData();
    public UpgradeSaveData[] unlockedPermanentUpgrades = new UpgradeSaveData[0];
}

