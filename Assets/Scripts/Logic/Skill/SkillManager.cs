using System.Collections.Generic;
using UnityEngine;

public class SkillManager : MonoBehaviour
{
    [SerializeField] private MonoBehaviour skillOwner;

    public PlayerManager PlayerManager;

    public static SkillManager Instance;

    public List<SkillData> skillDataList;
    public event System.Action SkillListChanged;
    public event System.Action<SkillData> CurrentSkillChanged;

    private readonly List<ISkill> skillInstances = new();
    private Animator _animator;
    private int _currentSkillIndex;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        PlayerManager = GetComponent<PlayerManager>();
        InitializeSkills();
    }

    void Update()
    {
        for (int i = 0; i < skillInstances.Count; i++)
            skillInstances[i]?.UpdateCooldown(Time.deltaTime);
    }

    private void InitializeSkills()
    {
        if (skillOwner == null)
            skillOwner = this;
        if (skillDataList == null)
            skillDataList = new List<SkillData>();

        skillInstances.Clear();
        for (int i = 0; i < skillDataList.Count; i++)
        {
            SkillData data = skillDataList[i];
            ISkill skill = CreateSkillFromData(data);
            if (skill != null)
                skillInstances.Add(skill);
        }

        _animator = GetComponent<Animator>();
        if (skillDataList.Count > 0)
            SetCurrentSkillIndex(0);
        SkillListChanged?.Invoke();
    }

    public void RestoreSkills(List<SkillData> list, int currentIndex)
    {
        if (PlayerManager == null)
            PlayerManager = GetComponent<PlayerManager>();
        skillDataList = list ?? new List<SkillData>();
        InitializeSkills();
        SetCurrentSkillIndex(currentIndex);
    }

    private ISkill CreateSkillFromData(SkillData data)
    {
        switch (data.skillName)
        {
            case SkillName.Try:
                return new Try(data, skillOwner, PlayerManager.RuntimeStat);
            default:
                Debug.LogWarning($"Unknown skill type: {data.skillType}");
                return null;
        }
    }

    public int SkillCount => skillDataList != null ? skillDataList.Count : 0;

    public SkillData CurrentSkill => GetSkillByIndex(_currentSkillIndex);

    public List<SkillData> SkillDataList => skillDataList;

    public List<SkillData> GetSkillDataList()
    {
        return skillDataList != null ? new List<SkillData>(skillDataList) : new List<SkillData>();
    }

    public void SetCurrentSkillIndex(int index)
    {
        if (skillDataList == null || skillDataList.Count == 0)
        {
            _currentSkillIndex = 0;
            CurrentSkillChanged?.Invoke(null);
            return;
        }
        if (index < 0 || index >= skillDataList.Count)
            return;

        if (_currentSkillIndex == index)
            return;

        _currentSkillIndex = index;
        CurrentSkillChanged?.Invoke(CurrentSkill);
    }

    public void SetCurrentSkillById(string skillId)
    {
        if (string.IsNullOrWhiteSpace(skillId) || skillDataList == null)
            return;
        for (int i = 0; i < skillDataList.Count; i++)
        {
            SkillData data = skillDataList[i];
            if (IsSkillIdMatch(data, skillId))
            {
                SetCurrentSkillIndex(i);
                return;
            }
        }
    }

    public bool HasSkill(string skillId)
    {
        if (string.IsNullOrWhiteSpace(skillId) || skillDataList == null)
            return false;
        for (int i = 0; i < skillDataList.Count; i++)
        {
            if (IsSkillIdMatch(skillDataList[i], skillId))
                return true;
        }
        return false;
    }

    public SkillData GetSkillDataById(string skillId)
    {
        if (string.IsNullOrWhiteSpace(skillId) || skillDataList == null)
            return null;
        for (int i = 0; i < skillDataList.Count; i++)
        {
            SkillData data = skillDataList[i];
            if (IsSkillIdMatch(data, skillId))
                return data;
        }
        return null;
    }

    public bool RegisterSkill(SkillData data)
    {
        if (data == null)
            return false;
        if (skillDataList == null)
            skillDataList = new List<SkillData>();
        if (skillDataList.Contains(data))
            return false;
        skillDataList.Add(data);
        SkillListChanged?.Invoke();
        return true;
    }

    public bool UnregisterSkill(SkillData data)
    {
        if (data == null || skillDataList == null)
            return false;
        bool removed = skillDataList.Remove(data);
        if (removed)
        {
            if (_currentSkillIndex >= skillDataList.Count)
                _currentSkillIndex = Mathf.Max(0, skillDataList.Count - 1);
            SkillListChanged?.Invoke();
            CurrentSkillChanged?.Invoke(CurrentSkill);
        }
        return removed;
    }

    private SkillData GetSkillByIndex(int index)
    {
        if (skillDataList == null || index < 0 || index >= skillDataList.Count)
            return null;
        return skillDataList[index];
    }

    private static bool IsSkillIdMatch(SkillData data, string skillId)
    {
        if (data == null)
            return false;
        if (data.skillName.ToString() == skillId)
            return true;
        if (!string.IsNullOrWhiteSpace(data.name) && data.name == skillId)
            return true;
        return false;
    }
}
