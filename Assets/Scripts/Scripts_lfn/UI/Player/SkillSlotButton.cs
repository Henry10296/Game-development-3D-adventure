using UnityEngine;
using UnityEngine.UI;

public class SkillSlotButton : MonoBehaviour
{
    public enum SkillGroup
    {
        ActiveOnly,   // 只能被选为主技能
        PassiveOnly,  // 只能被选为副技能
        Both          // 可同时作为主/副（以后想扩展可以用）
    }

    [Header("Skill Info")]
    public string skillId;        // 技能ID
    public string displayName;    // 展示名字
    public Sprite icon;           // 技能图标

    [Header("Select Group")]
    public SkillGroup group = SkillGroup.ActiveOnly;  // 默认当主技能候选

    [HideInInspector] public WeaponUIController owner;  // 由控制器在 Awake 里注入

    private void Awake()
    {
        // 如果按钮本身有 Image，就顺便把图标贴上去
        var img = GetComponent<Image>();
        if (img != null && icon != null)
        {
            img.sprite = icon;
        }
    }

    // 在 Button 的 OnClick 里调用这个方法
    public void OnClick()
    {
        if (owner != null)
        {
            owner.OnSkillButtonClicked(this);
        }
    }
}