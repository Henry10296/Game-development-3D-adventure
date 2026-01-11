using UnityEngine;

/// <summary>
/// 任务道具
/// </summary>
[CreateAssetMenu(fileName = "New Quest Item", menuName = "Game Systems/Items/Quest Item")]
public class QuestItem : Item
{
    public Quest relatedQuest;

    public override void Use(GameObject user)
    {
        Debug.Log($"这是任务道具: {itemName}，不能直接使用");
    }
}