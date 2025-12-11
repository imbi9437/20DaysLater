using System;
using ScriptableObjects.Item;
using UnityEngine;

namespace ScriptableObjects
{
    [CreateAssetMenu(menuName = "ScriptableObjects/Recipe Data")]
    public class RecipeData : ScriptableObject
    {
        public  ItemContainer result;
        
        public ItemContainer[] elements;
    }

    [Serializable]
    public class ItemContainer
    {
        public ItemData itemData;
        public int count;
    }
}
