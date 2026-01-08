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
        }

        public void TriggerNPCTalked(string npcID)
        {
            OnNPCTalked?.Invoke(npcID);
            
            // 更新任务进度
            foreach (var quest in QuestManager.Instance.activeQuests)
            {
                foreach (var objective in quest.objectives)
                {
                    if (objective.type == ObjectiveType.TalkToNPC && 
                        objective.targetNPCID == npcID)
                    {
                        QuestManager.Instance.UpdateObjective(quest.questID, objective.objectiveID);
                    }
                }
            }
        }

        public void TriggerEnemyKilled(string enemyID)
        {
            OnEnemyKilled?.Invoke(enemyID);
            
            // 更新任务进度
            foreach (var quest in QuestManager.Instance.activeQuests)
            {
                foreach (var objective in quest.objectives)
                {
                    if (objective.type == ObjectiveType.KillEnemy && 
                        objective.targetEnemyID == enemyID)
                    {
                        QuestManager.Instance.UpdateObjective(quest.questID, objective.objectiveID);
                    }
                }
            }
        }
    }
}