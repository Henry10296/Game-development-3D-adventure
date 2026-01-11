using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using MagicFX5; 

public class PlayerAttackSystem : MonoBehaviour
{
    // --- 2. 外部配置 ---
    [Header("全局设置")]
    public Transform FirePoint;       
    public LayerMask EnemyLayer;      
    public float AttackRange = 20f;   
    
    [Header("技能管理")]
    [SerializeField] private SkillManager skillManager;

    [Header("印气消耗")]
    [SerializeField] private float pneumaCost = 3000f;

    [Header("引用")]
    public Animator PlayerAnimator;
    public MagicFX5_AnimationEvents AnimEvents;
    public PlayerCombatController playerCombatController;
    public SwapWeapon swapWeapon;
    [SerializeField] private WeaponUIController weaponUIController;

    // --- 3. 内部状态 ---
    private Transform[] _lockedTargets; 
    private GameObject _currentHandEffectInstance; 
    private Coroutine _resetWeaponTypeCoroutine;

    void OnEnable()
    {
        if (weaponUIController == null)
            weaponUIController = FindObjectOfType<WeaponUIController>();
        if (skillManager == null)
            skillManager = GetComponent<SkillManager>();
        if (!playerCombatController)
        {
            playerCombatController = GetComponent<PlayerCombatController>();
        }
        if (!swapWeapon)
        {
            swapWeapon = GetComponent<SwapWeapon>();
        }
        if (AnimEvents != null)
        {
            AnimEvents.OnTriggerMainEffect += ExecuteMainEffectLogic; 
            AnimEvents.OnTriggerHandEffect += ExecuteHandEffectLogic; 
        }
    }

    void OnDisable()
    {
        if (AnimEvents != null)
        {
            AnimEvents.OnTriggerMainEffect -= ExecuteMainEffectLogic;
            AnimEvents.OnTriggerHandEffect -= ExecuteHandEffectLogic;
        }
    }

    void Update()
    {
        HandleSkillSwitching(); 

        if (Input.GetKeyDown(KeyCode.Alpha0))
        {
            Debug.Log(">>> [输入] 点击鼠标，尝试攻击...");
            PerformAttack();
        }
    }

    // --- 逻辑实现 ---

    void HandleSkillSwitching()
    {
        if (skillManager == null)
            return;
        if (Input.GetKeyDown(KeyCode.Alpha4)) SwitchSkill(0);
        if (Input.GetKeyDown(KeyCode.Alpha5)) SwitchSkill(1);
        if (Input.GetKeyDown(KeyCode.Alpha6)) SwitchSkill(2);
        if (Input.GetKeyDown(KeyCode.Alpha7)) SwitchSkill(3);
    }

    void SwitchSkill(int index)
    {
        if (skillManager == null)
            return;
        skillManager.SetCurrentSkillIndex(index);
        SkillData currentSkill = skillManager.CurrentSkill;
        if (currentSkill != null)
            Debug.Log($"<color=cyan>【系统】切换技能: {currentSkill.skillName}</color>");
    }

    void PerformAttack()
    {
        if (skillManager == null || skillManager.SkillCount == 0)
            return;
        SkillData currentSkill = skillManager.CurrentSkill;
        if (currentSkill == null)
            return;
        bool casted = false;

        // 1. 索敌 (结果存入 _lockedTargets)
        float searchRange = currentSkill.range > 0f ? currentSkill.range : AttackRange;
        FindTargets(currentSkill.maxTargets, searchRange);

        // 2. 索敌后的逻辑判断
        bool hasTargets = (_lockedTargets != null && _lockedTargets.Length > 0);

        // ★★★ 第一重保险：如果技能不是自身BUFF，且没找到敌人，直接禁止攻击 ★★★
        if (currentSkill.spawnType != SkillSpawnPointType.PlayerPosition && !hasTargets)
        {
            Debug.LogWarning(">>> [中止] 没有目标，无法释放此技能 (闪电链等需要目标才能生效)");
            return;
        }

        if (PlayerManager.Instance != null)
        {
            float cost = currentSkill.Cost > 0f ? currentSkill.Cost : pneumaCost;
            if (PlayerManager.Instance._runtimeStat.pneuma < cost)
            {
                Debug.LogWarning("印气不足，无法释放技能");
                return;
            }
            PlayerManager.Instance.AddPneuma(-cost);
        }

        // 3. 定身逻辑
        if (hasTargets)
        {
            foreach (var target in _lockedTargets)
            {
                var hp = target.GetComponentInParent<EnemyHealth>();
                if (hp != null) hp.FreezeMovement(5.0f);
            }
        }
        
        // 4. 转向
        if (hasTargets)
        {
            var firstTarget = _lockedTargets[0];
            transform.LookAt(new Vector3(firstTarget.position.x, transform.position.y, firstTarget.position.z));
        }

        // 5. 播放动画
        if (PlayerAnimator != null && !string.IsNullOrEmpty(currentSkill.animationTrigger))
        {
            if (playerCombatController != null)
            {
                PlayerAnimator.SetInteger("WeaponType", (int)playerCombatController.weaponType);
            }
            PlayerAnimator.SetTrigger(currentSkill.animationTrigger);
            if (_resetWeaponTypeCoroutine != null)
            {
                StopCoroutine(_resetWeaponTypeCoroutine);
            }
            _resetWeaponTypeCoroutine = StartCoroutine(ResetWeaponTypeAfterDelay(currentSkill.resetWeaponTypeDelay));
            casted = true;
        }
        else
        {
            ExecuteHandEffectLogic();
            ExecuteMainEffectLogic();
            casted = true;
        }

        if (casted && weaponUIController != null)
            weaponUIController.StartCooldownForCurrentSkill();
    }

