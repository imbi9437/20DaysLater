using System;
using Manager;
using ScriptableObjects.Item;
using UnityEngine;

namespace Item.Instance
{
    [Serializable]
    public class ConsumeInstance : ItemInstance
    {
        public ConsumeInstance(ItemData itemData, int count) : base(itemData, count)
        {
            
        }

        public override string GetItemCount() => count.ToString();
    }
}
