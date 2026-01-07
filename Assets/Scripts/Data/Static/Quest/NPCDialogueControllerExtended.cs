using System.Collections.Generic;
using UnityEngine;
using UnityTemplateProjects.Logic.EventManager;

public class NPCDialogueControllerExtended : NPCDialogueController
{
    [Header("NPC信息")]
    public string npcID;

    [Header("任务相关")]
    public List<Quest> availableQuests = new List<Quest>();
    public List<Quest> questsInProgress = new List<Quest>();

    private void Start()
    {
        base.Start();
    }

    public bool HasAvailableQuests()
    {
        foreach (var quest in availableQuests)
        {
            if (quest.CanAccept())
                return true;
        }
        return false;
    }

    public bool HasCompletableQuests()
    {
        foreach (var quest in questsInProgress)
        {
            if (quest.state == QuestState.Completed)
                return true;
        }
        return false;
    }

    /// <summary>
    /// 【修复】返回类型改为 DialogueTree
    /// </summary>
    public DialogueTree GetAppropriateDialogue()
    {
        // 优先显示可完成的任务对话
        if (HasCompletableQuests())
        {
            Quest completableQuest = questsInProgress.Find(q => q.state == QuestState.Completed);
            if (completableQuest != null && completableQuest.completeDialogue != null)
            {
                return completableQuest.completeDialogue;
            }
        }

        // 其次显示可接受的任务对话
        if (HasAvailableQuests())
        {
            Quest availableQuest = availableQuests.Find(q => q.CanAccept());
            if (availableQuest != null && availableQuest.acceptDialogue != null)
            {
                return availableQuest.acceptDialogue;
            }
        }

        // 默认对话
        return dialogueTree;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // 触发NPC对话事件
            if (GameEventManager.Instance != null)
            {
                GameEventManager.Instance.TriggerNPCTalked(npcID);
            }

            // 设置合适的对话树
            var appropriateDialogue = GetAppropriateDialogue();
            SetDialogueTree(appropriateDialogue);

            SetDialogue();
        }
    }
}