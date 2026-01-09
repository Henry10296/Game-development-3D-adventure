using System;
using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }

    // 【关键修改】使用运行时实例而不是直接操作 SO
    public List<QuestInstance> activeQuests = new List<QuestInstance>();
    public List<QuestInstance> completedQuests = new List<QuestInstance>();

    public Action<QuestInstance> OnQuestAccepted;
    public Action<QuestInstance> OnQuestCompleted;
    public Action<QuestInstance, ObjectiveProgress> OnObjectiveUpdated;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 根据 Quest SO 获取运行时实例
    /// </summary>
    public QuestInstance GetQuestInstance(Quest questTemplate)
    {
        // 先在活跃任务中查找
        var instance = activeQuests.Find(q => q.questTemplate == questTemplate);
        if (instance != null) return instance;

        // 再在已完成任务中查找
        instance = completedQuests.Find(q => q.questTemplate == questTemplate);
        return instance;
    }

    /// <summary>
    /// 接受任务
    /// </summary>
    public bool AcceptQuest(Quest questTemplate)
    {
        // 检查是否已经接受过
        if (GetQuestInstance(questTemplate) != null)
        {
            Debug.LogWarning($"任务已经接受过: {questTemplate.questName}");
            return false;
        }

        // 创建运行时实例
        QuestInstance questInstance = new QuestInstance(questTemplate);

        if (!questInstance.CanAccept())
        {
            Debug.LogWarning($"无法接受任务: {questTemplate.questName}");
            return false;
        }

        questInstance.state = QuestState.InProgress;
        activeQuests.Add(questInstance);
        OnQuestAccepted?.Invoke(questInstance);

        Debug.Log($"✓ 接受了任务: {questTemplate.questName}, 当前状态: {questInstance.state}");
        return true;
    }

    /// <summary>
    /// 更新任务进度
    /// </summary>
    public void UpdateObjective(string questID, string objectiveID, int amount = 1)
    {
        QuestInstance questInstance = activeQuests.Find(q => q.questTemplate.questID == questID);
        if (questInstance == null)
        {
            Debug.LogWarning($"未找到活跃任务: {questID}");
            return;
        }

        var progress = questInstance.GetObjectiveProgress(objectiveID);
        if (progress == null)
        {
            Debug.LogWarning($"未找到目标: {objectiveID}");
            return;
        }

        int oldAmount = progress.currentAmount;
        questInstance.UpdateObjective(objectiveID, amount);
        OnObjectiveUpdated?.Invoke(questInstance, progress);

        Debug.Log($"任务进度更新: {questInstance.questTemplate.questName} -> {objectiveID} " +
                  $"({oldAmount} -> {progress.currentAmount}/{progress.requiredAmount})");

        // 检查任务是否完成
        if (questInstance.IsCompleted() && questInstance.state == QuestState.InProgress)
        {
            questInstance.state = QuestState.Completed;
            Debug.Log($"✓✓✓ 任务 {questInstance.questTemplate.questName} 已完成！可以去交付了");
        }
    }

    /// <summary>
    /// 交付任务（领取奖励）
    /// </summary>
    public void TurnInQuest(Quest questTemplate)
    {
        QuestInstance questInstance = activeQuests.Find(q => q.questTemplate == questTemplate);
        if (questInstance == null || questInstance.state != QuestState.Completed)
        {
            Debug.LogWarning($"无法交付任务: {questTemplate.questName}");
            return;
        }

        // 移除任务道具
        foreach (var objective in questTemplate.objectives)
        {
            if (objective.type == ObjectiveType.CollectItem && objective.targetItem != null)
            {
                InventoryManager.Instance.RemoveItem(objective.targetItem, objective.requiredAmount);
            }
        }

        // 给予奖励
        foreach (var reward in questTemplate.itemRewards)
        {
            InventoryManager.Instance.AddItem(reward.item, reward.quantity);
        }

        activeQuests.Remove(questInstance);
        completedQuests.Add(questInstance);
        OnQuestCompleted?.Invoke(questInstance);

        Debug.Log($"✓ 完成任务: {questTemplate.questName}，获得奖励！");
    }

    /// <summary>
    /// 当拾取道具时自动更新任务进度
    /// </summary>
    public void OnItemCollected(Item item, int quantity)
    {
        Debug.Log($"→ 拾取道具触发: {item.itemName} x{quantity}");

        foreach (var questInstance in activeQuests)
        {
            foreach (var objective in questInstance.questTemplate.objectives)
            {
                if (objective.type == ObjectiveType.CollectItem && objective.targetItem == item)
                {
                    Debug.Log($"  → 匹配到任务: {questInstance.questTemplate.questName}");
                    UpdateObjective(questInstance.questTemplate.questID, objective.objectiveID, quantity);
                }
            }
        }
    }

    /// <summary>
    /// 检查任务状态（供对话系统使用）
    /// </summary>
    public QuestState GetQuestState(Quest questTemplate)
    {
        var instance = GetQuestInstance(questTemplate);
        if (instance == null)
            return QuestState.NotStarted;
        return instance.state;
    }

    /// <summary>
    /// 调试：打印所有活跃任务状态
    /// </summary>
    [ContextMenu("Debug: Print Active Quests")]
    public void DebugPrintActiveQuests()
    {
        Debug.Log("=== 活跃任务列表 ===");
        foreach (var quest in activeQuests)
        {
            Debug.Log($"- {quest.questTemplate.questName}: {quest.state}");
            foreach (var progress in quest.objectiveProgress)
            {
                Debug.Log($"  └─ {progress.objectiveID}: {progress.currentAmount}/{progress.requiredAmount}");
            }
        }
    }
}