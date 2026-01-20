using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SaveSystem
{
    private const string CheckpointFileName = "checkpoint.json";

    private static string CheckpointPath =>
        Path.Combine(Application.persistentDataPath, CheckpointFileName);

    public static bool HasCheckpoint()
    {
        return File.Exists(CheckpointPath);
    }

    public static void SaveCheckpoint(Vector3 respawnPosition, Quaternion respawnRotation, string sceneName)
    {
        var data = BuildSaveData(respawnPosition, respawnRotation, sceneName);
        var json = JsonUtility.ToJson(data, true);
        File.WriteAllText(CheckpointPath, json);
        Debug.Log($"Checkpoint saved: {CheckpointPath}");
    }

    public static SaveData ReadCheckpoint()
    {
        if (!File.Exists(CheckpointPath))
        {
            Debug.LogWarning("Checkpoint file not found.");
            return null;
        }

        var json = File.ReadAllText(CheckpointPath);
        return JsonUtility.FromJson<SaveData>(json);
    }

    public static void ApplyCheckpoint(SaveData data)
    {
        if (data == null)
        {
            Debug.LogWarning("Checkpoint data is null.");
            return;
        }

        RestorePlayer(data);
        RestoreInventory(data);
        RestoreQuests(data);
        RestoreSkills(data);
        RestoreCrafting(data);
        RestoreWorldFlags(data);
    }

    private static SaveData BuildSaveData(Vector3 respawnPosition, Quaternion respawnRotation, string sceneName)
    {
        var data = new SaveData();

        if (PlayerManager.Instance != null)
        {
            var stat = PlayerManager.Instance.RuntimeStat;
            data.player.level = stat.level;
            data.player.maxHealth = stat.maxHealth;
            data.player.currentHealth = stat.currentHealth;
            data.player.attack = stat.attack;
            data.player.defense = stat.defense;
            data.player.moveSpeed = stat.moveSpeed;
            data.player.pneuma = stat.pneuma;
            data.player.maxPneuma = stat.maxPneuma;
        }

        data.scene.sceneName = sceneName;
        data.scene.position = respawnPosition;
        data.scene.rotation = respawnRotation;

        if (InventoryManager.Instance != null)
        {
            data.inventory.slots.Clear();
            foreach (var slot in InventoryManager.Instance.inventory)
            {
                var slotSave = new InventorySlotSave();
                if (slot != null && !slot.IsEmpty && slot.item != null)
                {
                    slotSave.itemID = slot.item.itemID;
                    slotSave.quantity = slot.quantity;
                }
                else
                {
                    slotSave.itemID = string.Empty;
                    slotSave.quantity = 0;
                }
                data.inventory.slots.Add(slotSave);
            }
        }

        if (QuestManager.Instance != null)
        {
            data.quests.active.Clear();
            foreach (var q in QuestManager.Instance.activeQuests)
            {
                var qsave = new QuestInstanceSave();
                qsave.questID = q.questTemplate.questID;
                qsave.objectives.Clear();
                foreach (var p in q.objectiveProgress)
                {
                    qsave.objectives.Add(new ObjectiveProgressSave
                    {
                        objectiveID = p.objectiveID,
                        currentAmount = p.currentAmount
                    });
                }
                data.quests.active.Add(qsave);
            }

            data.quests.completed.Clear();
            foreach (var q in QuestManager.Instance.completedQuests)
            {
                data.quests.completed.Add(q.questTemplate.questID);
            }
        }

        var skillMgr = Object.FindObjectOfType<SkillManager>();
        if (skillMgr != null)
        {
            data.skills.learned.Clear();
            foreach (var s in skillMgr.SkillDataList)
            {
                if (s != null)
                    data.skills.learned.Add(s.skillName.ToString());
            }
            data.skills.currentIndex = 0;
        }

        var craftMgr = CraftingManager.Instance;
        if (craftMgr != null)
        {
            data.crafting.unlockedRecipes.Clear();
            foreach (var r in craftMgr.allRecipes)
            {
                if (r != null && r.isUnlocked)
                    data.crafting.unlockedRecipes.Add(r.recipeID);
            }
        }

        data.world.flags.Clear();
        var flags = Object.FindObjectsOfType<WorldFlag>(true);
        foreach (var flag in flags)
        {
            if (flag != null && !string.IsNullOrEmpty(flag.id))
            {
                data.world.flags.Add(new WorldFlagSave
                {
                    id = flag.id,
                    value = flag.value
                });
            }
        }

        return data;
    }

    private static void RestorePlayer(SaveData data)
    {
        if (PlayerManager.Instance == null)
            return;

        var stat = PlayerManager.Instance.RuntimeStat;
        stat.level = data.player.level;
        float fallbackMaxHealth = stat.maxHealth > 0f ? stat.maxHealth : 1f;
        stat.maxHealth = data.player.maxHealth > 0f ? data.player.maxHealth : fallbackMaxHealth;
        var targetHealth = data.player.currentHealth;
        if (targetHealth <= 0f)
            targetHealth = stat.maxHealth > 0f ? stat.maxHealth : 1f;
        stat.currentHealth = Mathf.Clamp(targetHealth, 0f, stat.maxHealth);
        stat.attack = data.player.attack;
        stat.defense = data.player.defense;
        stat.moveSpeed = data.player.moveSpeed;
        stat.pneuma = data.player.pneuma;
        stat.maxPneuma = data.player.maxPneuma;

        var player = PlayerManager.Instance;
        var t = player.transform;
        var respawnRotation = Quaternion.identity;
        var cc = player.GetComponent<CharacterController>();
        if (cc != null)
            cc.enabled = false;

        var rb = player.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = data.scene.position;
            rb.rotation = respawnRotation;
        }
        else
        {
            t.position = data.scene.position;
            t.rotation = respawnRotation;
        }

        if (cc != null)
            cc.enabled = true;

        var deadHandler = player.GetComponent<PlayerDeadHandler>();
        if (deadHandler != null)
            deadHandler.ResetDeathState();
        else
            player.SetDead(false);

        PlayerManager.Instance.NotifyHealthChanged(stat.currentHealth, stat.maxHealth, 0f);
    }

    private static void RestoreInventory(SaveData data)
    {
        if (InventoryManager.Instance == null)
            return;

        var slots = InventoryManager.Instance.inventory;
        int count = Mathf.Min(slots.Count, data.inventory.slots.Count);
        for (int i = 0; i < count; i++)
        {
            var slotSave = data.inventory.slots[i];
            if (string.IsNullOrEmpty(slotSave.itemID) || slotSave.quantity <= 0)
            {
                slots[i].Clear();
                continue;
            }

            var item = SaveLookup.FindItem(slotSave.itemID);
            if (item == null)
            {
                slots[i].Clear();
                continue;
            }

            slots[i].item = item;
            slots[i].quantity = slotSave.quantity;
        }

        InventoryManager.Instance.OnInventoryChanged?.Invoke();
    }

    private static void RestoreQuests(SaveData data)
    {
        if (QuestManager.Instance == null)
            return;

        QuestManager.Instance.activeQuests.Clear();
        QuestManager.Instance.completedQuests.Clear();

        foreach (var qsave in data.quests.active)
        {
            var quest = SaveLookup.FindQuest(qsave.questID);
            if (quest == null)
                continue;

            var instance = new QuestInstance(quest);
            instance.state = QuestState.InProgress;
            foreach (var p in qsave.objectives)
            {
                var progress = instance.GetObjectiveProgress(p.objectiveID);
                if (progress != null)
                    progress.currentAmount = p.currentAmount;
            }
            QuestManager.Instance.activeQuests.Add(instance);
        }

        foreach (var qid in data.quests.completed)
        {
            var quest = SaveLookup.FindQuest(qid);
            if (quest == null)
                continue;
            var instance = new QuestInstance(quest);
            instance.state = QuestState.Completed;
            QuestManager.Instance.completedQuests.Add(instance);
        }
    }

    private static void RestoreSkills(SaveData data)
    {
        var skillMgr = Object.FindObjectOfType<SkillManager>();
        if (skillMgr == null)
            return;

        var list = new System.Collections.Generic.List<SkillData>();
        foreach (var id in data.skills.learned)
        {
            var skill = SaveLookup.FindSkill(id);
            if (skill != null)
                list.Add(skill);
        }

        skillMgr.RestoreSkills(list, data.skills.currentIndex);
    }

    private static void RestoreCrafting(SaveData data)
    {
        var craftMgr = CraftingManager.Instance;
        if (craftMgr == null)
            return;

        foreach (var recipe in craftMgr.allRecipes)
        {
            if (recipe == null)
                continue;
            recipe.isUnlocked = data.crafting.unlockedRecipes.Contains(recipe.recipeID);
        }
    }

    private static void RestoreWorldFlags(SaveData data)
    {
        var flags = Object.FindObjectsOfType<WorldFlag>(true);
        foreach (var flag in flags)
        {
            if (flag == null || string.IsNullOrEmpty(flag.id))
                continue;

            for (int i = 0; i < data.world.flags.Count; i++)
            {
                var saved = data.world.flags[i];
                if (saved.id == flag.id)
                {
                    flag.Apply(saved.value);
                    break;
                }
            }
        }
    }
}
