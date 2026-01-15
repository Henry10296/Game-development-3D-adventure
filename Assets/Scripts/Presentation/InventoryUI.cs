using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
    {
        public static InventoryUI Instance { get; private set; }

        [Header("UI面板")]
        public  GameObject inventoryPanel;
        [SerializeField] private GameObject inventoryWindow;
        
        [Header("物品槽位")]
        [SerializeField] private Transform itemSlotsParent; // 存放所有ItemSlot的父物体
        [SerializeField] private GameObject itemSlotPrefab;
        private List<ItemSlotUI> itemSlots = new();
        
        [Header("物品详情面板")]
        [SerializeField] private Image itemDetailIcon;
        [SerializeField] private TextMeshProUGUI itemDetailName;
        [SerializeField] private TextMeshProUGUI itemDetailDescription;
        [SerializeField] private Button useButton;
        [SerializeField] private Button dropButton;
        [SerializeField] private ItemInfoBar infoBar;
        
        [Header("设置")]
        [SerializeField] private int maxSlots = 20;
        
        private ItemSlotUI selectedSlot;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            // 初始化槽位
            InitializeSlots();
            
            // 订阅背包变化事件
            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.OnInventoryChanged += RefreshInventory;
            }
            
            // 默认隐藏
            inventoryPanel.SetActive(false);
            SetItemDetailVisible(false);
            
            // 按钮事件
            useButton.onClick.AddListener(OnUseButtonClicked);
            dropButton.onClick.AddListener(OnDropButtonClicked);
        }

  

        /// <summary>
        /// 初始化背包槽位UI
        /// </summary>
        private void InitializeSlots()
        {
            // 清空旧的
            foreach (Transform child in itemSlotsParent)
            {
                Destroy(child.gameObject);
            }
            itemSlots.Clear();

            // 创建新的槽位
            for (int i = 0; i < maxSlots; i++)
            {
                GameObject slotObj = Instantiate(itemSlotPrefab, itemSlotsParent);
                ItemSlotUI slotUI = slotObj.GetComponent<ItemSlotUI>();
                
                if (slotUI != null)
                {
                    slotUI.Initialize(i);
                    slotUI.OnSlotClicked += OnSlotClicked;
                    itemSlots.Add(slotUI);
                }
            }
        }

        /// <summary>
        /// 刷新背包显示
        /// </summary>
        public void RefreshInventory()
        {
            if (InventoryManager.Instance == null) return;

            var inventory = InventoryManager.Instance.inventory;
        
            // 确保循环不会越界
            for (int i = 0; i < itemSlots.Count; i++)
            {
                if (i < inventory.Count)
                {
                    InventorySlot dataSlot = inventory[i];
                    // 即使是空数据(null)，SetItem 也会处理显示逻辑（隐藏图标）
                    itemSlots[i].SetItem(dataSlot.item, dataSlot.quantity);
                }
                else
                {
                    // 如果 UI 槽位比数据多，清空多余的 UI
                    itemSlots[i].ClearSlot();
                }
            }
        } 

        /// <summary>
        /// 切换背包显示/隐藏
        /// </summary>
        public void ToggleInventory()
        {
            bool isActive = !inventoryPanel.activeSelf;
            inventoryPanel.SetActive(isActive);
            
            if (isActive)
            {
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                RefreshInventory();
                SetItemDetailVisible(false);
            }
            else
            {
                Time.timeScale = 1f;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        /// <summary>
        /// 关闭背包
        /// </summary>
        public void CloseInventory()
        {
            inventoryPanel.SetActive(false);
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        /// <summary>
        /// 当槽位被点击
        /// </summary>
        private void OnSlotClicked(ItemSlotUI slot)
        {
            if (slot.IsEmpty())
            {
                selectedSlot = null;
                UpdateInfoBar(null);
                SetItemDetailVisible(false);
                return;
            }

            selectedSlot = slot;
            ShowItemDetails(slot.GetItem(), slot.GetQuantity());
            UpdateInfoBar(slot.GetItem());
        }

        /// <summary>
        /// 显示物品详情
        /// </summary>
        private void ShowItemDetails(Item item, int quantity)
        {
            if (item == null)
            {
                UpdateInfoBar(null);
                SetItemDetailVisible(false);
                return;
            }
            
            if (itemDetailIcon != null)
                itemDetailIcon.sprite = item.icon;
            if (itemDetailName != null)
                itemDetailName.text = item.itemName;
            if (itemDetailDescription != null)
                itemDetailDescription.text = item.description;
            
            // 设置按钮状态
            useButton.gameObject.SetActive(item.isUsable);
            dropButton.gameObject.SetActive(item.isDroppable);
            SetItemDetailVisible(true);
        }

        private void UpdateInfoBar(Item item)
        {
            if (infoBar == null) return;
            infoBar.SetItem(item);
        }

        private void SetItemDetailVisible(bool visible)
        {
            if (itemDetailIcon != null)
                itemDetailIcon.gameObject.SetActive(visible);
            if (itemDetailName != null)
                itemDetailName.gameObject.SetActive(visible);
            if (itemDetailDescription != null)
                itemDetailDescription.gameObject.SetActive(visible);
            if (useButton != null)
                useButton.gameObject.SetActive(visible && useButton.gameObject.activeSelf);
            if (dropButton != null)
                dropButton.gameObject.SetActive(visible && dropButton.gameObject.activeSelf);
        }

        /// <summary>
        /// 使用物品
        /// </summary>
        private void OnUseButtonClicked()
        {
            if (selectedSlot != null && !selectedSlot.IsEmpty())
            {
                Item item = selectedSlot.GetItem();
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                
                InventoryManager.Instance.UseItem(item, player);
                RefreshInventory();
                
                // 如果用完了，隐藏详情面板
                if (selectedSlot.IsEmpty())
                {
                    selectedSlot = null;
                }
            }
        }

        /// <summary>
        /// 丢弃物品
        /// </summary>
        private void OnDropButtonClicked()
        {
            if (selectedSlot != null && !selectedSlot.IsEmpty())
            {
                Item item = selectedSlot.GetItem();
                
                // 显示确认对话框（可选）
                if (ConfirmDrop(item))
                {
                    InventoryManager.Instance.RemoveItem(item, 1);
                    
                    // 可选：在玩家脚下生成掉落物
                    DropItemInWorld(item);
                    
                    RefreshInventory();
                    selectedSlot = null;
                }
            }
        }

        /// <summary>
        /// 确认丢弃（简单版）
        /// </summary>
        private bool ConfirmDrop(Item item)
        {
            // 这里可以弹出确认对话框
            // 简单起见直接返回true
            Debug.Log($"丢弃了 {item.itemName}");
            return true;
        }

        /// <summary>
        /// 在世界中生成掉落物
        /// </summary>
        private void DropItemInWorld(Item item)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                // 在玩家前方生成掉落物
                Vector3 dropPosition = player.transform.position + player.transform.forward * 1.5f;
                
                GameObject droppedItem = new GameObject(item.itemName);
                droppedItem.transform.position = dropPosition;
                
                // 添加ItemPickup组件
                ItemPickup pickup = droppedItem.AddComponent<ItemPickup>();
                // 这里需要设置pickup的item（需要修改ItemPickup支持运行时设置）
                
                // 添加简单的视觉效果
                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.transform.SetParent(droppedItem.transform);
                cube.transform.localScale = Vector3.one * 0.3f;
            }
        }
    }
         
