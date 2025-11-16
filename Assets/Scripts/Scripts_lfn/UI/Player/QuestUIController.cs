using UnityEngine;
using UnityEngine.UI;
using TMPro;   // 如果你用 TextMeshPro

public class QuestUIController : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descriptionText;

    // 可选：显示进度，比如 "1/3"
    public TextMeshProUGUI progressText;

    // 设置当前任务标题+描述
    public void SetQuest(string title, string description)
    {
        if (titleText != null)
            titleText.text = title;

        if (descriptionText != null)
            descriptionText.text = description;
    }

    // 更新任务进度，比如 "2/5" 或 "已完成"
    public void SetProgress(string progress)
    {
        if (progressText != null)
            progressText.text = progress;
    }
}