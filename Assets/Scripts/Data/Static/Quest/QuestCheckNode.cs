   using DialogueSystem;
   using UnityEngine;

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
            if (UnityEngine.InputSystem.Keyboard.current.eKey.wasPressedThisFrame)
            {
                state = E_NodeState.Waiting;
                
                if (quest != null && children.Count > 0)
                {
                    Node nextNode = null;
                    
                    if (quest.state == QuestState.Completed && children.Count > 1)
                    {
                        nextNode = children[1]; // 完成分支
                    }
                    else if (quest.state == QuestState.InProgress && children.Count > 0)
                    {
                        nextNode = children[0]; // 进行中分支
                    }
                    else if (quest.state == QuestState.NotStarted && children.Count > 2)
                    {
                        nextNode = children[2]; // 未开始分支
                    }
                    
                    if (nextNode != null)
                    {
                        nextNode.state = E_NodeState.Running;
                        return nextNode;
                    }
                }
            }
            return this;
        }

        protected override void OnStart()
        {
            DialogueManager dialogueManager = GameObject.Find("DialogueManager").GetComponent<DialogueManager>();
            
            string dialogue = notStartedDialogue;
            if (quest != null)
            {
                switch (quest.state)
                {
                    case QuestState.InProgress:
                        dialogue = inProgressDialogue;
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