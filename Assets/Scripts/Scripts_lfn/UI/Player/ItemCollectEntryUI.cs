using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemCollectEntryUI : MonoBehaviour
{
    [Header("UI References")]
    public Image iconImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI countText;

    [Header("Data")]
    public string itemId;   // 可选：记录是哪种物品

    // 初始化这条条目
    public void Setup(string id, Sprite icon, string displayName, int count)
    {
        itemId = id;

        if (iconImage != null && icon != null)
            iconImage.sprite = icon;

        if (nameText != null)
            nameText.text = displayName;

        if (countText != null)
            countText.text = "x" + count;
    }

    // 在已有条目上增加数量
    public void AddAmount(int delta, int newTotal)
    {
        if (countText != null)
            countText.text = "x" + newTotal;
    }
}