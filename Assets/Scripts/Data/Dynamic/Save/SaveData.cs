using System.Collections.Generic;
using UnityEngine;

public class SaveData 
{
}
[System.Serializable]
public class PlayerSaveData
{
    /// <summary>
    /// 玩家等级
    /// </summary>
    public int level;
    /// <summary>
    /// 玩家当前血量
    /// </summary>
    public float currentHealth;
    /// <summary>
    /// 玩家当前蓄气值
    /// </summary>
    public float pneuma;
}