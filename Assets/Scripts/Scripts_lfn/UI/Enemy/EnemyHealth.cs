using System;
using System.Collections;
using UnityEngine;
// 引用 MagicFX5 命名空间 (如果找不到引用，请确保有 using MagicFX5;)
using MagicFX5;
using UnityEngine.AI;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    public float MaxHealth => maxHealth;
    public float CurrentHealth { get; private set; }

    public bool IsDead => CurrentHealth <= 0f;
    public event Action<float, float, float> OnHealthChanged;
    public event Action OnDied;

    // [新增] 引用消融特效脚本
    public MagicFX5_EnemyDisintegration disintegrationFX;
    
    
    
    private float _originalSpeed;
    private StoneMonster _aiController;

    private void Awake()
    {
        // ... 原有的代码 ...
        CurrentHealth = maxHealth;
        // [新增] 自动获取消融组件
        if (disintegrationFX == null) disintegrationFX = GetComponent<MagicFX5_EnemyDisintegration>();
        
    }

    // [新增] 外部调用的定身方法
    // duration = 定身持续时间（秒）
    
    public void FreezeMovement(float duration = 8.0f)
    {
        // 尝试获取 StoneMonster
        var stone = GetComponent<StoneMonster>();
        if (stone != null) 
        {
            stone.Freeze(duration);
            return;
        }

        // 如果没有，尝试获取 WolfMonster
        var wolf = GetComponent<WolfMonster>();
        if (wolf != null)
        {
            wolf.Freeze(duration);
            return;
        }
    }
    

    public void TakeDamage(float amount)
    {
        if (IsDead || amount <= 0f) return;
        float before = CurrentHealth;
        CurrentHealth = Mathf.Clamp(CurrentHealth - amount, 0f, maxHealth);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth, CurrentHealth - before);
        
        if (IsDead) 
        {
            OnDied?.Invoke();
            Die(); // [新增] 调用死亡逻辑
        }
    }

    // [新增] 处理死亡表现
    private void Die()
    {
        var col = GetComponent<Collider>();
        if (col) col.enabled = false;

        // --- 调试日志 ---
        if (disintegrationFX == null)
        {
            //Debug.LogError("【严重错误】Die() 被调用，但找不到 disintegrationFX 组件！敌人将瞬间销毁。");
            Destroy(gameObject); // 没特效只能瞬间删
            return;
        }

        Debug.Log($"【成功】开始消融！延迟 {disintegrationFX.FadeOutTime + 1f} 秒后销毁。");
        disintegrationFX.Disintegrate(0f);
        Destroy(gameObject, disintegrationFX.FadeOutTime + 1f);
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f) return;
        float before = CurrentHealth;
        CurrentHealth = Mathf.Clamp(CurrentHealth + amount, 0f, maxHealth);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth, CurrentHealth - before);
    }

    public void ResetHealth()
    {
        CurrentHealth = maxHealth;
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth, 0f);
    }
}