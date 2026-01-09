



using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class InventorySlot
{
    public Item item;
    public int quantity;

    // 构造函数
    public InventorySlot()
    {
        item = null;
        quantity = 0;
    }

    public InventorySlot(Item item, int quantity)
    {
        this.item = item;
        this.quantity = quantity;
    }

    // 判断是否为空
    public bool IsEmpty => item == null || quantity <= 0;

    // 清空数据
    public void Clear()
    {
        item = null;
        quantity = 0;
    }
}

    /// <summary>
    /// 背包管理器 - 单例
    /// </summary>
    public class InventoryManager : MonoBehaviour
    {
        public static InventoryManager Instance { get; private set; }

        [SerializeField] private int inventorySize = 20;
        public List<InventorySlot> inventory = new ();
        public InventoryUI inventoryUI;
        
        public Action<Item, int> OnItemAdded;
        public Action<Item, int> OnItemRemoved;
        public Action OnInventoryChanged;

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

            // --- 初始化数据 ---
            // 如果List是空的，或者长度不对，我们就重新填充它
            if (inventory == null) inventory = new List<InventorySlot>();

            while (inventory.Count < inventorySize)
            {
                inventory.Add(new InventorySlot()); // 填充空的槽位
            }
        }

        private void Update()
        {
            // Tab键或I键打开/关闭背包
            if (Input.GetKeyDown(KeyCode.Tab))
            {
               inventoryUI.
                   ToggleInventory();
            }
            
            // ESC关闭背包
            if (Input.GetKeyDown(KeyCode.Escape) &&  inventoryUI.inventoryPanel.activeSelf)
            {
                inventoryUI.
                CloseInventory();
            }
        }
        /// <summary>
        /// 添加道具到背包
        /// </summary>
        public bool AddItem(Item item, int quantity = 1)
        {
            if (item == null)
            {
                Debug.LogError("Nothing to insert.");
                return false;
            }
            if (QuestManager.Instance != null)
            {
                // 这一步至关重要，没有它，任务永远不知道你捡了东西
                QuestManager.Instance.OnItemCollected(item, quantity); 
            }
            // 1. 先找已存在的同类物品进行堆叠
            for (int i = 0; i < inventory.Count; i++)
            {
                if (!inventory[i].IsEmpty && inventory[i].item == item && inventory[i].quantity < item.maxStackSize)
                {
                    int addAmount = Mathf.Min(quantity, item.maxStackSize - inventory[i].quantity);
                    inventory[i].quantity += addAmount;
                    quantity -= addAmount;
                    if (quantity <= 0) break;
                }
            }

            // 2. 如果还有剩余，找第一个空槽位放入
            if (quantity > 0)
            {
                for (int i = 0; i < inventory.Count; i++)
                {
                    if (inventory[i].IsEmpty)
                    {
                        int addAmount = Mathf.Min(quantity, item.maxStackSize);
                        inventory[i].item = item;
                        inventory[i].quantity = addAmount;
                        quantity -= addAmount;
                        if (quantity <= 0) break;
                    }
                }
            }

            // 创建新槽位
            while (quantity > 0 && inventory.Count < inventorySize)
            {
                int addAmount = Mathf.Min(quantity, item.maxStackSize);
                inventory.Add(new InventorySlot(item, addAmount));
                quantity -= addAmount;

                OnItemAdded?.Invoke(item, addAmount);
                OnInventoryChanged?.Invoke();
            }

            if (quantity > 0)
            {
                Debug.LogWarning("背包已满！");
                return false;
            }
        
            return true;
        }

        /// <summary>
        /// 移除道具
        /// </summary>
        public bool RemoveItem(Item item, int quantity = 1)
        {
            int remainingToRemove = quantity;

            // 倒序遍历（虽然对于固定列表正序也可以，但习惯上倒序处理移除）
            for (int i = inventory.Count - 1; i >= 0; i--)
            {
                if (!inventory[i].IsEmpty && inventory[i].item == item)
                {
                    int removeAmount = Mathf.Min(remainingToRemove, inventory[i].quantity);
                    inventory[i].quantity -= removeAmount;
                    remainingToRemove -= removeAmount;

                    // 如果数量为0，把这个槽位的数据清空（而不是移除Slot对象）
                    if (inventory[i].quantity <= 0)
                    {
                        inventory[i].Clear();
                    }

                    if (remainingToRemove <= 0) break;
                }
            }

            OnInventoryChanged?.Invoke();
            return remainingToRemove <= 0;
        }

        /// <summary>
        /// 检查是否拥有指定道具
        /// </summary>
        public bool HasItem(Item item, int quantity = 1)
        {
            int count = 0;
            foreach (var slot in inventory)
            {
                if (slot.item == item)
                {
                    count += slot.quantity;
                    if (count >= quantity) return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 获取道具数量
        /// </summary>
        public int GetItemCount(Item item)
        {
            int count = 0;
            foreach (var slot in inventory)
            {
                if (slot.item == item)
                    count += slot.quantity;
            }
            return count;
        }

        /// <summary>
        /// 使用道具
        /// </summary>
        public void UseItem(Item item, GameObject user)
        {
            if (HasItem(item))
            {
                item.Use(user);
                if (item.itemType == ItemType.Consumable)
                {
                    RemoveItem(item, 1);
                }
            }
        }
    }
