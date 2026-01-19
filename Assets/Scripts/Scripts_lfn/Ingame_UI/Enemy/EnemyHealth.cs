using System;
using System.Collections;
using UnityEngine;
using MagicFX5;
using UnityEngine.AI;

public class EnemyHealth : MonoBehaviour
{
    // --- 核心属性 ---
    public float MaxHealth { get; private set; } 
    public float CurrentHealth { get; private set; }

    public bool IsDead => CurrentHealth <= 0f;
    public event Action<float, float, float> OnHealthChanged;
    public event Action OnDied;

    // --- 引用 ---
    public MagicFX5_EnemyDisintegration disintegrationFX;
    private EnemyBase _enemyBase; 
    private Coroutine _freezeCoroutine; 

    // ★★★ [新增] 受击反馈配置区域 ★★★
    [Header("受击反馈 (Hit FX & Audio)")]
    [Tooltip("受击时的粒子特效 (比如飙血、火花)")]
    public GameObject hitFXPrefab;
    
    [Tooltip("特效生成的偏移量 (默认(0,1,0)是在胸口位置)")]
    public Vector3 hitFXOffset = new Vector3(0f, 1.0f, 0f);

    [Tooltip("受击时的音效")]
    public AudioClip hitSound;

    [Tooltip("音效音量")]
    [Range(0f, 1f)]
    public float hitSoundVolume = 1.0f;

    [Header("死亡子弹时间 (Slow Motion)")]
    [Tooltip("死亡时触发的时间缩放")]
    [Range(0.01f, 1f)]
    public float deathSlowMoTimeScale = 0.2f;

    [Tooltip("子弹时间持续时长(秒，真实时间)")]
    [Range(0f, 3f)]
    public float deathSlowMoDuration = 0.25f;

    [Tooltip("死亡音效")]
    public AudioClip deathSound;

    [Tooltip("死亡音效音量")]
    [Range(0f, 1f)]
    public float deathSoundVolume = 1.0f;

    public GameObject _bonus;
    
    public SkillData skillData;
    private bool _deathEffectsPlayed;
    private void Awake()
    {
        _enemyBase = GetComponent<EnemyBase>();

        if (_enemyBase != null)
        {
            MaxHealth = (float)_enemyBase.health;
        }
        else
        {
            MaxHealth = 100f; 
            Debug.LogWarning($"{name} 缺少 EnemyBase 组件，使用默认血量 100");
        }

        CurrentHealth = MaxHealth;

        if (disintegrationFX == null) disintegrationFX = GetComponent<MagicFX5_EnemyDisintegration>();
    }

    // --- 统一的定身接口 (保持不变) ---
    public void FreezeMovement(float duration = 8.0f)
    {
        if (IsDead) return;

        var stone = GetComponent<StoneMonster>();
        if (stone != null) 
        {
            stone.Freeze(duration);
            return;
        }

        var wolf = GetComponent<WolfMonster>();
        if (wolf != null)
        {
            wolf.Freeze(duration);
            return;
        }

        var bossMovement = GetComponent<EnemyMovementController>();
        if (bossMovement != null)
        {
            if (_freezeCoroutine != null) StopCoroutine(_freezeCoroutine);
            _freezeCoroutine = StartCoroutine(BossFreezeRoutine(bossMovement, duration));
            return;
        }
    }

    private IEnumerator BossFreezeRoutine(EnemyMovementController boss, float duration)
    {
        boss.SetFrozen(true);
        yield return new WaitForSeconds(duration);
        if (!IsDead) boss.SetFrozen(false);
    }

    // --- 伤害逻辑 ---
    public void TakeDamage(float amount)
    {
        if (IsDead || amount <= 0f) return;

        float before = CurrentHealth;
        CurrentHealth = Mathf.Clamp(CurrentHealth - amount, 0f, MaxHealth);
        float dealt = before - CurrentHealth;
        if (dealt > 0f && PlayerManager.Instance != null)
        {
            PlayerManager.Instance.AddPneuma(dealt);
        }
        
        // 通知 UI 更新
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth, CurrentHealth - before);
        
        // ★★★ [新增] 只要扣血了，就播放受击反馈 ★★★
        PlayHitReaction();

        if (IsDead) 
        {
            PlayDeathEffects();
            OnDied?.Invoke();
            Die();
        }
    }

    // ★★★ [新增] 播放特效和声音的逻辑 ★★★
    private void PlayHitReaction()
    {
        // 1. 播放特效
        if (hitFXPrefab != null)
        {
            Debug.Log("播放特效");
            // 计算生成位置：脚底位置 + 偏移量
            Vector3 spawnPos = transform.position + hitFXOffset;
            
            // 生成特效 (使用 Identity 不旋转，防止特效歪斜)
            GameObject fx = Instantiate(hitFXPrefab, spawnPos, Quaternion.identity);
            
            // 2秒后自动销毁，防止场景里垃圾堆积
            Destroy(fx, 2.0f);
        }

        // 2. 播放声音
        if (hitSound != null)
        {
            // 使用 PlayClipAtPoint 不需要物体身上有 AudioSource
            // 它会在指定位置创建一个临时发声源，播放完自动销毁
            AudioSource.PlayClipAtPoint(hitSound, transform.position, hitSoundVolume);
        }
    }

    private void PlayDeathEffects()
    {
        if (_deathEffectsPlayed) return;
        _deathEffectsPlayed = true;

        if (deathSound != null)
        {
            AudioSource.PlayClipAtPoint(deathSound, transform.position, deathSoundVolume);
        }

        if (deathSlowMoDuration > 0f && deathSlowMoTimeScale > 0f)
        {
            StartCoroutine(IE_DeathSlowMo(deathSlowMoTimeScale, deathSlowMoDuration));
        }
    }

    private IEnumerator IE_DeathSlowMo(float timeScale, float duration)
    {
        float previous = Time.timeScale;
        Time.timeScale = timeScale;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = previous;
    }

    private void Die()
    {
        
        //todo:掉落物
        var col = GetComponent<Collider>();
        if (col) col.enabled = false;
        
        //var bossMovement = GetComponent<EnemyMovementController>();
        //if (bossMovement != null) bossMovement.SetFrozen(true);

        if (disintegrationFX == null)
        {
            Destroy(gameObject);
            return;
        }

        disintegrationFX.Disintegrate(0f);
        Instantiate(_bonus, transform.position, Quaternion.identity);
        GetSkillData(skillData);
        Destroy(gameObject, disintegrationFX.FadeOutTime);
    }

    void GetSkillData(SkillData skillData)
    {
        this.skillData = skillData;
         Debug.LogError(skillData.skillName);
            if(skillData == null)
                return;
            if(SkillManager.Instance == null)
                Debug.LogError(1);
            SkillManager.Instance.SkillDataList.Add(skillData);
    }
    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f) return;
        float before = CurrentHealth;
        CurrentHealth = Mathf.Clamp(CurrentHealth + amount, 0f, MaxHealth);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth, CurrentHealth - before);
    }

    public void ResetHealth()
    {
        CurrentHealth = MaxHealth;
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth, 0f);
    }
}
