using System.Collections.Generic;
using UnityEngine;

public static class SaveLookup
{
    private static Dictionary<string, Item> _items;
    private static Dictionary<string, Quest> _quests;
    private static Dictionary<string, SkillData> _skills;

    public static Item FindItem(string id)
    {
        if (string.IsNullOrEmpty(id))
            return null;
        EnsureItems();
        _items.TryGetValue(id, out var item);
        return item;
    }

    public static Quest FindQuest(string id)
    {
        if (string.IsNullOrEmpty(id))
            return null;
        EnsureQuests();
        _quests.TryGetValue(id, out var quest);
        return quest;
    }

    public static SkillData FindSkill(string id)
    {
        if (string.IsNullOrEmpty(id))
            return null;
        EnsureSkills();
        _skills.TryGetValue(id, out var skill);
        return skill;
    }

    private static void EnsureItems()
    {
        if (_items != null)
            return;
        _items = new Dictionary<string, Item>();
        var items = Resources.LoadAll<Item>(string.Empty);
        foreach (var item in items)
        {
            if (item != null && !string.IsNullOrEmpty(item.itemID))
                _items[item.itemID] = item;
        }
    }

    private static void EnsureQuests()
    {
        if (_quests != null)
            return;
        _quests = new Dictionary<string, Quest>();
        var quests = Resources.LoadAll<Quest>(string.Empty);
        foreach (var quest in quests)
        {
            if (quest != null && !string.IsNullOrEmpty(quest.questID))
                _quests[quest.questID] = quest;
        }
    }

    private static void EnsureSkills()
    {
        if (_skills != null)
            return;
        _skills = new Dictionary<string, SkillData>();
        var skills = Resources.LoadAll<SkillData>(string.Empty);
        foreach (var skill in skills)
        {
            if (skill == null)
                continue;
            var id = skill.skillName.ToString();
            if (!string.IsNullOrEmpty(id))
                _skills[id] = skill;
        }
    }
}
