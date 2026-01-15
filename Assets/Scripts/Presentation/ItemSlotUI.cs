    using System;
    using TMPro;
    using UnityEngine;
    using UnityEngine.EventSystems;
    using UnityEngine.UI;

    public class ItemSlotUI : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
    {
        [Header("UI组件")]
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI quantityText;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private GameObject selectedBorder; // 选中时的边框
        [SerializeField] private TextMeshProUGUI nameText;
        
        [Header("颜色设置")]
        [SerializeField] private Color normalColor = new Color(0.2f, 0.2f, 0.2f, 0.8f);
        [SerializeField] private Color highlightColor = new Color(0.3f, 0.3f, 0.3f, 0.8f);
        [SerializeField] private Color selectedColor = new Color(0.4f, 0.6f, 1f, 0.8f);
        
        private Item currentItem;
        private int currentQuantity;
        private int slotIndex;
        private bool isEmpty = true;
        
        // 拖拽相关
        private Canvas canvas;
        private GameObject draggedIcon;
        private CanvasGroup canvasGroup;
        
        public event Action<ItemSlotUI> OnSlotClicked;

        private void Awake()
        {
            canvas = GetComponentInParent<Canvas>();
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }

            // Let parent receive clicks when clicking child graphics.
            if (iconImage != null) iconImage.raycastTarget = false;
            if (quantityText != null) quantityText.raycastTarget = false;

            if (selectedBorder != null)
            {
                selectedBorder.SetActive(false);
            }
        }

        /// <summary>
        /// 初始化槽位
        /// </summary>
        public void Initialize(int index)
        {
            slotIndex = index;
            ClearSlot();
        }

        /// <summary>
        /// 设置物品
        /// </summary>
        public void SetItem(Item item, int quantity)
        {
            if (item == null)
            {
                ClearSlot();
                return;
            }

            currentItem = item;
            currentQuantity = quantity;
            isEmpty = false;

            // 显示图标
            iconImage.sprite = item.icon;
            iconImage.enabled = true;
            iconImage.color = Color.white;
            nameText.text = item.itemName;
            // 显示数量
            if (quantity >= 1)
            {
                quantityText.text = quantity.ToString();
                quantityText.enabled = true;
                
            }
            else
            {
                quantityText.enabled = false;
            }

            // 根据稀有度改变背景颜色
            SetRarityColor(item.rarity);
        }

        /// <summary>
        /// 清空槽位
        /// </summary>
        public void ClearSlot()
        {
            currentItem = null;
            currentQuantity = 0;
            isEmpty = true;

            iconImage.sprite = null;
            iconImage.enabled = false;
            quantityText.enabled = false;
            
            backgroundImage.color = normalColor;
            
            if (selectedBorder != null)
            {
                selectedBorder.SetActive(false);
            }
        }

        /// <summary>
        /// 根据稀有度设置颜色
        /// </summary>
        private void SetRarityColor(ItemRarity rarity)
        {
            Color rarityColor = normalColor;
            
            switch (rarity)
            {
                case ItemRarity.Common:
                    rarityColor = new Color(0.7f, 0.7f, 0.7f, 0.8f);
                    break;
                case ItemRarity.Uncommon:
                    rarityColor = new Color(0.2f, 0.8f, 0.2f, 0.8f);
                    break;
                case ItemRarity.Rare:
                    rarityColor = new Color(0.2f, 0.5f, 1f, 0.8f);
                    break;
                case ItemRarity.Epic:
                    rarityColor = new Color(0.7f, 0.2f, 1f, 0.8f);
                    break;
                case ItemRarity.Legendary:
                    rarityColor = new Color(1f, 0.6f, 0.2f, 0.8f);
                    break;
                case ItemRarity.Default:
                    rarityColor = new Color(1f, 1f, 1f, 1f);
                    break;
            }
            
            backgroundImage.color = rarityColor;
        }

        /// <summary>
        /// 点击事件
        /// </summary>
        public void OnPointerClick(PointerEventData eventData)
        {
            // 左键单击 - 选择
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                OnSlotClicked?.Invoke(this);
                SetSelected(true);
            }
            // 右键单击 - 快速使用
            else if (eventData.button == PointerEventData.InputButton.Right && !isEmpty)
            {
                if (currentItem.isUsable)
                {
                    GameObject player = GameObject.FindGameObjectWithTag("Player");
                    InventoryManager.Instance.UseItem(currentItem, player);
                }
            }
        }

        /// <summary>
        /// 设置选中状态
        /// </summary>
        public void SetSelected(bool selected)
        {
            if (selectedBorder != null)
            {
                selectedBorder.SetActive(selected);
            }
        }

        // ============ 拖拽功能 ============

        /// <summary>
        /// 开始拖拽
        /// </summary>
        public void OnBeginDrag(PointerEventData eventData)
        {
            if (isEmpty) return;

            // 创建拖拽图标
            draggedIcon = new GameObject("DraggedIcon");
            draggedIcon.transform.SetParent(canvas.transform);
            draggedIcon.transform.SetAsLastSibling();

            Image img = draggedIcon.AddComponent<Image>();
            img.sprite = iconImage.sprite;
            img.raycastTarget = false;
            img.SetNativeSize();

            RectTransform rectTransform = draggedIcon.GetComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(50, 50);

            // 半透明
            canvasGroup.alpha = 0.6f;
            canvasGroup.blocksRaycasts = false;
        }

        /// <summary>
        /// 拖拽中
        /// </summary>
        public void OnDrag(PointerEventData eventData)
        {
            if (draggedIcon != null)
            {
                draggedIcon.transform.position = eventData.position;
            }
        }

        /// <summary>
        /// 结束拖拽
        /// </summary>
        public void OnEndDrag(PointerEventData eventData)
        {
            if (draggedIcon != null)
            {
                Destroy(draggedIcon);
            }

            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
        }

        /// <summary>
        /// 放置到这个槽位
        /// </summary>
        public void OnDrop(PointerEventData eventData)
        {
            ItemSlotUI draggedSlot = eventData.pointerDrag?.GetComponent<ItemSlotUI>();
            
            if (draggedSlot != null && draggedSlot != this)
            {
                SwapItems(draggedSlot);
            }
        }

        /// <summary>
        /// 交换两个槽位的物品
        /// </summary>
        private void SwapItems(ItemSlotUI otherSlot)
        {
            // 暂存当前槽位数据
            Item tempItem = currentItem;
            int tempQuantity = currentQuantity;
            bool tempIsEmpty = isEmpty;

            // 设置当前槽位为另一个槽位的内容
            if (otherSlot.isEmpty)
            {
                ClearSlot();
            }
            else
            {
                SetItem(otherSlot.currentItem, otherSlot.currentQuantity);
            }

            // 设置另一个槽位为暂存的内容
            if (tempIsEmpty)
            {
                otherSlot.ClearSlot();
            }
            else
            {
                otherSlot.SetItem(tempItem, tempQuantity);
            }

            // 同步到InventoryManager
            SyncToInventoryManager();
        }

        /// <summary>
        /// 同步到背包管理器（拖拽后）
        /// </summary>
        private void SyncToInventoryManager()
        {
            // 这里需要重新构建inventory列表
            // 简化处理：直接刷新UI
            InventoryUI.Instance?.RefreshInventory();
        }

        // ============ 公共方法 ============

        public bool IsEmpty() => isEmpty;
        public Item GetItem() => currentItem;
        public int GetQuantity() => currentQuantity;
        public int GetSlotIndex() => slotIndex;
    }
