using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ItemCollectUIController : MonoBehaviour
{
    [Header("Layout")]
    public RectTransform contentRoot;   // 物品内容列表（物品内容列表）
    public GameObject entryPrefab;      // ItemCollectEntry 预制体

    [Tooltip("每条条目的高度。如果 <= 0，则自动使用 Prefab 的高度")]
    public float entryHeight = 50f;

    [Tooltip("条目之间的垂直间距")]
    public float spacing = 5f;

    [Tooltip("最多显示多少条，超过会删掉最旧的一条")]
    public int maxEntries = 5;

    [Header("Lifetime")]
    [Tooltip("条目显示多久后开始消失（秒）")]
    public float entryLifeTime = 5f;

    [Tooltip("条目渐隐消失所需时间（秒）")]
    public float fadeDuration = 0.5f;

    // itemId -> 条目数据
    private readonly Dictionary<string, ItemEntryData> _entries = new();

    private class ItemEntryData
    {
        public ItemCollectEntryUI ui;
        public int totalCount;
    }

    private float _cachedEntryHeight = -1f;
    /// <summary>
    /// 对外接口：收集到某个物品
    /// </summary>
    public void OnItemCollected(string itemId, Sprite icon, string displayName, int amount)
    {
        if (amount <= 0 || contentRoot == null || entryPrefab == null)
            return;

        EnsureEntryHeight();

        // 已有该物品：更新数量 + 刷新显示时间 + 挪到最底部
        if (_entries.TryGetValue(itemId, out var data))
        {
            data.totalCount += amount;
            data.ui.AddAmount(amount, data.totalCount);
            data.ui.RefreshLifetime();
            data.ui.transform.SetAsLastSibling();
            Relayout();
            return;
        }

        // 新物品：创建新条目
        var go = Instantiate(entryPrefab, contentRoot);
        var ui = go.GetComponent<ItemCollectEntryUI>();
        if (ui == null)
        {
            Debug.LogError("[ItemCollectUI] Prefab 上缺少 ItemCollectEntryUI 组件！");
            Destroy(go);
            return;
        }

        ui.Setup(itemId, icon, displayName, amount,
                 this, entryLifeTime, fadeDuration);

        _entries[itemId] = new ItemEntryData
        {
            ui = ui,
            totalCount = amount
        };

        go.transform.SetAsLastSibling();

        // 条目超过上限：立刻删除最旧的一条（最上面的）
        // ⚠ 先把它从 contentRoot 里移走，再 Destroy，避免被 Relayout 算进去
        if (contentRoot.childCount > maxEntries)
        {
            Transform oldest = contentRoot.GetChild(0);
            var oldestUI = oldest.GetComponent<ItemCollectEntryUI>();
            if (oldestUI != null)
            {
                _entries.Remove(oldestUI.itemId);
                oldestUI.owner = null; // 防止它再回调
            }

            // 先从父物体移除，这样 contentRoot 只剩下你真正要排的条目
            oldest.SetParent(null, false);
            Destroy(oldest.gameObject);
        }

        Relayout();


        Relayout();
    }

    /// <summary>
    /// 被条目调用：时间到 & 渐隐完毕
    /// </summary>
    public void NotifyEntryExpired(ItemCollectEntryUI ui)
    {
        if (ui == null) return;

        if (_entries.Remove(ui.itemId))
        {
            // 先从 contentRoot 拆出来，再销毁
            var t = ui.transform;
            if (t != null && t.parent == contentRoot)
            {
                t.SetParent(null, false);
            }

            Destroy(ui.gameObject);
            Relayout();
        }
    }


    /// <summary>
    /// 自动从 prefab 读一次高度，避免 inspector 没填导致为 0
    /// </summary>
    private void EnsureEntryHeight()
    {
        if (_cachedEntryHeight > 0f)
            return;

        float h = entryHeight;

        if ((entryHeight <= 0f || entryHeight < 1f) && entryPrefab != null)
        {
            var rt = entryPrefab.GetComponent<RectTransform>();
            if (rt != null)
            {
                h = rt.sizeDelta.y;
            }
        }

        if (h <= 0f)
            h = 50f; // 兜底

        _cachedEntryHeight = h;
        entryHeight = h;
    }

    /// <summary>
    /// 按当前子物体顺序从上到下排列（避免重叠）
    /// </summary>
    private void Relayout()
    {
        EnsureEntryHeight();

        int index = 0;
        foreach (Transform child in contentRoot)
        {
            if (child == null) continue;

            if (child is RectTransform rt)
            {
                // 固定锚点：左上角
                rt.anchorMin = new Vector2(0f, 1f);
                rt.anchorMax = new Vector2(0f, 1f);
                rt.pivot     = new Vector2(0f, 1f);

                float y = -index * (entryHeight + spacing); // 往下是负数
                rt.anchoredPosition = new Vector2(0f, y);
                rt.sizeDelta = new Vector2(rt.sizeDelta.x, entryHeight);

                index++;
            }
        }
    }
}
