 using UnityEngine;

 public class ItemPickup : MonoBehaviour
    {
        [Header("物品设置")]
        [SerializeField] private Item item;
        [SerializeField] private int quantity = 1;
        
        [Header("交互设置")]
        [SerializeField] private float pickupRange = 2f;
        [SerializeField] private KeyCode pickupKey = KeyCode.E;
        
        [Header("视觉效果")]
        [SerializeField] private GameObject pickupEffectPrefab;
        
        [Header("音效")]
        [SerializeField] private AudioSource pickupAudioSource;

        [Header("UI")]
        [SerializeField] private ItemCollectUIController itemCollectUI;
        
        private Transform player;
        private bool canPickup = false;
        private static int selectionFrame = -1;
        private static int pickupFrame = -1;
        private static ItemPickup closestCandidate;
        private static float closestCandidateDistance;

        private void Start()
        {
            player = GameObject.FindGameObjectWithTag("Player")?.transform;

            if (pickupAudioSource != null)
            {
                pickupAudioSource.playOnAwake = false;
                pickupAudioSource.Stop();
            }
            
            // 如果没有设置物品，尝试从子物体的SpriteRenderer获取
            if (item != null && item.icon != null)
            {
                CreateVisual();
            }
        }

        private void Update()
        {
            // 检测玩家距离
            if (player == null) return;

            float distance = Vector3.Distance(transform.position, player.position);
            canPickup = distance <= pickupRange;

            int frame = Time.frameCount;
            if (selectionFrame != frame)
            {
                selectionFrame = frame;
                closestCandidate = null;
                closestCandidateDistance = float.MaxValue;
            }

            if (canPickup && distance < closestCandidateDistance)
            {
                closestCandidateDistance = distance;
                closestCandidate = this;
            }

            // 显示拾取提示
            if (canPickup && item != null)
            {
                // 这里可以显示UI提示
                // InteractionPromptUI.Show($"按 {pickupKey} 拾取 {item.itemName}");
            }

            // 拾取：同一帧只允许最近的可拾取物响应
            if (canPickup && Input.GetKeyDown(pickupKey))
            {
                if (closestCandidate == this && pickupFrame != frame)
                {
                    pickupFrame = frame;
                    Pickup();
                }
            }
        }

        /// <summary>
        /// 创建视觉表现
        /// </summary>
        private void CreateVisual()
        {
            // 如果已经有子物体就不创建了
            if (transform.childCount > 0) return;

            GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Quad);
            visual.transform.SetParent(transform);
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localScale = Vector3.one * 0.5f;

            // 设置图标
            SpriteRenderer sr = visual.GetComponent<SpriteRenderer>();
            if (sr != null && item != null && item.icon != null)
            {
                Texture2D tex = item.icon.texture;
                sr.sprite = item.icon;
            }

            // 移除碰撞体（父物体会有碰撞体）
            Destroy(visual.GetComponent<Collider>());
        }

        /// <summary>
        /// 拾取物品
        /// </summary>
        public void Pickup()
        {
            if (item == null)
            {
                Debug.LogWarning("ItemPickup: 物品为空！");
                return;
            }

            if (InventoryManager.Instance.AddItem(item, quantity))
            {
                Debug.Log($"拾取了 {item.itemName} x{quantity}");
                
                // 更新任务进度
                QuestManager.Instance?.OnItemCollected(item, quantity);

                // UI collect prompt
                var ui = GetItemCollectUI();
                if (ui != null)
                {
                    string itemId = string.IsNullOrEmpty(item.itemID) ? item.itemName : item.itemID;
                    string displayName = string.IsNullOrEmpty(item.itemName) ? item.name : item.itemName;
                    ui.OnItemCollected(itemId, item.icon, displayName, quantity);
                }
                
                // 播放特效
                if (pickupEffectPrefab != null)
                {
                    Instantiate(pickupEffectPrefab, transform.position, Quaternion.identity);
                }

                if (pickupAudioSource != null)
                {
                    if (pickupAudioSource.clip != null)
                    {
                        AudioSource.PlayClipAtPoint(
                            pickupAudioSource.clip,
                            pickupAudioSource.transform.position,
                            pickupAudioSource.volume
                        );
                    }
                    else
                    {
                        pickupAudioSource.Play();
                    }
                }
                
                Destroy(gameObject);
            }
            else
            {
                Debug.Log("背包已满！");
            }
        }


        /// <summary>
        /// 运行时设置物品（用于丢弃物品）
        /// </summary>
        private ItemCollectUIController GetItemCollectUI()
        {
            if (itemCollectUI != null)
                return itemCollectUI;

            itemCollectUI = FindObjectOfType<ItemCollectUIController>();
            return itemCollectUI;
        }

        public void SetItem(Item newItem, int newQuantity = 1)
        {
            item = newItem;
            quantity = newQuantity;
            
            if (item != null && item.icon != null)
            {
                CreateVisual();
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, pickupRange);
        }
    }
