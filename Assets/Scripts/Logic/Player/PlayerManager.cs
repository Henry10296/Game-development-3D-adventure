using System;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private PlayerStat statConfig;  // 绑定 ScriptableObject 配置
    [SerializeField]public PlayerRuntimeStat _runtimeStat;           // 运行时实例
    public static PlayerManager Instance { get; private set; }
    public event Action<float, float, float> OnHealthChanged;
    private static PlayerRuntimeStat _cachedRuntimeStat;
    private bool _isDead;
    public void NotifyHealthChanged(float current, float max, float percent)
    {
        OnHealthChanged?.Invoke(current, max, percent);
    }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            CacheRuntimeStat(Instance);
        }

        Instance = this;
        EnsureRuntimeStat();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegisterPlayerManager(this);
        }
    }

    private void Update()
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
        _runtimeStat.pneuma = Mathf.Min(_runtimeStat.pneuma + pneuma, _runtimeStat.maxPneuma);
    }

    public void Damage(float damage)
    {
        if (_isDead)
            return;

        float before = _runtimeStat.currentHealth;
        _runtimeStat.currentHealth -= damage;
        if (_runtimeStat.currentHealth < 0f)
        {
            _runtimeStat.currentHealth = 0f;
        }
        if (_runtimeStat.currentHealth <= 0f)
        {
            _isDead = true;
            GetComponent<PlayerDeadHandler>()?.HandleDeath();
        }
        OnHealthChanged?.Invoke(_runtimeStat.currentHealth, _runtimeStat.maxHealth, _runtimeStat.currentHealth - before);
       
    }

    public void Heal(float amount)
    {
        if (amount <= 0f)
            return;
        float before = _runtimeStat.currentHealth;
        _runtimeStat.currentHealth = Mathf.Min(_runtimeStat.currentHealth + amount, _runtimeStat.maxHealth);
        if (!Mathf.Approximately(_runtimeStat.currentHealth, before))
        {
            OnHealthChanged?.Invoke(_runtimeStat.currentHealth, _runtimeStat.maxHealth, _runtimeStat.currentHealth - before);
        }
    }
    public PlayerRuntimeStat RuntimeStat => _runtimeStat;
    public void SetDead(bool value) => _isDead = value;

    private void OnDestroy()
    {
        if (Instance == this)
        {
            CacheRuntimeStat(this);
            Instance = null;
        }
    }

    private void EnsureRuntimeStat()
    {
        if (_cachedRuntimeStat != null)
        {
            _runtimeStat = _cachedRuntimeStat;
            return;
        }

        if (statConfig == null)
        {
            Debug.LogError("PlayerManager missing PlayerStat config.", this);
            if (_runtimeStat == null)
            {
                _runtimeStat = new PlayerRuntimeStat(new PlayerStatData());
            }
            _cachedRuntimeStat = _runtimeStat;
            return;
        }

        if (_runtimeStat == null)
        {
            _runtimeStat = new PlayerRuntimeStat(statConfig.PlayerStatData);
        }

        Init();
        _cachedRuntimeStat = _runtimeStat;
    }

    private static void CacheRuntimeStat(PlayerManager source)
    {
        if (source != null && source._runtimeStat != null)
        {
            _cachedRuntimeStat = source._runtimeStat;
        }
    }
}
