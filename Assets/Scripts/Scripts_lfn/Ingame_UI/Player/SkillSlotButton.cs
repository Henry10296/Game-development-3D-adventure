using UnityEngine;
using UnityEngine.UI;

public class SkillSlotButton : MonoBehaviour
{
    [Header("Skill Info")]
    public string skillId;
    public string displayName;
    public Sprite icon; // 真实技能图标（解锁后显示）

    [Header("Unlock Settings")]
    [Tooltip("初始是否解锁。你的要求是：全部未解锁，所以保持 false。")]
    public bool startUnlocked = false;

    [Tooltip("未解锁时，用这个 Sprite 代替技能图标（空槽位图标）")]
    public Sprite lockedPlaceholderIcon;

    [Header("Cooldown Settings (Per Skill)")]
    public float baseCooldownSeconds = 5f;

    [Header("Cooldown UI (Button)")]
    public Image cooldownFillImage;

    [Header("Lock UI")]
    public GameObject lockObject;

    [HideInInspector] public WeaponUIController owner;

    // ==== 状态 ====
    public bool IsUnlocked { get; private set; } = false;

    public bool IsCoolingDown => _cooldownRemaining > 0f;
    public float CooldownDuration => _cooldownDuration;
    public float CooldownRemaining => _cooldownRemaining;

    public float CooldownRatio
    {
        get
        {
            if (_cooldownDuration <= 0f) return 0f;
            return Mathf.Clamp01(_cooldownRemaining / _cooldownDuration);
        }
    }

    private float _cooldownDuration = 0f;
    private float _cooldownRemaining = 0f;

    // 按钮自身的 Image（用于显示技能图标/空槽位图标）
    private Image _selfImage;

    private void Awake()
    {
        _selfImage = GetComponent<Image>();

        // 先设定初始解锁状态（你要全部未解锁）
        IsUnlocked = startUnlocked;

        // 刷新所有 UI
        RefreshIconUI();
        RefreshLockUI();
        RefreshCooldownUI();
    }

    private void Update()
    {
        if (_cooldownRemaining > 0f)
        {
            _cooldownRemaining -= Time.unscaledDeltaTime;
            if (_cooldownRemaining < 0f) _cooldownRemaining = 0f;
            RefreshCooldownUI();
        }
    }

    // Button OnClick 绑定这个
    public void OnClick()
    {
        if (owner != null)
            owner.OnSkillButtonClicked(this);
    }

    // ===== 冷却控制 =====
    public void StartCooldown()
    {
        StartCooldown(baseCooldownSeconds);
    }

    public void StartCooldown(float seconds)
    {
        seconds = Mathf.Max(0f, seconds);
        _cooldownDuration = seconds;
        _cooldownRemaining = seconds;
        RefreshCooldownUI();
        Debug.Log($"[Skill] {displayName} cooldown started: {seconds:0.0}s");
    }

    private void RefreshCooldownUI()
    {
        if (cooldownFillImage == null) return;

        if (_cooldownDuration <= 0f || _cooldownRemaining <= 0f)
        {
            cooldownFillImage.fillAmount = 0f;
            cooldownFillImage.gameObject.SetActive(false);
            return;
        }

        cooldownFillImage.gameObject.SetActive(true);
        cooldownFillImage.fillAmount = CooldownRatio; // 1 -> 0
    }

    // ===== 解锁控制 =====
    public void SetUnlocked(bool unlocked)
    {
        IsUnlocked = unlocked;

        RefreshIconUI();
        RefreshLockUI();

        Debug.Log($"[Skill] {displayName} unlocked = {IsUnlocked}");
    }

    private void RefreshLockUI()
    {
        if (lockObject != null)
            lockObject.SetActive(!IsUnlocked);
    }

    private void RefreshIconUI()
    {
        if (_selfImage == null) return;

        if (!IsUnlocked)
        {
            // 未解锁：显示空槽位图标（如果你没填，就保持原样不动）
            if (lockedPlaceholderIcon != null)
                _selfImage.sprite = lockedPlaceholderIcon;
        }
        else
        {
            // 解锁：恢复真实技能图标
            if (icon != null)
                _selfImage.sprite = icon;
        }
    }
}
