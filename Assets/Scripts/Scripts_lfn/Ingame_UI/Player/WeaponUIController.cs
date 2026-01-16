using UnityEngine;
using UnityEngine.UI;

public class WeaponUIController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject skillButtonsPanel;      // Tab 显示/隐藏

    [Header("Current Skill Display (Main Slot)")]
    public Image activeSkillImage;
    public Text activeSkillLabel;             // 可空

    [Header("Main Slot Cooldown Overlay")]
    [Tooltip("主技能槽位的黑色遮罩 Image（Type=Filled），显示当前选中技能CD")]
    public Image mainSlotCooldownFill;

    [Header("Skill Buttons")]
    public SkillSlotButton[] skillButtons;    // 前 4 个支持快捷键

    [Header("Input")]
    public KeyCode toggleKey = KeyCode.Tab;
    public bool enableNumberHotkeys = true;

    [Header("Cooldown Feature")]
    public bool enableCooldown = true;
    [Tooltip("冷却中是否禁止选择该技能")]
    public bool blockSelectWhenCooling = true;

    [Header("Unlock Feature")]
    public bool enableUnlock = true;
    [Tooltip("未解锁是否禁止选择该技能（强制建议开启）")]
    public bool blockSelectWhenLocked = true;

    [Header("Debug Hotkeys")]
    [Tooltip("按住此键 + 数字键 1-4，让对应技能进入 CD（使用该技能自己的 baseCooldownSeconds）")]
    public KeyCode cooldownDebugKey = KeyCode.I;

    [Tooltip("按住此键 + 数字键 1-4，切换对应技能解锁状态")]
    public KeyCode unlockToggleDebugKey = KeyCode.O;

    [Header("Skill Manager")]
    [SerializeField] private SkillManager skillManager;

    [Header("Weapon Icons")]
    public Image lightWeaponIcon;
    public Image heavyWeaponIcon;
    public Image emptyWeaponIcon;
    [Range(0f, 1f)] public float unequippedAlpha = 0.5f;

    private bool _isPanelVisible = true;
    private SkillSlotButton _currentSkill;
    private bool _skillManagerBound;
    private bool _hasLightWeapon;
    private bool _hasHeavyWeapon;
    private E_WeaponType _equippedWeapon = E_WeaponType.Empty;

    private void Awake()
    {
        if (skillButtons != null)
        {
            foreach (var btn in skillButtons)
            {
                if (btn != null)
                    btn.owner = this;
            }
        }
        BindSkillManager();
    }

    private void Start()
    {
        SetSkillButtonsVisible(true);

        RefreshUnlocksFromSkillManager();

        // 可选：默认选中第一个（但会受未解锁/CD影响）
        if (skillButtons != null && skillButtons.Length > 0 && skillButtons[0] != null)
        {
            TrySelectSkill(skillButtons[0]);
        }

        RefreshMainSlotCooldownUI(); // 初始化主槽位遮罩
        RefreshWeaponIcons();
    }

    private void OnEnable()
    {
        BindSkillManager();
        RefreshUnlocksFromSkillManager();
    }

    private void OnDisable()
    {
        if (skillManager != null)
            skillManager.SkillListChanged -= RefreshUnlocksFromSkillManager;
        _skillManagerBound = false;
    }

    private void Update()
    {
        // Tab 显示/隐藏技能面板
        if (Input.GetKeyDown(toggleKey))
        {
            SetSkillButtonsVisible(!_isPanelVisible);
        }

        // 面板打开时：数字键选择技能
        if (_isPanelVisible && enableNumberHotkeys)
        {
            if (Input.GetKeyDown(KeyCode.Alpha4)) TrySelectSkillByIndex(0);
            else if (Input.GetKeyDown(KeyCode.Alpha5)) TrySelectSkillByIndex(1);
            else if (Input.GetKeyDown(KeyCode.Alpha6)) TrySelectSkillByIndex(2);
            else if (Input.GetKeyDown(KeyCode.Alpha7)) TrySelectSkillByIndex(3);
        }

        // Debug：I + 数字键 -> 让对应技能进入自己的 CD
        if (enableCooldown && Input.GetKey(cooldownDebugKey))
        {
            if (Input.GetKeyDown(KeyCode.Alpha4)) ForceCooldownByIndex(0);
            else if (Input.GetKeyDown(KeyCode.Alpha5)) ForceCooldownByIndex(1);
            else if (Input.GetKeyDown(KeyCode.Alpha6)) ForceCooldownByIndex(2);
            else if (Input.GetKeyDown(KeyCode.Alpha7)) ForceCooldownByIndex(3);
        }

        // Debug：O + 数字键 -> 切换解锁
        if (enableUnlock && Input.GetKey(unlockToggleDebugKey))
        {
            if (Input.GetKeyDown(KeyCode.Alpha4)) ToggleUnlockByIndex(0);
            else if (Input.GetKeyDown(KeyCode.Alpha5)) ToggleUnlockByIndex(1);
            else if (Input.GetKeyDown(KeyCode.Alpha6)) ToggleUnlockByIndex(2);
            else if (Input.GetKeyDown(KeyCode.Alpha7)) ToggleUnlockByIndex(3);
        }

        // 主槽位 CD 遮罩需要实时刷新（跟随当前选中技能的 remaining/duration）
        if (enableCooldown)
        {
            RefreshMainSlotCooldownUI();
        }
        else
        {
            // 关闭CD功能时确保遮罩隐藏
            SetMainSlotCooldownVisible(false, 0f);
        }
    }

    private void SetSkillButtonsVisible(bool visible)
    {
        _isPanelVisible = visible;
        if (skillButtonsPanel != null)
            skillButtonsPanel.SetActive(visible);
    }

    private void TrySelectSkillByIndex(int index)
    {
        if (skillButtons == null) return;
        if (index < 0 || index >= skillButtons.Length) return;

        var slot = skillButtons[index];
        if (slot == null) return;

        TrySelectSkill(slot);
    }

    // 被 SkillSlotButton 调用（按钮点击）
    public void OnSkillButtonClicked(SkillSlotButton slot)
    {
        if (slot == null) return;
        TrySelectSkill(slot);
    }

    private void TrySelectSkill(SkillSlotButton slot)
    {
        // 1) 未解锁强制拦截（你要求：未解锁不可以选中）
        if (enableUnlock && blockSelectWhenLocked && !slot.IsUnlocked)
        {
            Debug.Log($"[Skill] {slot.displayName} is LOCKED, cannot select.");
            return;
        }

        // 2) 冷却中是否拦截（可选）
        if (enableCooldown && blockSelectWhenCooling && slot.IsCoolingDown)
        {
            Debug.Log($"[Skill] {slot.displayName} is cooling down, cannot select.");
            return;
        }

        SetActiveSkill(slot);
    }

    private void SetActiveSkill(SkillSlotButton slot)
    {
        _currentSkill = slot;

        if (activeSkillImage != null && slot.icon != null)
            activeSkillImage.sprite = slot.icon;

        if (activeSkillLabel != null)
            activeSkillLabel.text = slot.displayName;

        Debug.Log($"Active Skill set to: {slot.displayName} ({slot.skillId})");

        // 切换技能不会影响CD：因为CD状态在 slot 自己身上，不做任何重置
        RefreshMainSlotCooldownUI();

        if (skillManager != null)
            skillManager.SetCurrentSkillById(slot.skillId);
    }

    private void ForceCooldownByIndex(int index)
    {
        if (skillButtons == null) return;
        if (index < 0 || index >= skillButtons.Length) return;

        var slot = skillButtons[index];
        if (slot == null) return;

        slot.StartCooldown(); // 使用该技能自己的 baseCooldownSeconds
        RefreshMainSlotCooldownUI(); // 如果当前选中就是它，主槽位立刻显示
    }

    private void ToggleUnlockByIndex(int index)
    {
        if (skillButtons == null) return;
        if (index < 0 || index >= skillButtons.Length) return;

        var slot = skillButtons[index];
        if (slot == null) return;

        slot.SetUnlocked(!slot.IsUnlocked);

        // 如果你把当前技能锁掉了，建议自动清空主槽位（可选）
        if (enableUnlock && blockSelectWhenLocked && _currentSkill == slot && !slot.IsUnlocked)
        {
            _currentSkill = null;
            // 主槽位图标要不要清空由你决定，这里不强制改 icon
            RefreshMainSlotCooldownUI();
        }
    }

    // ===== 主槽位 CD 显示 =====

    private void RefreshMainSlotCooldownUI()
    {
        if (mainSlotCooldownFill == null)
            return;

        if (_currentSkill == null)
        {
            SetMainSlotCooldownVisible(false, 0f);
            return;
        }

        // 如果CD功能关了，或当前技能没有在CD，就隐藏
        if (!enableCooldown || !_currentSkill.IsCoolingDown)
        {
            SetMainSlotCooldownVisible(false, 0f);
            return;
        }

        // 显示比例：remaining/duration
        SetMainSlotCooldownVisible(true, _currentSkill.CooldownRatio);
    }

    private void SetMainSlotCooldownVisible(bool visible, float ratio)
    {
        if (mainSlotCooldownFill == null) return;

        mainSlotCooldownFill.gameObject.SetActive(visible);
        if (visible)
            mainSlotCooldownFill.fillAmount = Mathf.Clamp01(ratio);
        else
            mainSlotCooldownFill.fillAmount = 0f;
    }

    public void StartCooldownForCurrentSkill()
    {
        if (!enableCooldown || _currentSkill == null)
            return;
        _currentSkill.StartCooldown();
        RefreshMainSlotCooldownUI();
    }

    private void BindSkillManager()
    {
        if (skillManager == null)
        {
            if (PlayerManager.Instance != null)
                skillManager = PlayerManager.Instance.GetComponent<SkillManager>();
            if (skillManager == null)
                skillManager = FindObjectOfType<SkillManager>();
        }
        if (skillManager != null && !_skillManagerBound)
        {
            skillManager.SkillListChanged += RefreshUnlocksFromSkillManager;
            _skillManagerBound = true;
        }
    }

    private void RefreshUnlocksFromSkillManager()
    {
        if (!enableUnlock || skillManager == null || skillButtons == null)
            return;
        for (int i = 0; i < skillButtons.Length; i++)
        {
            SkillSlotButton slot = skillButtons[i];
            if (slot == null)
                continue;
            SkillData data = skillManager.GetSkillDataById(slot.skillId);
            bool unlocked = data != null;
            if (unlocked)
            {
                if (data.skillIcon != null)
                    slot.icon = data.skillIcon;
                slot.baseCooldownSeconds = data.cooldown;
                if (string.IsNullOrWhiteSpace(slot.displayName))
                    slot.displayName = data.skillName.ToString();
            }
            slot.SetUnlocked(unlocked);
        }
    }

    public void SetWeaponOwned(E_WeaponType weaponType, bool owned)
    {
        if (weaponType == E_WeaponType.Katana)
            _hasLightWeapon = owned;
        else if (weaponType == E_WeaponType.GreatSword)
            _hasHeavyWeapon = owned;

        RefreshWeaponIcons();
    }

    public void SetEquippedWeapon(E_WeaponType weaponType)
    {
        _equippedWeapon = weaponType;
        RefreshWeaponIcons();
    }

    private void RefreshWeaponIcons()
    {
        bool isEmpty = _equippedWeapon == E_WeaponType.Empty;

        bool showLight = !isEmpty && _equippedWeapon == E_WeaponType.Katana && _hasLightWeapon;
        bool showHeavy = !isEmpty && _equippedWeapon == E_WeaponType.GreatSword && _hasHeavyWeapon;

        SetWeaponIconState(lightWeaponIcon, showLight, true);
        SetWeaponIconState(heavyWeaponIcon, showHeavy, true);

        if (emptyWeaponIcon != null)
            emptyWeaponIcon.gameObject.SetActive(isEmpty);
    }

    private void SetWeaponIconState(Image icon, bool owned, bool equipped)
    {
        if (icon == null)
            return;

        icon.gameObject.SetActive(owned);
        Color c = icon.color;
        c.a = owned ? (equipped ? 1f : Mathf.Clamp01(unequippedAlpha)) : 0f;
        icon.color = c;
    }
}

