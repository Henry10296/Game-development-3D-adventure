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
    
    // 【移除】不再在 SO 中存储运行时数据
    // public int currentAmount;
    // public bool IsCompleted => currentAmount >= requiredAmount;
}

/// <summary>
/// Quest ScriptableObject - 仅作为模板数据
/// 运行时状态由 QuestInstance 管理
/// </summary>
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
    public DialogueTree acceptDialogue;
    public DialogueTree completeDialogue;
    
    // 【移除】不再在 SO 中存储运行时状态
    // [HideInInspector] public QuestState state = QuestState.NotStarted;
    
    // 【移除】这些方法现在由 QuestInstance 处理
    // OnEnable, ResetQuest, CanAccept, IsCompleted 等
}

[System.Serializable]
public class ItemReward
{
    public Item item;
    public int quantity;
}

/// <summary>
/// 运行时任务实例 - 包装 ScriptableObject Quest
/// 这样可以避免直接修改 SO 资产
/// </summary>
[System.Serializable]
public class QuestInstance
{
    public Quest questTemplate; // 引用原始 SO 模板
    public QuestState state;
    public List<ObjectiveProgress> objectiveProgress;

    public QuestInstance(Quest template)
    {
        questTemplate = template;
        state = QuestState.NotStarted;
        objectiveProgress = new List<ObjectiveProgress>();

        // 初始化目标进度
        foreach (var objective in template.objectives)
        {
            objectiveProgress.Add(new ObjectiveProgress
            {
                objectiveID = objective.objectiveID,
                currentAmount = 0,
                requiredAmount = objective.requiredAmount
            });
        }
    }

    public bool CanAccept()
    {
        if (state != QuestState.NotStarted) return false;

        // 检查前置任务
        foreach (var prereq in questTemplate.prerequisiteQuests)
        {
            // 需要检查 QuestManager 中该前置任务是否已完成
            var prereqInstance = QuestManager.Instance.GetQuestInstance(prereq);
            if (prereqInstance == null || prereqInstance.state != QuestState.Completed)
                return false;
        }
        return true;
    }

    public bool IsCompleted()
    {
        foreach (var progress in objectiveProgress)
        {
            if (progress.currentAmount < progress.requiredAmount)
                return false;
        }
        return true;
    }

    public void UpdateObjective(string objectiveID, int amount)
    {
        var progress = objectiveProgress.Find(p => p.objectiveID == objectiveID);
        if (progress != null)
        {
            progress.currentAmount = Mathf.Min(
                progress.currentAmount + amount, 
                progress.requiredAmount
            );
        }
    }

    public ObjectiveProgress GetObjectiveProgress(string objectiveID)
    {
        return objectiveProgress.Find(p => p.objectiveID == objectiveID);
    }
}

[System.Serializable]
public class ObjectiveProgress
{
    public string objectiveID;
    public int currentAmount;
    public int requiredAmount;
}