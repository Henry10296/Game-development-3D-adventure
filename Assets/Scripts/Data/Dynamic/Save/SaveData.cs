using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SaveData
{
    public int version = 1;
    public PlayerSaveData player = new PlayerSaveData();
    public SceneSaveData scene = new SceneSaveData();
    public InventorySaveData inventory = new InventorySaveData();
    public QuestSaveData quests = new QuestSaveData();
    public SkillSaveData skills = new SkillSaveData();
    public CraftingSaveData crafting = new CraftingSaveData();
    public WorldSaveData world = new WorldSaveData();
}

[Serializable]
public class PlayerSaveData
{
    public int level;
    public float maxHealth;
    public float currentHealth;
    public float attack;
    public float defense;
    public float moveSpeed;
    public float pneuma;
    public float maxPneuma;
}

[Serializable]
public class SceneSaveData
{
    public string sceneName;
    public Vector3 position;
    public Quaternion rotation;
}

[Serializable]
public class InventorySaveData
{
    public List<InventorySlotSave> slots = new List<InventorySlotSave>();
}

[Serializable]
public class InventorySlotSave
{
    public string itemID;
    public int quantity;
}

[Serializable]
public class QuestSaveData
{
    public List<QuestInstanceSave> active = new List<QuestInstanceSave>();
    public List<string> completed = new List<string>();
}

[Serializable]
public class QuestInstanceSave
{
    public string questID;
    public List<ObjectiveProgressSave> objectives = new List<ObjectiveProgressSave>();
}

[Serializable]
public class ObjectiveProgressSave
{
    public string objectiveID;
    public int currentAmount;
}

[Serializable]
public class SkillSaveData
{
    public List<string> learned = new List<string>();
    public int currentIndex;
}

[Serializable]
public class CraftingSaveData
{
    public List<string> unlockedRecipes = new List<string>();
}

[Serializable]
public class WorldSaveData
{
    public List<WorldFlagSave> flags = new List<WorldFlagSave>();
}

[Serializable]
public class WorldFlagSave
{
    public string id;
    public bool value;
}
