using System;
using System.Collections.Generic;
using UnityEngine;

 public class QuestManager : MonoBehaviour
    {
        public static QuestManager Instance { get; private set; }

        public List<Quest> activeQuests = new List<Quest>();
        public List<Quest> completedQuests = new List<Quest>();

        public Action<Quest> OnQuestAccepted;
        public Action<Quest> OnQuestCompleted;
        public Action<Quest, QuestObjective> OnObjectiveUpdated;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// 接受任务
        /// </summary>
        public bool AcceptQuest(Quest quest)
        {
            if (!quest.CanAccept())
            {
                Debug.LogWarning($"无法接受任务: {quest.questName}");
                return false;
            }

            quest.state = QuestState.InProgress;
            activeQuests.Add(quest);
            OnQuestAccepted?.Invoke(quest);
            
            Debug.Log($"接受了任务: {quest.questName}");
            return true;
        }

        /// <summary>
        /// 更新任务进度
        /// </summary>
        public void UpdateObjective(string questID, string objectiveID, int amount = 1)
        {
            Quest quest = activeQuests.Find(q => q.questID == questID);
            if (quest == null) return;

            QuestObjective objective = quest.objectives.Find(o => o.objectiveID == objectiveID);
            if (objective == null) return;

            objective.UpdateProgress(amount);
            OnObjectiveUpdated?.Invoke(quest, objective);

            Debug.Log($"任务进度: {objective.description} ({objective.currentAmount}/{objective.requiredAmount})");

            // 检查任务是否完成
            if (quest.IsCompleted() && quest.state == QuestState.InProgress)
            {
                quest.state = QuestState.Completed;
                Debug.Log($"任务 {quest.questName} 已完成！可以去交付了");
            }
        }

        /// <summary>
        /// 交付任务（领取奖励）
        /// </summary>
        public void TurnInQuest(Quest quest)
        {
            if (quest.state != QuestState.Completed) return;

            // 移除任务道具
            foreach (var objective in quest.objectives)
            {
                if (objective.type == ObjectiveType.CollectItem && objective.targetItem != null)
                {
                    InventoryManager.Instance.RemoveItem(objective.targetItem, objective.requiredAmount);
                }
            }

            // 给予奖励
            foreach (var reward in quest.itemRewards)
            {
                InventoryManager.Instance.AddItem(reward.item, reward.quantity);
            }

            activeQuests.Remove(quest);
            completedQuests.Add(quest);
            OnQuestCompleted?.Invoke(quest);

            Debug.Log($"完成任务: {quest.questName}，获得奖励！");
        }

        /// <summary>
        /// 当拾取道具时自动更新任务进度
        /// </summary>
        public void OnItemCollected(Item item, int quantity)
        {
            foreach (var quest in activeQuests)
            {
                foreach (var objective in quest.objectives)
                {
                    if (objective.type == ObjectiveType.CollectItem && 
                        objective.targetItem == item)
                    {
                        UpdateObjective(quest.questID, objective.objectiveID, quantity);
                    }
                }
            }
        }
    }