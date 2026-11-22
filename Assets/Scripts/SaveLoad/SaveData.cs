using System;
using UnityEngine;

[Serializable]
public class UpgradeSaveData
{
    public string upgradeID;
    public int rarity;
    public int count;
}

[Serializable]
public class SaveData
{
    public int health;
    public int currentExp;
    public int level;
    public string sceneName;
    public UpgradeSaveData[] acquiredUpgrades;
}