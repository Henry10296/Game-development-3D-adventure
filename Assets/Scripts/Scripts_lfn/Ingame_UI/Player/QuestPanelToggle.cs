using UnityEngine;
using UnityEngine.UI;

public class QuestPanelToggle : MonoBehaviour
{
    [Header("Background")]
    [Tooltip("任务栏背景 Image（一直保留显示）")]
    public Image backgroundImage;

    [Tooltip("展开状态的背景图")]
    public Sprite expandedSprite;

    [Tooltip("折叠状态的背景图")]
    public Sprite collapsedSprite;

    [Header("Content Objects (hide/show)")]
    [Tooltip("折叠时要隐藏的对象：标题/进度/内容等（不要把背景放进来）")]
    public GameObject[] contentObjects;

    [Header("State")]
    public bool startCollapsed = false;

    public bool IsCollapsed { get; private set; }

    private void Awake()
    {
        SetCollapsed(startCollapsed, instant: true);
    }

    /// <summary>
    /// 一键切换：展开 <-> 折叠
    /// </summary>
    public void Toggle()
    {
        SetCollapsed(!IsCollapsed, instant: true);
    }

    /// <summary>
    /// 设置折叠状态
    /// </summary>
    public void SetCollapsed(bool collapsed, bool instant = true)
    {
        IsCollapsed = collapsed;

        // 1) 显示/隐藏内容（背景不动）
        bool showContent = !collapsed;
        if (contentObjects != null)
        {
            for (int i = 0; i < contentObjects.Length; i++)
            {
                if (contentObjects[i] != null)
                    contentObjects[i].SetActive(showContent);
            }
        }

        // 2) 切换背景图
        if (backgroundImage != null)
        {
            if (collapsed && collapsedSprite != null)
                backgroundImage.sprite = collapsedSprite;
            else if (!collapsed && expandedSprite != null)
                backgroundImage.sprite = expandedSprite;
        }

        // 需要动画的话以后再加（这里先 instant）
    }

    // 方便你之后绑键盘用：比如按 Tab/或 Q
    private void Update()
    {
        // 示例：按 T 切换（你要的话就保留，不要就删）
        if (Input.GetKeyDown(KeyCode.R)) Toggle();
    }
}