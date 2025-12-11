using System;
using System.Collections.Generic;
using System.Linq;
using Extensions;
using Item;
using Item.Instance;
using ScriptableObjects;
using ScriptableObjects.Item;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Manager
{
    public enum FilterType
    {
        And,
        Or,
    }
    
    public partial class DataManager
    {
        public List<ItemData> Items;
        public List<RecipeData> Recipes;
        
        public void CreateItems(List<string> tags, Vector2Int rarity, FilterType type, List<ItemInstance> items)
        {
            if (Items == null || Items.Count <= 0) return;
            
            items.Clear();
            
            var temp = Items.Where(i => i.itemRarity >= rarity.x && i.itemRarity <= rarity.y);
            
            var tagSet = tags != null && tags.Count > 0 ? new HashSet<string>(tags) : null;

            if (tagSet != null)
            {
                temp = type switch
                {
                    FilterType.And => temp.Where(i => i.itemTags.All(tags.Contains)),
                    FilterType.Or => temp.Where(i => i.itemTags.Any(tags.Contains)),
                    _ => temp
                };
            }
            
            List<ItemData> list = temp.ToList();
            
            if (list.Count <= 0) return;
            
            int itemCount = Random.Range(1, list.Count + 1);

            list.FisherYatesShuffle(itemCount);

            for (int i = 0; i < itemCount; i++)
            {
                ItemData data = list[i];
                int count = data.isUnique ? 1 : Random.Range(data.randomCount.x, data.randomCount.y + 1);

                ItemInstance instance = ItemFactory.CreateItemInstance(data, count);
                items.Add(instance);
            }
        }

        public ItemInstance CreateItem(ItemData data, int count)
        {
            if (data == null || count <= 0) return null;
            
            var instance = ItemFactory.CreateItemInstance(data, count);
            return instance;
        }

        public void MixItem(RecipeData recipe)
        {
            if (IsPossibleRecipe(recipe) == false) return;

            foreach (var container in recipe.elements)
            {
                var instance = Inventory.items.Find(i => i.itemData == container.itemData);
                if (instance.count == container.count) RemoveItem(instance);
                else instance.count -= container.count;
            }
            
            AddItem(CreateItem(recipe.result.itemData, recipe.result.count), out _, out _);
        }
        
        public List<RecipeData> GetPossibleRecipes() => Recipes.Where(IsPossibleRecipe).ToList();
        
        private bool IsPossibleRecipe(RecipeData recipe)
        {
            foreach (var container in recipe.elements)
            {
                var itemInstance = Inventory.items.Find(i => i.itemData == container.itemData);

                if (itemInstance == null || itemInstance.count < container.count) return false;
            }
            
            return true;
        }
    }
}
