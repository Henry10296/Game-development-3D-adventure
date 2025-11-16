using UnityEngine;
using UnityEngine.UI;

public class WeaponUIController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject skillButtonsPanel;     // 上面那排按钮的父物体（Tab 显示/隐藏）

    [Header("Current Skill Display")]
    public Image activeSkillImage;           // 当前主技能圆圈的 Image
    public Text  activeSkillLabel;           // 主技能文字（可空）

    public Image passiveSkillImage;          // 当前副技能圆圈的 Image
    public Text  passiveSkillLabel;          // 副技能文字（可空）

    [Header("Skill Buttons")]
    public SkillSlotButton[] skillButtons;   // 上面那排 5 个按钮

    [Header("Input")]
    public KeyCode toggleKey = KeyCode.Tab;  // Tab 呼出 / 收起

    private bool _isPanelVisible = true;

    private void Awake()
    {
        // 给每个按钮注入 owner
        if (skillButtons != null)
        {
            foreach (var btn in skillButtons)
            {
                if (btn != null)
                    btn.owner = this;
            }
        }
    }

    private void Start()
    {
        // 如果你希望一开始就隐藏那一排按钮，可以改成 false
        SetSkillButtonsVisible(true);
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            SetSkillButtonsVisible(!_isPanelVisible);
        }
    }

    private void SetSkillButtonsVisible(bool visible)
    {
        _isPanelVisible = visible;
        if (skillButtonsPanel != null)
            skillButtonsPanel.SetActive(visible);
    }

    // 被 SkillSlotButton 调用
    public void OnSkillButtonClicked(SkillSlotButton slot)
    {
        if (slot == null) return;

        switch (slot.group)
        {
            case SkillSlotButton.SkillGroup.ActiveOnly:
                SetActiveSkill(slot);
                break;

            case SkillSlotButton.SkillGroup.PassiveOnly:
                SetPassiveSkill(slot);
                break;

            case SkillSlotButton.SkillGroup.Both:
                // 目前默认当作主技能使用
                SetActiveSkill(slot);
                break;
        }
    }

    private void SetActiveSkill(SkillSlotButton slot)
    {
        if (activeSkillImage != null && slot.icon != null)
            activeSkillImage.sprite = slot.icon;

        if (activeSkillLabel != null)
            activeSkillLabel.text = slot.displayName;

        Debug.Log($"Active Skill set to: {slot.displayName} ({slot.skillId})");
        // TODO：这里可以通知玩家逻辑：当前主动技能 = slot.skillId
    }

    private void SetPassiveSkill(SkillSlotButton slot)
    {
        if (passiveSkillImage != null && slot.icon != null)
            passiveSkillImage.sprite = slot.icon;

        if (passiveSkillLabel != null)
            passiveSkillLabel.text = slot.displayName;

        Debug.Log($"Passive Skill set to: {slot.displayName} ({slot.skillId}) [Passive]");
        // TODO：这里可以通知玩家逻辑：当前被动技能 = slot.skillId
    }
}
