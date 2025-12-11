using ScriptableObjects.Item;
using UnityEngine;

namespace Item.Instance
{
    public class MaterialInstance : ItemInstance
    {
        public MaterialInstance(ItemData itemData, int count) : base(itemData, count)
        {
        }
        

        public override string GetItemCount()
        {
            return count.ToString();
        }
    }
}
