using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStat", menuName = "Game/PlayerStat")]
public class PlayerStat :ScriptableObject 
{
[SerializeField] private PlayerStatData playerStatData;  
    
/// <summary>
/// 快速访问玩家属性数据
/// </summary>
public PlayerStatData PlayerStatData => playerStatData;
}
/// <summary>
/// 玩家属性数据
/// </summary>
[System.Serializable]
public class PlayerStatData
{
    /// <summary>
    /// 等级
    /// </summary>
    public int level;
    /// <summary>
    /// 血量
    /// </summary>
    public float maxHealth;
    /// <summary>
    /// 当前血量
    /// </summary>
    public float currentHealth;
    /// <summary>
    /// 攻击力
    /// </summary>
    public float attack;
    /// <summary>
    /// 防御值
    /// </summary>
    public float defense;
    /// <summary>
    /// 移动
    /// </summary>
    public float moveSpeed;
    /// <summary>
    /// 蓄气值
    /// </summary>
    public float pneuma;
    /// <summary>
    /// 蓄气值最大
    /// </summary>
    public float maxPneuma;
}