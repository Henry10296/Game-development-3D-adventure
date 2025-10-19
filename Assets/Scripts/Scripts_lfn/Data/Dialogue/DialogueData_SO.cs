using System.Collections.Generic;
using UnityEngine;

namespace GameCore.Data.Dialogue
{
    /// <summary>
    /// 单个对话片段数据
    /// </summary>
    [System.Serializable]
    public class DialogueSegment
    {
        [Header("基础信息")]
        public string speakerName;          // 说话者名字
        public Sprite speakerAvatar;        // 说话者头像
        
        [TextArea(3, 5)]
        public string dialogueText;         // 对话内容
        
        [Header("选项设置")]
        public bool hasChoices;             // 是否有选项
        public List<DialogueChoice> choices = new List<DialogueChoice>();
        
        [Header("事件")]
        public string triggerEventID;       // 触发的事件ID
    }
    
    /// <summary>
    /// 对话选项
    /// </summary>
    [System.Serializable]
    public class DialogueChoice
    {
        public string choiceText;           // 选项文本
        public string nextDialogueID;       // 跳转到的对话ID
        public string requirementID;        // 前置条件ID
        public string consequenceEventID;   // 选择后触发的事件ID
    }
    
    /// <summary>
    /// 对话数据ScriptableObject
    /// </summary>
    [CreateAssetMenu(fileName = "DialogueData", menuName = "GameData/Dialogue/DialogueData")]
    public class DialogueData_SO : ScriptableObject
    {
        [Header("对话基础信息")]
        public string dialogueID;           // 对话唯一标识
        public string dialogueName;         // 对话名称（编辑器用）
        
        [Header("对话内容")]
        public List<DialogueSegment> segments = new List<DialogueSegment>();
        
        [Header("对话设置")]
        public bool isRepeatable = true;    // 是否可重复触发
        public bool autoProgress = false;   // 是否自动播放下一句
        public float autoProgressDelay = 2f; // 自动播放延迟
        
        [Header("前置条件")]
        public List<string> requirementIDs = new List<string>(); // 需要满足的条件ID
        
        [Header("完成奖励")]
        public int expReward;
        public int goldReward;
        public List<string> itemRewardIDs = new List<string>();
    }
    
    /// <summary>
    /// NPC对话配置
    /// </summary>
    [CreateAssetMenu(fileName = "NPCDialogueConfig", menuName = "GameData/Dialogue/NPCConfig")]
    public class NPCDialogueConfig_SO : ScriptableObject
    {
        [Header("NPC信息")]
        public string npcID;
        public string npcName;
        public Sprite npcDefaultAvatar;
        
        [Header("对话列表")]
        public List<DialogueData_SO> availableDialogues = new List<DialogueData_SO>();
        
        [Header("默认对话")]
        public DialogueData_SO defaultDialogue; // 没有满足条件的对话时播放
    }
}