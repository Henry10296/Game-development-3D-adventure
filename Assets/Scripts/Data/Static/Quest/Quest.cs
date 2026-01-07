using System.Collections.Generic;
using UnityEngine;

public enum QuestState
{
    NotStarted,
    InProgress,
    Completed,
    Failed
}

public enum ObjectiveType
{
    CollectItem,
    TalkToNPC,
    KillEnemy,
    ReachLocation,
    UseItem
}

[System.Serializable]
public class QuestObjective
{
    public string objectiveID;
    public ObjectiveType type;
    [TextArea] public string description;
    
    public Item targetItem;
    public string targetNPCID;
    public string targetEnemyID;
    
    public int requiredAmount;
    public int currentAmount;
    
    public bool IsCompleted => currentAmount >= requiredAmount;

    public void UpdateProgress(int amount)
    {
        currentAmount = Mathf.Min(currentAmount + amount, requiredAmount);
    }
}

[CreateAssetMenu(fileName = "New Quest", menuName = "Game Systems/Quest")]
public class Quest : ScriptableObject
{
    [Header("任务信息")]
    public string questID;
    public string questName;
    [TextArea] public string questDescription;
    public Sprite questIcon;
    
    [Header("任务目标")]
    public List<QuestObjective> objectives = new List<QuestObjective>();
    
    [Header("前置条件")]
    public List<Quest> prerequisiteQuests = new List<Quest>();
    
    [Header("奖励")]
    public int experienceReward;
    public int goldReward;
    public List<ItemReward> itemRewards = new List<ItemReward>();
    
    [Header("对话树关联")]
    public DialogueTree acceptDialogue;    // 【修复】取消注释
    public DialogueTree completeDialogue;  // 【修复】取消注释
    
    [HideInInspector] public QuestState state = QuestState.NotStarted;

    public bool CanAccept()
    {
        if (state != QuestState.NotStarted) return false;
        
        foreach (var prereq in prerequisiteQuests)
        {
            if (prereq.state != QuestState.Completed)
                return false;
        }
        return true;
    }

    public bool IsCompleted()
    {
        foreach (var objective in objectives)
        {
            if (!objective.IsCompleted) return false;
        }
        return true;
    }
}

[System.Serializable]
public class ItemReward
{
    public Item item;
    public int quantity;
}