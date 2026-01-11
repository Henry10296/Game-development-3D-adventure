using DialogueSystem;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "QuestCheckNode", menuName = "DialogueSystem/QuestCheckNode")]
public class QuestCheckNode : CompositeNode
{
    [Header("任务检查")]
    public Quest quest;
    
    [Header("对话内容")]
    [TextArea] public string inProgressDialogue = "继续努力完成任务吧！";
    [TextArea] public string completedDialogue = "你完成了！";
    [TextArea] public string notStartedDialogue = "你还没有接受这个任务";
    
    public Sprite speakerAvatar;
    public string speakerName;
    
    // children[0] = 任务进行中的分支
    // children[1] = 任务完成的分支
    // children[2] = 任务未开始的分支

    public override Node LogicUpdate()
    {
        if (!Keyboard.current.eKey.wasPressedThisFrame)
            return this;

        state = E_NodeState.Success;

        if (quest == null || children.Count == 0)
            return null;

        QuestState questState = QuestManager.Instance.GetQuestState(quest);

        if (questState == QuestState.Completed && children.Count > 1)
            return SetChild(children[1]);

        if (questState == QuestState.InProgress && children.Count > 0)
            return SetChild(children[0]);

        if (questState == QuestState.NotStarted && children.Count > 2)
            return SetChild(children[2]);

        return null;
    }

    private Node SetChild(Node node)
    {
        var childNode = node;
        childNode.state = E_NodeState.Running;
        return childNode;
    }

    protected override void OnStart()
    {
        DialogueManager dialogueManager = GameObject.Find("DialogueManager").GetComponent<DialogueManager>();

        string dialogue = notStartedDialogue;

        if (quest == null)
        {
            Debug.LogError($"【错误】QuestCheckNode ({this.name}) 没有绑定 Quest 数据！");
            dialogue = "（错误：NPC忘了他在查哪个任务）";
        }
        else
        {
            // 【关键修改】使用 QuestManager 获取状态
            QuestState questState = QuestManager.Instance.GetQuestState(quest);
            Debug.Log($"QuestCheckNode 检查: {quest.questName} -> 状态: {questState}");
            
            switch (questState)
            {
                case QuestState.InProgress:
                    dialogue = inProgressDialogue;
                    
                    // 【额外】显示进度信息
                    var instance = QuestManager.Instance.GetQuestInstance(quest);
                    if (instance != null)
                    {
                        foreach (var progress in instance.objectiveProgress)
                        {
                            dialogue += $"\n- {progress.objectiveID}: {progress.currentAmount}/{progress.requiredAmount}";
                        }
                    }
                    break;
                case QuestState.Completed:
                    dialogue = completedDialogue;
                    break;
                case QuestState.NotStarted:
                    dialogue = notStartedDialogue;
                    break;
            }
        }

        dialogueManager.UpdateDialogueInfo(dialogue, speakerName, speakerAvatar);
    }

    protected override void OnStop()
    {
        if (children.Count <= 0)
        {
            DialogueManager dialogueManager = GameObject.Find("DialogueManager").GetComponent<DialogueManager>();
            dialogueManager.EndDialogue();
        }
    }
}