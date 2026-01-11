using System.Collections.Generic;
using DialogueSystem;
using UnityEngine;

/// <summary>
/// 任务接受对话节点
/// </summary>
[CreateAssetMenu(fileName = "QuestAcceptNode", menuName = "DialogueSystem/QuestAcceptNode")]
public class QuestAcceptNode : SingleNode
{
    [Header("任务相关")] public Quest quest;

    [Header("对话内容")] [TextArea] public string dialogueContent;
    public Sprite speakerAvatar;
    public string speakerName;

    [Header("选项")] public string acceptText = "接受任务";
    public string declineText = "拒绝";

    private bool hasChoosen = false;
    private bool accepted = false;

    public override Node LogicUpdate()
    {
        if (!hasChoosen) return this;

        // 玩家已经做出选择 → 本节点结束
        state = E_NodeState.Success;

        if (accepted && children.Count > 0)
        {
            childNode = children[0];
            childNode.state = E_NodeState.Running;
            return childNode;
        }

        // 拒绝 or 没有子节点 → 结束对话
        return null;
    }

    protected override void OnStart()
    {
        hasChoosen = false;
        accepted = false;

        DialogueManager dialogueManager = GameObject.Find("DialogueManager").GetComponent<DialogueManager>();

        // 【修改】检查 QuestManager 中的状态
        QuestState questState = QuestManager.Instance.GetQuestState(quest);

        if (quest != null && questState == QuestState.NotStarted)
        {
            // 进一步检查是否可以接受
            QuestInstance tempInstance = new QuestInstance(quest);
            if (tempInstance.CanAccept())
            {
                dialogueManager.UpdateDialogueInfo(dialogueContent, speakerName, speakerAvatar);

                List<string> options = new List<string> { acceptText, declineText };
                dialogueManager.GenerateQuestOptions(options, this);
                return;
            }
        }

        // 如果任务已经在进行中/已完成，并且有后续节点，直接透传到子节点
        if (quest != null && questState != QuestState.NotStarted && children.Count > 0)
        {
            // 标记为已选择 + 已接受，让 LogicUpdate 立刻切到子节点
            hasChoosen = true;
            accepted = true;
            return;
        }

        // 其他情况：不能接受任务，给出提示后结束对话
        string message = quest == null ? "任务数据丢失" :
            questState != QuestState.NotStarted ? "你已经接受过这个任务了" :
            "你还不能接受这个任务";
        dialogueManager.UpdateDialogueInfo(message, speakerName, speakerAvatar);
        hasChoosen = true;
    }

    protected override void OnStop()
    {
        DialogueManager dialogueManager = GameObject.Find("DialogueManager").GetComponent<DialogueManager>();
        dialogueManager.QuestChoiceStop(this);

        if (!childNode)
        {
            dialogueManager.EndDialogue();
        }
    }

    public void OnAcceptQuest()
    {
        if (quest != null && QuestManager.Instance != null)
        {
            if (QuestManager.Instance.AcceptQuest(quest))
            {
                accepted = true;
                Debug.Log($"✓ 玩家接受了任务: {quest.questName}");
            }
        }

        hasChoosen = true;
    }

    public void OnDeclineQuest()
    {
        accepted = false;
        hasChoosen = true;
        Debug.Log("玩家拒绝了任务");
    }
}