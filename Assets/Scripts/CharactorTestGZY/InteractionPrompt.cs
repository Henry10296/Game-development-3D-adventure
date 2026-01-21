using UnityEngine;
using UnityEngine.Events; // 引入事件命名空间

public class InteractionPrompt : MonoBehaviour
{
    [Header("UI 设置")]
    [Tooltip("把刚才做好的那个 World Space Canvas 拖进去")]
    public GameObject uiPromptPanel;

    [Header("设置")]
    public KeyCode interactKey = KeyCode.E;

    [Header("交互事件")]
    [Tooltip("按下 E 键后要发生什么？在这里点 + 号绑定")]
    public UnityEvent onInteract; // 使用 UnityEvent，方便你在 Inspector 里拖拽任何功能

    private bool isPlayerInRange = false;
    private Transform playerTransform;
    private Canvas canvasComponent;

    void Start()
    {
        // 初始确保 UI 是隐藏的
        if (uiPromptPanel != null)
        {
            uiPromptPanel.SetActive(false);

            // 尝试获取 Canvas 组件以便后续做朝向处理
            canvasComponent = uiPromptPanel.GetComponent<Canvas>();
        }
    }

    void Update()
    {
        // 1. 如果 UI 显示出来了，让它始终通过 Billboard 效果面向摄像机
        // 这样玩家绕到物体背后也能看到正面的文字
        if (isPlayerInRange && uiPromptPanel != null)
        {
            // 让 UI 的正脸始终对着摄像机
            uiPromptPanel.transform.LookAt(transform.position + Camera.main.transform.rotation * Vector3.forward,
                                           Camera.main.transform.rotation * Vector3.up);
        }

        // 2. 检测按键
        if (isPlayerInRange && Input.GetKeyDown(interactKey))
        {
            // 执行交互逻辑
            Debug.Log("按下了交互键！");
            onInteract?.Invoke();
        }
    }

    // 玩家进入触发器范围
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            playerTransform = other.transform;
            if (uiPromptPanel != null) uiPromptPanel.SetActive(true); // 显示 UI
        }
    }

    // 玩家离开触发器范围
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            playerTransform = null;
            if (uiPromptPanel != null) uiPromptPanel.SetActive(false); // 隐藏 UI
        }
    }
}