using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class MaterialItemUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI amountText;
        
    public void Setup(Item item, int currentAmount, int requiredAmount, bool hasEnough)
    {
        if (icon != null)
            icon.sprite = item.icon;
            
        if (nameText != null)
            nameText.text = item.itemName;
            
        if (amountText != null)
        {
            amountText.text = $"{currentAmount}/{requiredAmount}";
            amountText.color = hasEnough ? Color.green : Color.red;
        }
    }
}
