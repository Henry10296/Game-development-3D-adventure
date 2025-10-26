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

}
[CreateAssetMenu(fileName = "SkillData", menuName = "Game/SkillData")]
public abstract class SkillData :ScriptableObject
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

}
[CreateAssetMenu(menuName = "Skills/ActiveSkill")]
public class ActiveSkillData : SkillData
{
    /// <summary>
    /// 法力消耗
    /// </summary>
    public float Cost;
    /// <summary>
    /// 特效
    /// </summary>
    public GameObject vfxPrefab;

}

public class PassiveSkillData_SO : SkillData
{
    
}