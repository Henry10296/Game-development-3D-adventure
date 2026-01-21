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

    [Header("UI (全局控制器)")]
    [SerializeField] private ItemCollectUIController itemCollectUI;

    // ==========================================
    // 【新增】交互提示 UI 设置
    // ==========================================
    [Header("交互提示 UI (World Space)")]
    [Tooltip("把那个做好的 Canvas 或者 Background 拖到这里")]
    [SerializeField] private GameObject uiPromptPanel;
    // ==========================================

    private Transform player;
    private bool canPickup = false;

    // 静态变量保持不变（防止多重拾取）
    private static int selectionFrame = -1;
    private static int pickupFrame = -1;
    private static ItemPickup closestCandidate;
    private static float closestCandidateDistance;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        // 1. 初始化提示 UI 为隐藏状态
        if (uiPromptPanel != null)
        {
            uiPromptPanel.SetActive(false);
        }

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
        if (player == null) return;

        // 1. 检测距离
        float distance = Vector3.Distance(transform.position, player.position);
        canPickup = distance <= pickupRange;

        // ==========================================
        // 【新增】UI 逻辑：显示/隐藏 + 面向摄像机
        // ==========================================
        if (uiPromptPanel != null)
        {
            // 状态同步：如果在范围内且UI没开，就打开；如果不在范围内且UI开着，就关掉
            if (canPickup != uiPromptPanel.activeSelf)
            {
                uiPromptPanel.SetActive(canPickup);
            }

            // Billboard 效果：如果 UI 显示中，让它时刻面向摄像机
            if (canPickup)
            {
                // 使用主摄像机的旋转方向，这样 UI 会平整地面对屏幕
                uiPromptPanel.transform.rotation = Camera.main.transform.rotation;

                // 或者如果你想用 LookAt 方式（有时候 LookAt 会导致文字镜像，用上面那行通常更稳）：
                // uiPromptPanel.transform.LookAt(uiPromptPanel.transform.position + Camera.main.transform.rotation * Vector3.forward, Camera.main.transform.rotation * Vector3.up);
            }
        }
        // ==========================================

        // 2. 静态变量处理（保持原有逻辑：计算谁是最近的）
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

        // 3. 拾取逻辑
        if (canPickup && Input.GetKeyDown(pickupKey))
        {
            // 确保同一帧只捡起最近的那个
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
        if (transform.childCount > 0) return;

        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Quad);
        visual.transform.SetParent(transform);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localScale = Vector3.one * 0.5f;

        SpriteRenderer sr = visual.GetComponent<SpriteRenderer>();
        if (sr != null && item != null && item.icon != null)
        {
            Texture2D tex = item.icon.texture;
            sr.sprite = item.icon;
        }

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

            // ==========================================
            // 【新增】拾取瞬间立刻关闭 UI，防止销毁前的瞬间残留
            // ==========================================
            if (uiPromptPanel != null)
            {
                uiPromptPanel.SetActive(false);
            }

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