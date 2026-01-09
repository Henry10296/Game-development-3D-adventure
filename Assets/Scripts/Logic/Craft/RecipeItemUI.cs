using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class RecipeItemUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private Image background;
    [SerializeField] private GameObject canCraftIndicator; // 可合成标记
        
    private CraftingRecipe recipe;
    private Button button;
        
    public System.Action<CraftingRecipe> OnRecipeClicked;

    private void Awake()
    {
        button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(OnClicked);
        }
    }

    public void Setup(CraftingRecipe recipe)
    {
        this.recipe = recipe;
            
        if (icon != null)
            icon.sprite = recipe.resultItem.icon;
            
        if (nameText != null)
            nameText.text = recipe.recipeName;
            
        if (canCraftIndicator != null)
            canCraftIndicator.SetActive(false);
    }

    public void SetCanCraft(bool canCraft)
    {
        if (canCraftIndicator != null)
        {
            canCraftIndicator.SetActive(canCraft);
        }
            
        // 可选：改变透明度
        if (background != null)
        {
            Color color = background.color;
            color.a = canCraft ? 1f : 0.6f;
            background.color = color;
        }
    }

    private void OnClicked()
    {
        OnRecipeClicked?.Invoke(recipe);
    }
}