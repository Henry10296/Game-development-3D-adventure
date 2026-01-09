using System;
using UnityEngine;

namespace UnityTemplateProjects.Logic.EventManager
{
    public class GameEventManager : MonoBehaviour
    {
        public static GameEventManager Instance { get; private set; }

        public Action<Item> OnItemUsed;
        public Action<string> OnNPCTalked; // NPC ID
        public Action<string> OnEnemyKilled; // Enemy ID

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

        public void TriggerItemUsed(Item item)
        {
            OnItemUsed?.Invoke(item);
            
            // 更新任务进度（如果有使用道具类型的任务）
            if (QuestManager.Instance != null)
            {
                foreach (var questInstance in QuestManager.Instance.activeQuests)
                {
                    foreach (var objective in questInstance.questTemplate.objectives)
                    {
                        if (objective.type == ObjectiveType.UseItem && 
                            objective.targetItem == item)
                        {
                            QuestManager.Instance.UpdateObjective(
                                questInstance.questTemplate.questID, 
                                objective.objectiveID
                            );
                        }
                    }
                }
            }
        }

        public void TriggerNPCTalked(string npcID)
        {
            OnNPCTalked?.Invoke(npcID);
            
            Debug.Log($"GameEventManager: NPC对话触发 - {npcID}");
            
            // 【关键修改】使用 QuestInstance 而不是 Quest
            if (QuestManager.Instance != null)
            {
                foreach (var questInstance in QuestManager.Instance.activeQuests)
                {
                    foreach (var objective in questInstance.questTemplate.objectives)
                    {
                        if (objective.type == ObjectiveType.TalkToNPC && 
                            objective.targetNPCID == npcID)
                        {
                            Debug.Log($"  → 匹配到任务: {questInstance.questTemplate.questName}");
                            QuestManager.Instance.UpdateObjective(
                                questInstance.questTemplate.questID, 
                                objective.objectiveID
                            );
                        }
                    }
                }
            }
        }

        public void TriggerEnemyKilled(string enemyID)
        {
            OnEnemyKilled?.Invoke(enemyID);
            
            Debug.Log($"GameEventManager: 敌人击杀触发 - {enemyID}");
            
            // 【关键修改】使用 QuestInstance 而不是 Quest
            if (QuestManager.Instance != null)
            {
                foreach (var questInstance in QuestManager.Instance.activeQuests)
                {
                    foreach (var objective in questInstance.questTemplate.objectives)
                    {
                        if (objective.type == ObjectiveType.KillEnemy && 
                            objective.targetEnemyID == enemyID)
                        {
                            Debug.Log($"  → 匹配到任务: {questInstance.questTemplate.questName}");
                            QuestManager.Instance.UpdateObjective(
                                questInstance.questTemplate.questID, 
                                objective.objectiveID
                            );
                        }
                    }
                }
            }
        }
    }
}