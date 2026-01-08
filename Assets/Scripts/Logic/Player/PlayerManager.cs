using System;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private PlayerStat statConfig;  // 绑定 ScriptableObject 配置
    [SerializeField]public PlayerRuntimeStat _runtimeStat;           // 运行时实例
    public static PlayerManager Instance { get; private set; }
    public event Action<float, float, float> OnHealthChanged;
    
    private void Awake()
    {
        // 初始化运行时数据
        if(Instance==null)
            Instance=this;
        Init();
       
        
    }

    private void Start()
    {
        
    }

    public void LevelUp()
    {
        _runtimeStat.level += 1;
       
    }

    void Init()
    {
        _runtimeStat.pneuma = statConfig.PlayerStatData.pneuma;
        _runtimeStat.maxPneuma = statConfig.PlayerStatData.maxPneuma;
        _runtimeStat.maxHealth= statConfig.PlayerStatData.maxHealth;
        _runtimeStat.currentHealth = statConfig.PlayerStatData.maxHealth;
        _runtimeStat.level= statConfig.PlayerStatData.level;
        _runtimeStat.defense= statConfig.PlayerStatData.defense;
        _runtimeStat.attack= statConfig.PlayerStatData.attack;

    }

    /// <summary>
    /// 是否升级
    /// </summary>
    /// <returns></returns>
    /*public bool isLevelUp()
    {
        if ()
        {
            return true;
        }
        return false;
    }*/
    public  void AddPneuma(float pneuma)
    {
        _runtimeStat.pneuma += pneuma;
    }

    public void Damage(float damage)
    {
        float before = _runtimeStat.currentHealth;
        _runtimeStat.currentHealth -= damage;
        if (_runtimeStat.currentHealth < 0f)
        {
            _runtimeStat.currentHealth = 0f;
        }
        OnHealthChanged?.Invoke(_runtimeStat.currentHealth, _runtimeStat.maxHealth, _runtimeStat.currentHealth - before);
    }
    public PlayerRuntimeStat RuntimeStat => _runtimeStat;
}
