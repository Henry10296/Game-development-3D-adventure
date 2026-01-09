using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
    /// 合成管理器 - 单例
    /// </summary>
    public class CraftingManager : MonoBehaviour
    {
        public static CraftingManager Instance { get; private set; }

        [Header("所有配方")]
        public List<CraftingRecipe> allRecipes = new List<CraftingRecipe>();
        
        [Header("合成音效")]
        public AudioClip craftingSound;
        public AudioClip craftingCompleteSound;
        
        public Action<CraftingRecipe> OnCraftingStarted;
        public Action<CraftingRecipe> OnCraftingCompleted;
        public Action<CraftingRecipe> OnCraftingFailed;
        
        private bool isCrafting = false;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// 执行合成
        /// </summary>
        public void Craft(CraftingRecipe recipe)
        {
            if (isCrafting)
            {
                Debug.Log("正在合成中...");
                return;
            }

            if (!recipe.CanCraft())
            {
                Debug.Log("材料不足，无法合成！");
                OnCraftingFailed?.Invoke(recipe);
                return;
            }

            if (recipe.craftingTime > 0)
            {
                StartCoroutine(CraftWithDelay(recipe));
            }
            else
            {
                CraftInstantly(recipe);
            }
        }

        /// <summary>
        /// 瞬间合成
        /// </summary>
        private void CraftInstantly(CraftingRecipe recipe)
        {
            // 消耗材料
            foreach (var material in recipe.materials)
            {
                InventoryManager.Instance.RemoveItem(material.item, material.requiredAmount);
            }

            // 给予产物
            InventoryManager.Instance.AddItem(recipe.resultItem, recipe.resultAmount);

            // 播放音效
            if (craftingCompleteSound != null)
            {
                AudioSource.PlayClipAtPoint(craftingCompleteSound, Camera.main.transform.position);
            }

            Debug.Log($"合成完成: {recipe.resultItem.itemName} x{recipe.resultAmount}");
            OnCraftingCompleted?.Invoke(recipe);
        }

        /// <summary>
        /// 延迟合成（带进度）
        /// </summary>
        private IEnumerator CraftWithDelay(CraftingRecipe recipe)
        {
            isCrafting = true;
            OnCraftingStarted?.Invoke(recipe);

            // 播放合成音效
            if (craftingSound != null)
            {
                AudioSource.PlayClipAtPoint(craftingSound, Camera.main.transform.position);
            }

            Debug.Log($"开始合成 {recipe.recipeName}...");
            
            yield return new WaitForSeconds(recipe.craftingTime);

            // 消耗材料
            foreach (var material in recipe.materials)
            {
                InventoryManager.Instance.RemoveItem(material.item, material.requiredAmount);
            }

            // 给予产物
            InventoryManager.Instance.AddItem(recipe.resultItem, recipe.resultAmount);

            // 播放完成音效
            if (craftingCompleteSound != null)
            {
                AudioSource.PlayClipAtPoint(craftingCompleteSound, Camera.main.transform.position);
            }

            Debug.Log($"合成完成: {recipe.resultItem.itemName} x{recipe.resultAmount}");
            
            isCrafting = false;
            OnCraftingCompleted?.Invoke(recipe);
        }

        /// <summary>
        /// 解锁配方
        /// </summary>
        public void UnlockRecipe(string recipeID)
        {
            CraftingRecipe recipe = allRecipes.Find(r => r.recipeID == recipeID);
            if (recipe != null)
            {
                recipe.isUnlocked = true;
                Debug.Log($"解锁了配方: {recipe.recipeName}");
            }
        }

        /// <summary>
        /// 获取所有已解锁的配方
        /// </summary>
        public List<CraftingRecipe> GetUnlockedRecipes()
        {
            return allRecipes.FindAll(r => r.isUnlocked);
        }

        /// <summary>
        /// 获取可以合成的配方（材料足够）
        /// </summary>
        public List<CraftingRecipe> GetCraftableRecipes()
        {
            return allRecipes.FindAll(r => r.isUnlocked && r.CanCraft());
        }
    }
