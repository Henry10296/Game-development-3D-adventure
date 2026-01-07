using UnityEngine;
using UnityTemplateProjects.Logic.EventManager;

/// <summary>
/// 消耗品道具
/// </summary>
[CreateAssetMenu(fileName = "New Consumable", menuName = "Game Systems/Items/Consumable")]
public class ConsumableItem : Item
{
    public int healthRestore;
    public int manaRestore;
    public float buffDuration;

    public override void Use(GameObject user)
    {
        // 这里可以添加恢复生命值、法力值等逻辑
        Debug.Log($"{itemName} 恢复了 {healthRestore} 生命值");
            
        // 触发效果事件
        GameEventManager.Instance?.TriggerItemUsed(this);
    }
}