    void ExecuteHandEffectLogic()
    {
        SkillData skill = skillManager != null ? skillManager.CurrentSkill : null;
        if (skill == null || skill.handEffectPrefab == null)
            return;

        if (_currentHandEffectInstance != null) Destroy(_currentHandEffectInstance);
        _currentHandEffectInstance = Instantiate(skill.handEffectPrefab, FirePoint.position, Quaternion.identity, FirePoint);
    }

    void ExecuteMainEffectLogic()
    {
        SkillData skill = skillManager != null ? skillManager.CurrentSkill : null;
        if (skill == null || skill.mainEffectPrefab == null)
            return;

        // ★★★ 第二重保险：死守最后一道关卡 ★★★
        // 如果这时候目标莫名其妙空了（比如怪突然死了或者消失了），千万别生成闪电链！
        if (_lockedTargets == null || _lockedTargets.Length == 0)
        {
            // 如果技能类型需要目标，则强制中止
            if (skill.spawnType != SkillSpawnPointType.PlayerPosition)
            {
                Debug.LogError("【严重错误】试图生成特效，但没有目标！已拦截，防止报错。");
                return;
            }
        }

        Vector3 spawnPos = Vector3.zero;
        Quaternion spawnRot = Quaternion.identity;

        switch (skill.spawnType)
        {
            case SkillSpawnPointType.Hand:
                spawnPos = FirePoint.position;
                spawnRot = FirePoint.rotation;
                break;
                
            case SkillSpawnPointType.EnemyPosition:
                if (_lockedTargets != null && _lockedTargets.Length > 0)
                {
                    Transform targetT = _lockedTargets[0];
                    spawnPos = targetT.position; 
                    Collider col = targetT.GetComponent<Collider>();
                    if(col != null) spawnPos.y = col.bounds.min.y;
                    spawnRot = Quaternion.identity; 
                }
                break;

            case SkillSpawnPointType.PlayerPosition:
                spawnPos = transform.position;
                spawnRot = transform.rotation;
                break;
        }

        GameObject instance = Instantiate(skill.mainEffectPrefab, spawnPos, spawnRot);

        var settings = instance.GetComponent<MagicFX5_EffectSettings>();
        if (settings != null)
        {
            // 必须把目标传进去，闪电链全靠这个活
            settings.Targets = _lockedTargets;
            settings.OnEffectCollisionEnter += (hit) => HandleHit(hit, skill.damage);
        }
    }

    void HandleHit(MagicFX5_EffectSettings.EffectCollisionHit hitInfo, float damage)
    {
        if (hitInfo.Target == null) return;
        var hp = hitInfo.Target.GetComponentInParent<EnemyHealth>();
        if (hp != null)
        {
            hp.TakeDamage(damage);
            Debug.Log($"<color=red>【命中】{hitInfo.Target.name} 伤害: {damage}</color>");
        }
    }

    void FindTargets(int maxCount, float range)
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, range, EnemyLayer);
        
        List<Transform> uniqueTargets = new List<Transform>();
        if (hits.Length > 0)
        {
            foreach (var hit in hits)
            {
                var rootHealth = hit.GetComponentInParent<EnemyHealth>();
                if (rootHealth != null && !uniqueTargets.Contains(rootHealth.transform))
                {
                    uniqueTargets.Add(rootHealth.transform);
                }
            }
        }

        // 如果没找到，这里会变成空数组 (Length = 0)
        int finalCount = Mathf.Min(uniqueTargets.Count, maxCount);
        _lockedTargets = new Transform[finalCount];
        for (int i = 0; i < finalCount; i++)
        {
            _lockedTargets[i] = uniqueTargets[i];
        }
        
        // 调试信息
        // if(_lockedTargets.Length == 0) Debug.Log("未锁定任何目标");
    }

    private IEnumerator ResetWeaponTypeAfterDelay(float delay)
    {
        if (delay > 0f)
        {
            yield return new WaitForSeconds(delay);
        }
        if (PlayerAnimator != null)
        {
            PlayerAnimator.SetInteger("WeaponType", 0);
        }
        if (swapWeapon != null)
        {
            swapWeapon.ForceWeaponType(E_WeaponType.Empty);
        }
    }
}
