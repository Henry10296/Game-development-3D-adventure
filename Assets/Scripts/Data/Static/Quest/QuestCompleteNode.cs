using DialogueSystem;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
    /// 任务完成对话节点
    /// </summary>
   [CreateAssetMenu(fileName = "QuestCompleteNode", menuName = "DialogueSystem/QuestCompleteNode")]
public class QuestCompleteNode : SingleNode
{
    [Header("任务相关")]
    public Quest quest;
    
    [Header("对话内容")]
    [TextArea] public string completedDialogue = "太棒了！你完成了任务！";
    [TextArea] public string notCompletedDialogue = "你还没有完成任务目标";
    public Sprite speakerAvatar;
    public string speakerName;
    
    private bool questTurnedIn = false;

    public override Node LogicUpdate()
    {
        if (!Keyboard.current.eKey.wasPressedThisFrame)
            return this;

        state = E_NodeState.Success;

        if (questTurnedIn && children.Count > 0)
        {
            childNode = children[0];
            childNode.state = E_NodeState.Running;
            return childNode;
        }

        return null;
    }

    protected override void OnStart()
    {
        questTurnedIn = false;
        DialogueManager dialogueManager = GameObject.Find("DialogueManager").GetComponent<DialogueManager>();
        
        // 【修改】使用 QuestManager 检查状态
        QuestState questState = QuestManager.Instance.GetQuestState(quest);
        
        if (quest != null && questState == QuestState.Completed)
        {
            // 任务已完成，交付任务
            QuestManager.Instance?.TurnInQuest(quest);
            dialogueManager.UpdateDialogueInfo(completedDialogue, speakerName, speakerAvatar);
            questTurnedIn = true;
            
            Debug.Log($"✓ 任务已交付: {quest.questName}");
        }
        else
        {
            // 任务未完成
            string message = notCompletedDialogue;
            
            // 【额外】显示当前进度
            var instance = QuestManager.Instance.GetQuestInstance(quest);
            if (instance != null && questState == QuestState.InProgress)
            {
                message += "\n\nCurrent Progress:";
                foreach (var progress in instance.objectiveProgress)
                {
                    message += $"\n- {progress.objectiveID}: {progress.currentAmount}/{progress.requiredAmount}";
                }
            }
            
            dialogueManager.UpdateDialogueInfo(message, speakerName, speakerAvatar);
        }
    }

    protected override void OnStop()
    {
        if (!childNode)
        {
            DialogueManager dialogueManager = GameObject.Find("DialogueManager").GetComponent<DialogueManager>();
            dialogueManager.EndDialogue();
        }
    }
}