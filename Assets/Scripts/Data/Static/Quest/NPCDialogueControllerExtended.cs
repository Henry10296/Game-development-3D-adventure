using System.Collections.Generic;
using UnityEngine;
using UnityTemplateProjects.Logic.EventManager;

public class NPCDialogueControllerExtended : NPCDialogueController
{
    [Header("NPC信息")]
    public string npcID;

    [Header("任务相关")]
    public List<Quest> relatedQuests = new();

    [Header("动画配置")]
    // 1. 在这里把NPC身上的 Animator 组件拖进去
    public Animator npcAnimator;
    // 2. 动画机里的 Bool 参数名，默认叫 "IsTalking"
    public string talkingParamName = "IsTalking";

    // 内部状态标记
    private bool isPlayerInRange = false;

    private void Start()
    {
        base.Start();

        // 自动获取 Animator (如果忘记拖拽的话)
        if (npcAnimator == null)
        {
            npcAnimator = GetComponent<Animator>();
        }
    }

    // 【新增】监听玩家输入
    private void Update()
    {
        // 如果玩家在范围内，并且按下了 Enter (Return) 键
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.Return))
        {
            // 切换到说话动画
            SetAnimationState(true);
        }
    }

    // 【新增】辅助方法：设置动画状态
    private void SetAnimationState(bool isTalking)
    {
        if (npcAnimator != null)
        {
            npcAnimator.SetBool(talkingParamName, isTalking);
        }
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
        // ... (保留你原有的逻辑，未改动) ...
        Debug.Log($"=== {npcID} 开始选择对话树 ===");

        foreach (var quest in relatedQuests)
        {
            var state = QuestManager.Instance.GetQuestState(quest);
            if (state == QuestState.Completed && quest.completeDialogue != null)
            {
                return quest.completeDialogue;
            }
        }

        foreach (var quest in relatedQuests)
        {
            var state = QuestManager.Instance.GetQuestState(quest);
            if (state == QuestState.NotStarted && quest.acceptDialogue != null)
            {
                var tempInstance = new QuestInstance(quest);
                if (tempInstance.CanAccept())
                {
                    return quest.acceptDialogue;
                }
            }
        }

        foreach (var quest in relatedQuests)
        {
            var state = QuestManager.Instance.GetQuestState(quest);
            if (state == QuestState.InProgress)
            {
                break;
            }
        }

        return dialogueTree;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // 【新增】标记玩家进入范围
            isPlayerInRange = true;

            if (GameEventManager.Instance != null)
            {
                GameEventManager.Instance.TriggerNPCTalked(npcID);
            }

            // 【关键】动态获取正确的对话树
            var appropriateTree = GetAppropriateDialogue();

            // 手动赋值给父类的变量
            this.dialogueTree = appropriateTree;

            SetDialogue();

            // 注意：进入范围时不立即播放动画，等待 Update 里按下 Enter 键
        }
    }

    // 【新增】处理玩家离开范围的逻辑
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // 1. 标记玩家离开
            isPlayerInRange = false;

            // 2. 切换回 Idle 动画
            SetAnimationState(false);

            // 3. (可选) 如果你的父类 NPCDialogueController 有处理关闭UI的逻辑，这里可能需要调用
            // 例如: base.CloseDialogue(); 
            // 如果父类没有提供关闭方法，Unity 通常是靠 UI 距离检测脚本关闭的，这里只管动画即可。
        }
    }
}