using System.Collections.Generic;
using UnityEngine;

public class ItemCollectUIController : MonoBehaviour
{
    [Header("Layout Settings")]
    [Tooltip("用来放所有条目的 Content 容器（一般是 ItemListContent）")]
    public Transform contentRoot;

    [Tooltip("ItemCollectEntry 的预制体")]
    public GameObject entryPrefab;

    [Tooltip("最多显示多少条，超过会删除最旧的一条")]
    public int maxEntries = 5;

    // 内部使用：记录每种物品条目
    private Dictionary<string, ItemEntryData> _entries = new Dictionary<string, ItemEntryData>();

    private class ItemEntryData
    {
        public ItemCollectEntryUI ui;  // UI 组件
        public int totalCount;         // 当前数量
    }

    /// <summary>
    /// 对外暴露接口：调用此函数即可在右上角显示“捡到物品”的提示”
    /// </summary>
    public void OnItemCollected(string itemId, Sprite icon, string displayName, int amount)
    {
        if (amount <= 0) return;

        // 1. 如果已有该物品条目，更新数量即可
        if (_entries.TryGetValue(itemId, out var data))
        {
            data.totalCount += amount;
            data.ui.AddAmount(amount, data.totalCount);

            // 移到最下面（最新）
            data.ui.transform.SetAsLastSibling();
            return;
        }

        // 2. 如果是新物品：创建新条目
        if (entryPrefab == null || contentRoot == null)
        {
            Debug.LogWarning("[ItemCollectUI] Prefab 或 ContentRoot 未设置");
            return;
        }

        GameObject go = Instantiate(entryPrefab, contentRoot);
        ItemCollectEntryUI ui = go.GetComponent<ItemCollectEntryUI>();

        if (ui == null)
        {
            Debug.LogError("[ItemCollectUI] Prefab 缺少 ItemCollectEntryUI 脚本！");
            Destroy(go);
            return;
        }

        // 初始化条目
        ui.Setup(itemId, icon, displayName, amount);

        // 记录数据
        _entries[itemId] = new ItemEntryData
        {
            ui = ui,
            totalCount = amount
        };

        // 新条目默认在最下面（最新）
        ui.transform.SetAsLastSibling();

        // 若超过最大数量，删除最旧的（最上面的那个）
        if (contentRoot.childCount > maxEntries)
        {
            Transform oldest = contentRoot.GetChild(0);
            var oldestUI = oldest.GetComponent<ItemCollectEntryUI>();

            if (oldestUI != null)
                _entries.Remove(oldestUI.itemId);

            Destroy(oldest.gameObject);
        }
    }
}
