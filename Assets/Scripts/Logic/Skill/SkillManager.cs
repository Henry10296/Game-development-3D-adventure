using System.Collections.Generic;
using UnityEngine;

public class SkillManager : MonoBehaviour
{
    [SerializeField] private MonoBehaviour skillOwner;

    public PlayerManager PlayerManager;
    // 角色
    public List<SkillData> skillDataList;        // Inspector 拖入的技能数据列表

    private Dictionary<KeyCode, ISkill> skillSlots = new Dictionary<KeyCode, ISkill>();
    private KeyCode[] skillKeys = { KeyCode.Q, KeyCode.E, KeyCode.R, KeyCode.F };
    private Animator _animator;
    void Start()
    {
        PlayerManager = GetComponent<PlayerManager>();
        if (skillOwner == null)
            skillOwner = this;
        for (int i = 0; i < skillDataList.Count && i < skillKeys.Length; i++)
        {
            SkillData data = skillDataList[i];

            // 使用绑定的 SkillData 创建具体技能
            ISkill skill = CreateSkillFromData(data);
          
            skillSlots[skillKeys[i]] = skill;
        }
    
        _animator = GetComponent<Animator>();
    } 

    void Update()
    {
       
        foreach (var kv in skillSlots)
        {
            KeyCode key = kv.Key;
            ISkill skill = kv.Value;

            if (Input.GetKeyDown(key))
            {
                if (skill != null && skill.CanCast())
                {
                    _animator.SetTrigger("Attack");
                    skill.Cast();
                    Debug.Log($"Cast {skill.Data.skillName}");
                }
            }

            skill?.UpdateCooldown(Time.deltaTime);
        }
    }
    private ISkill CreateSkillFromData(SkillData data)
    {
        switch (data.skillName)
        {
            case SkillName.Try:
                return new Try(data, skillOwner, PlayerManager.RuntimeStat);
                break;
           
            default:
                Debug.LogWarning($"未知技能类型: {data.skillType}");
                return null;
        }
    }

    // 获取当前技能槽所有 SkillData
    public List<SkillData> GetSkillDataList()
    {
        List<SkillData> list = new List<SkillData>();
        foreach (var kv in skillSlots)
        {
            if (kv.Value != null)
                list.Add(kv.Value.Data);
        }
        return list;
    }
}
