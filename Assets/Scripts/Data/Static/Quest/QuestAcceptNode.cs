using System.Collections.Generic;
using DialogueSystem;
using UnityEngine;

/// <summary>
    /// 任务接受对话节点
    /// </summary>
    [CreateAssetMenu(fileName = "QuestAcceptNode", menuName = "DialogueSystem/QuestAcceptNode")]
    public class QuestAcceptNode : SingleNode
    {
        [Header("任务相关")]
        public Quest quest; // 要接受的任务
        
        [Header("对话内容")]
        [TextArea] public string dialogueContent;
        public Sprite speakerAvatar;
        public string speakerName;
        
        [Header("选项")]
        public string acceptText = "接受任务";
        public string declineText = "拒绝";
        
        private bool hasChoosen = false;
        private bool accepted = false;

        public override Node LogicUpdate()
        {
            if (hasChoosen)
            {
                state = E_NodeState.Waiting;
                
                if (accepted && children.Count > 0)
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
            hasChoosen = false;
            accepted = false;
            
            DialogueManager dialogueManager = GameObject.Find("DialogueManager").GetComponent<DialogueManager>();
            
            // 检查是否可以接受任务
            if (quest != null && quest.CanAccept())
            {
                dialogueManager.UpdateDialogueInfo(dialogueContent, speakerName, speakerAvatar);
                
                // 生成选项按钮
                List<string> options = new List<string> { acceptText, declineText };
                dialogueManager.GenerateQuestOptions(options, this);
            }
            else
            {
                // 如果不能接受，显示提示
                string message = quest == null ? "任务数据丢失" : "你还不能接受这个任务";
                dialogueManager.UpdateDialogueInfo(message, speakerName, speakerAvatar);
                hasChoosen = true;
            }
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

        /// <summary>
        /// 玩家选择了接受任务
        /// </summary>
        public void OnAcceptQuest()
        {
            if (quest != null && QuestManager.Instance != null)
            {
                if (QuestManager.Instance.AcceptQuest(quest))
                {
                    accepted = true;
                    Debug.Log($"接受了任务: {quest.questName}");
                }
            }
            hasChoosen = true;
        }

        /// <summary>
        /// 玩家选择了拒绝任务
        /// </summary>
        public void OnDeclineQuest()
        {
            accepted = false;
            hasChoosen = true;
            Debug.Log("拒绝了任务");
        }
    }