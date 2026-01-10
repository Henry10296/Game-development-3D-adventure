using UnityEngine;
public enum SkillType { 
    /// <summary>
    /// 主动
    /// </summary>
    Active, 
    /// <summary>
    /// 被动
    /// </summary>
    Passive 
}
public enum SkillName 
{ 
Try=1<<0,

}

public enum SkillSpawnPointType
{
    Hand,
    EnemyPosition,
    PlayerPosition
}
[CreateAssetMenu(fileName = "SkillData", menuName = "Game/SkillData")]
public class SkillData :ScriptableObject
{
    /// <summary>
    /// 名字
    /// </summary>
    public SkillName skillName;
    /// <summary>
    /// 技能类
    /// </summary>
    public SkillType skillType;
    /// <summary>
    /// 技能图标
    /// </summary>
    public Sprite skillIcon;
    
    /// <summary>
    /// 法力消耗
    /// </summary>
    public float Cost;
    /// <summary>
    /// 冷却时间
    /// </summary>
    public float cooldown = 1f;
    /// <summary>
    /// 伤害值
    /// </summary>
    public float damage = 50f;
    /// <summary>
    /// 范围
    /// </summary>
    public float range = 5f;
    /// <summary>
    /// 效果预制体
    /// </summary>
    public GameObject effectPrefab;
    public GameObject hiteffectPrefab;

    [Header("Attack VFX")]
    public GameObject mainEffectPrefab;
    public GameObject handEffectPrefab;

    [Header("Attack Logic")]
    public SkillSpawnPointType spawnType = SkillSpawnPointType.Hand;
    public string animationTrigger = "Attack1";
    public float resetWeaponTypeDelay = 0.1f;
    public int maxTargets = 1;

}
[CreateAssetMenu(menuName = "Skills/ActiveSkill")]
public class ActiveSkillData : SkillData
{



}

public class PassiveSkillData_SO : SkillData
{
    
}


public interface ISkill
{
    SkillData Data { get; }
    bool CanCast();
    /// <summary>
    /// 施放技能
    /// </summary>
    void Cast();
    /// <summary>
    /// 执行技能效果
    /// </summary>
    void Execute();
    /// <summary>
    /// 更新冷却时间
    /// </summary>
    /// <param name="deltaTime"></param>
    void UpdateCooldown(float deltaTime);
}


public class SkillBase : ISkill
{
    public SkillData Data { get; private set; }
    protected float currentCooldown;
    protected MonoBehaviour player;
    
    protected PlayerRuntimeStat PlayerStat;

    public SkillBase(SkillData data, MonoBehaviour player, PlayerRuntimeStat playerStat)
    {
        Data = data;
        this.player = player;
        PlayerStat= playerStat;
    }

    public virtual bool CanCast()
    {
        return currentCooldown <= 0 && PlayerStat.pneuma >= Data.Cost;
    }

    public void Cast()
    {
        if (!CanCast()) return;
        PlayerStat.pneuma = Mathf.Max(0f, PlayerStat.pneuma - Data.Cost);
        currentCooldown = Data.cooldown;
        Execute();
    }

    public virtual void Execute()
    {
        
    }

    public void UpdateCooldown(float deltaTime)
    {
        if (currentCooldown > 0)
            currentCooldown -= deltaTime;
    }
}
