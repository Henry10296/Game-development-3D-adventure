using System.Collections.Generic;
using UnityEngine;

/// <summary>
    /// 合成材料
    /// </summary>
    [System.Serializable]
    public class CraftingMaterial
    {
        public Item item;
        public int requiredAmount;
    }

    /// <summary>
    /// 合成配方 - ScriptableObject
    /// </summary>
    [CreateAssetMenu(fileName = "New Recipe", menuName = "Game Systems/Crafting Recipe")]
    public class CraftingRecipe : ScriptableObject
    {
        [Header("配方信息")]
        public string recipeID;
        public string recipeName;
        [TextArea] public string description;
        public Sprite icon;
        
        [Header("合成材料")]
        public List<CraftingMaterial> materials = new List<CraftingMaterial>();
        
        [Header("合成产物")]
        public Item resultItem;
        public int resultAmount = 1;
        
        [Header("合成设置")]
        public float craftingTime = 0f; // 合成时间（秒），0为瞬间合成
        public bool isUnlocked = true; // 是否已解锁
        
        /// <summary>
        /// 检查是否有足够的材料
        /// </summary>
        public bool CanCraft()
        {
            if (!isUnlocked) return false;
            
            foreach (var material in materials)
            {
                int currentAmount = InventoryManager.Instance.GetItemCount(material.item);
                if (currentAmount < material.requiredAmount)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 获取缺少的材料信息
        /// </summary>
        public List<string> GetMissingMaterials()
        {
            List<string> missing = new List<string>();
            
            foreach (var material in materials)
            {
                int currentAmount = InventoryManager.Instance.GetItemCount(material.item);
                if (currentAmount < material.requiredAmount)
                {
                    int needed = material.requiredAmount - currentAmount;
                    missing.Add($"{material.item.itemName} (还需 {needed})");
                }
            }
            
            return missing;
        }
    }
