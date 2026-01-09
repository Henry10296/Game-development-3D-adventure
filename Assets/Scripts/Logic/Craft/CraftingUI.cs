using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CraftingUI : MonoBehaviour
{
    public static CraftingUI Instance { get; private set; }

    [Header("UI面板")] [SerializeField] private GameObject craftingPanel;
    [SerializeField] private GameObject craftingWindow;

    [Header("配方列表")] [SerializeField] private Transform recipeListParent;
    [SerializeField] private GameObject recipeItemPrefab;

    [Header("配方详情")] [SerializeField] private GameObject recipeDetailsPanel;
    [SerializeField] private Image resultIcon;
    [SerializeField] private TextMeshProUGUI resultNameText;
    [SerializeField] private TextMeshProUGUI resultDescriptionText;
    [SerializeField] private Transform materialsListParent;
    [SerializeField] private GameObject materialItemPrefab;

    [Header("合成按钮")] [SerializeField] private Button craftButton;
    [SerializeField] private TextMeshProUGUI craftButtonText;
    [SerializeField] private Image craftButtonImage;

    [Header("进度条")] [SerializeField] private GameObject craftingProgressPanel;
    [SerializeField] private Slider craftingProgressBar;
    [SerializeField] private TextMeshProUGUI craftingProgressText;

    [Header("过滤选项")] [SerializeField] private Toggle showAllToggle;
    [SerializeField] private Toggle showCraftableToggle;

    [Header("颜色设置")] [SerializeField] private Color canCraftColor = new Color(0.2f, 0.8f, 0.2f, 1f);
    [SerializeField] private Color cannotCraftColor = new Color(0.5f, 0.5f, 0.5f, 1f);

    private CraftingRecipe selectedRecipe;
    private List<RecipeItemUI> recipeItems = new List<RecipeItemUI>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // 订阅事件
        if (CraftingManager.Instance != null)
        {
            CraftingManager.Instance.OnCraftingCompleted += OnCraftingCompleted;
        }

        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.OnInventoryChanged += RefreshRecipeList;
        }

        // 按钮事件
        craftButton.onClick.AddListener(OnCraftButtonClicked);
        showAllToggle.onValueChanged.AddListener((value) =>
        {
            if (value) RefreshRecipeList();
        });
        showCraftableToggle.onValueChanged.AddListener((value) =>
        {
            if (value) RefreshRecipeList();
        });

        // 默认隐藏
        craftingPanel.SetActive(false);
        recipeDetailsPanel.SetActive(false);
        craftingProgressPanel.SetActive(false);
    }

    private void Update()
    {
        // C键打开/关闭合成界面
        if (Input.GetKeyDown(KeyCode.C))
        {
            ToggleCraftingPanel();
        }
    }

    /// <summary>
    /// 切换合成面板
    /// </summary>
    public void ToggleCraftingPanel()
    {
        bool isActive = !craftingPanel.activeSelf;
        craftingPanel.SetActive(isActive);

        if (isActive)
        {
            RefreshRecipeList();
        }
    }

    /// <summary>
    /// 关闭合成面板
    /// </summary>
    public void CloseCraftingPanel()
    {
        craftingPanel.SetActive(false);
        recipeDetailsPanel.SetActive(false);
    }

    /// <summary>
    /// 刷新配方列表
    /// </summary>
    public void RefreshRecipeList()
    {
        // 清空旧的
        foreach (Transform child in recipeListParent)
        {
            Destroy(child.gameObject);
        }

        recipeItems.Clear();

        List<CraftingRecipe> recipesToShow;

        if (showCraftableToggle.isOn)
        {
            // 只显示可合成的
            recipesToShow = CraftingManager.Instance.GetCraftableRecipes();
        }
        else
        {
            // 显示所有已解锁的
            recipesToShow = CraftingManager.Instance.GetUnlockedRecipes();
        }

        // 生成配方项
        foreach (var recipe in recipesToShow)
        {
            GameObject itemObj = Instantiate(recipeItemPrefab, recipeListParent);
            RecipeItemUI itemUI = itemObj.GetComponent<RecipeItemUI>();

            if (itemUI != null)
            {
                itemUI.Setup(recipe);
                itemUI.OnRecipeClicked += OnRecipeSelected;
                recipeItems.Add(itemUI);

                // 高亮可合成的配方
                itemUI.SetCanCraft(recipe.CanCraft());
            }
        }
    }

    /// <summary>
    /// 选中配方
    /// </summary>
    private void OnRecipeSelected(CraftingRecipe recipe)
    {
        selectedRecipe = recipe;
        ShowRecipeDetails(recipe);
    }

    /// <summary>
    /// 显示配方详情
    /// </summary>
    private void ShowRecipeDetails(CraftingRecipe recipe)
    {
        recipeDetailsPanel.SetActive(true);

        // 显示产物信息
        resultIcon.sprite = recipe.resultItem.icon;
        resultNameText.text = $"{recipe.resultItem.itemName} x{recipe.resultAmount}";
        resultDescriptionText.text = recipe.description;

        // 清空材料列表
        foreach (Transform child in materialsListParent)
        {
            Destroy(child.gameObject);
        }

        // 显示所需材料
        foreach (var material in recipe.materials)
        {
            GameObject materialObj = Instantiate(materialItemPrefab, materialsListParent);
            MaterialItemUI materialUI = materialObj.GetComponent<MaterialItemUI>();

            if (materialUI != null)
            {
                int currentAmount = InventoryManager.Instance.GetItemCount(material.item);
                bool hasEnough = currentAmount >= material.requiredAmount;
                materialUI.Setup(material.item, currentAmount, material.requiredAmount, hasEnough);
            }
        }

        // 更新合成按钮状态
        UpdateCraftButton(recipe);
    }

    /// <summary>
    /// 更新合成按钮状态
    /// </summary>
    private void UpdateCraftButton(CraftingRecipe recipe)
    {
        bool canCraft = recipe.CanCraft();

        craftButton.interactable = canCraft;
        craftButtonImage.color = canCraft ? canCraftColor : cannotCraftColor;

        if (canCraft)
        {
            craftButtonText.text = recipe.craftingTime > 0
                ? $"合成 ({recipe.craftingTime}秒)"
                : "合成";
        }
        else
        {
            craftButtonText.text = "材料不足";
        }
    }

    /// <summary>
    /// 点击合成按钮
    /// </summary>
    private void OnCraftButtonClicked()
    {
        if (selectedRecipe != null)
        {
            CraftingManager.Instance.Craft(selectedRecipe);

            // 如果有合成时间，显示进度条
            if (selectedRecipe.craftingTime > 0)
            {
                ShowCraftingProgress(selectedRecipe);
            }
        }
    }

    /// <summary>
    /// 显示合成进度
    /// </summary>
    private void ShowCraftingProgress(CraftingRecipe recipe)
    {
        craftingProgressPanel.SetActive(true);
        StartCoroutine(UpdateCraftingProgress(recipe.craftingTime));
    }

    /// <summary>
    /// 更新合成进度条
    /// </summary>
    private System.Collections.IEnumerator UpdateCraftingProgress(float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / duration;

            craftingProgressBar.value = progress;
            craftingProgressText.text = $"合成中... {(int)(progress * 100)}%";

            yield return null;
        }

        craftingProgressBar.value = 1f;
        craftingProgressText.text = "合成完成！";

        yield return new WaitForSeconds(0.5f);

        craftingProgressPanel.SetActive(false);
    }

    /// <summary>
    /// 合成完成回调
    /// </summary>
    private void OnCraftingCompleted(CraftingRecipe recipe)
    {
        // 刷新配方列表（更新可合成状态）
        RefreshRecipeList();

        // 刷新详情面板
        if (selectedRecipe == recipe)
        {
            ShowRecipeDetails(recipe);
        }
    }
}
