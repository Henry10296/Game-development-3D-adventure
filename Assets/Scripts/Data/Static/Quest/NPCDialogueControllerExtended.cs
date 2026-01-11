using System.Collections.Generic;
using UnityEngine;
using UnityTemplateProjects.Logic.EventManager;

public class NPCDialogueControllerExtended : NPCDialogueController
{
    [Header("NPC信息")]
    public string npcID;

    [Header("任务相关")]
    public List<Quest> relatedQuests = new();

    private void Start()
    {
        base.Start();
    }

    public bool HasAvailableQuests()
    {
        foreach (var quest in relatedQuests)
        {
            var state = QuestManager.Instance.GetQuestState(quest);
            if (state == QuestState.NotStarted)
            {
                var instance = new QuestInstance(quest);
                if (instance.CanAccept())
                    return true;
            }
        }
        return false;
    }

    public bool HasCompletableQuests()
    {
        foreach (var quest in relatedQuests)
        {
            var state = QuestManager.Instance.GetQuestState(quest);
            if (state == QuestState.Completed)
                return true;
        }
        return false;
    }

    /// <summary>
    /// 获取合适的对话树
    /// </summary>
    public DialogueTree GetAppropriateDialogue()
    {
        Debug.Log($"=== {npcID} 开始选择对话树 ===");

        // 1. 优先：有没有【已完成】但还没交付的任务？
        foreach (var quest in relatedQuests)
        {
            var state = QuestManager.Instance.GetQuestState(quest);
            Debug.Log($"  检查任务: {quest.questName}, 状态: {state}");

            if (state == QuestState.Completed && quest.completeDialogue != null)
            {
                Debug.Log($"  → 选择【完成对话】: {quest.questName}");
                return quest.completeDialogue;
            }
        }

        // 2. 其次：有没有【可接取】的任务？
        foreach (var quest in relatedQuests)
        {
            var state = QuestManager.Instance.GetQuestState(quest);
            
            if (state == QuestState.NotStarted && quest.acceptDialogue != null)
            {
                var tempInstance = new QuestInstance(quest);
                if (tempInstance.CanAccept())
                {
                    Debug.Log($"  → 选择【接取对话】: {quest.questName}");
                    return quest.acceptDialogue;
                }
            }
        }

        // 3. 再次：有没有【进行中】的任务？
        foreach (var quest in relatedQuests)
        {
            var state = QuestManager.Instance.GetQuestState(quest);
            
            if (state == QuestState.InProgress)
            {
                Debug.Log($"  → 任务进行中: {quest.questName}，使用默认对话");
                // 这里返回默认对话，让 QuestCheckNode 来处理
                break;
            }
        }

        // 4. 都没有，播放默认闲聊
        Debug.Log($"  → 选择【默认对话】");
        return dialogueTree;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameEventManager.Instance != null)
            {
                GameEventManager.Instance.TriggerNPCTalked(npcID);
            }

            // 【关键】动态获取正确的对话树
            var appropriateTree = GetAppropriateDialogue();
            
            // 手动赋值给父类的变量
            this.dialogueTree = appropriateTree;
            
            SetDialogue();
        }
    }
}