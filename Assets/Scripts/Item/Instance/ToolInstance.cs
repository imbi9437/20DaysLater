using System;
using ScriptableObjects.Item;
using UnityEngine;

namespace Item.Instance
{
    [Serializable]
    public class ToolInstance : ItemInstance
    {
        public int curDurability;
        
        public ToolInstance(ItemData itemData, int count) : base(itemData, count)
        {
            var data = (ToolData)itemData;
            curDurability = data.durability;
        }

        public override string GetItemCount()
        {
            return count.ToString();
        }
    }
}
