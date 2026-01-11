using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemInfoBar : MonoBehaviour
{
    [Header("Item")]
    public Item item;

    [Header("UI")]
    public Image iconImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI descriptionText;

    private void OnEnable()
    {
        Refresh();
    }

    private void OnValidate()
    {
        if (!Application.isPlaying)
            Refresh();
    }

    public void SetItem(Item newItem)
    {
        item = newItem;
        Refresh();
    }

    private void Refresh()
    {
        if (iconImage != null)
        {
            iconImage.sprite = item != null ? item.icon : null;
            iconImage.enabled = iconImage.sprite != null;
        }

        if (nameText != null)
            nameText.text = item != null ? item.itemName : string.Empty;

        if (descriptionText != null)
            descriptionText.text = item != null ? item.description : string.Empty;
    }
}
