using DialogueSystem;
using UnityEngine;

/// <summary>
    /// 任务完成对话节点
    /// </summary>
    [CreateAssetMenu(fileName = "QuestCompleteNode", menuName = "DialogueSystem/QuestCompleteNode")]
    public class QuestCompleteNode : SingleNode
    {
        [Header("任务相关")]
        public Quest quest; // 要完成的任务
        
        [Header("对话内容")]
        [TextArea] public string completedDialogue = "太棒了！你完成了任务！";
        [TextArea] public string notCompletedDialogue = "你还没有完成任务目标";
        public Sprite speakerAvatar;
        public string speakerName;
        
        private bool questTurnedIn = false;

        public override Node LogicUpdate()
        {
            if (UnityEngine.InputSystem.Keyboard.current.eKey.wasPressedThisFrame)
            {
                state = E_NodeState.Waiting;
                
                if (questTurnedIn && children.Count > 0)
                {
                    childNode = children[0];
                    childNode.state = E_NodeState.Running;
                    return childNode;
                }
            }
            return this;
        }

        protected override void OnStart()
        {
            questTurnedIn = false;
            DialogueManager dialogueManager = GameObject.Find("DialogueManager").GetComponent<DialogueManager>();
            
            if (quest != null && quest.state == QuestState.Completed)
            {
                // 任务已完成，交付任务
                QuestManager.Instance?.TurnInQuest(quest);
                dialogueManager.UpdateDialogueInfo(completedDialogue, speakerName, speakerAvatar);
                questTurnedIn = true;
            }
            else
            {
                // 任务未完成
                dialogueManager.UpdateDialogueInfo(notCompletedDialogue, speakerName, speakerAvatar);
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