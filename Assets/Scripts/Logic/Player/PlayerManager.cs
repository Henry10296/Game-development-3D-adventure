using System;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private PlayerStat statConfig;  // 绑定 ScriptableObject 配置
    [SerializeField]private PlayerRuntimeStat _runtimeStat;           // 运行时实例
    public PlayerManager Instance { get; private set; }
    
    private void Awake()
    {
        // 初始化运行时数据
        if(Instance==null)
            Instance=this;
        //todo：如果是读档的话，就不初始化，而是从存档读取数据
        Init();
        
    }
    
    public void LevelUp()
    {
         if(_runtimeStat.currentExp>=statConfig.PlayerStatData.maxExp)
         {
             int previousLevel = _runtimeStat.level;
             _runtimeStat.level++;
             _runtimeStat.currentHealth = _runtimeStat.maxHealth; // 升级时恢复生命值
             EventBus.Publish(new GameEvent.PlayerLevelUpEvent(_runtimeStat.level, previousLevel));
             Debug.Log("Player leveled up to level " + _runtimeStat.level);
         }
    }
    
    public void AddExp(int amount)
    {
        _runtimeStat.currentExp += amount;
        if (_runtimeStat.currentExp >= _runtimeStat.maxExp)
        {
            LevelUp();
        }
    }
    void Init()
    {
        // 从配置复制初始值到运行时实例
        _runtimeStat.pneuma = statConfig.PlayerStatData.pneuma;
        _runtimeStat.maxHealth= statConfig.PlayerStatData.maxHealth;
        _runtimeStat.currentHealth = statConfig.PlayerStatData.maxHealth;
        _runtimeStat.level= statConfig.PlayerStatData.level;
        _runtimeStat.defense= statConfig.PlayerStatData.defense;
        _runtimeStat.attack= statConfig.PlayerStatData.attack;
        _runtimeStat.currentExp= statConfig.PlayerStatData.currentExp;
    }
    public PlayerRuntimeStat RuntimeStat => _runtimeStat;
}
