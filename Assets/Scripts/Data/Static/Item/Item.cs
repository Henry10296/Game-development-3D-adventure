


using UnityEngine;
using UnityTemplateProjects.Logic.EventManager;

public enum ItemType
{
    Consumable,      // 消耗品
    QuestItem,       // 任务道具
    Equipment,       // 装备
    Material         // 材料
}

public enum ItemRarity
{
    Common,
    Uncommon,
    Rare,
    Epic,
    Legendary,
    Default
}

/// <summary>
/// 道具基类 - ScriptableObject
/// </summary>
[CreateAssetMenu(fileName = "New Item", menuName = "Game Systems/Item")]
public class Item : ScriptableObject
{
    public string itemID;
    public string itemName;
    [TextArea] public string description;
    public Sprite icon;
    public ItemType itemType;
    public ItemRarity rarity;
    public int maxStackSize = 99;
    public bool isUsable = true;
    public bool isDroppable = true;
    
    /// <summary>
    /// 使用道具的虚方法，子类可重写
    /// </summary>
    public virtual void Use(GameObject user)
    {
        Debug.Log($"使用了道具: {itemName}");
    }
}



