using System;
using Item.Instance;
using ScriptableObjects.Item;

namespace Item
{
    public static class ItemFactory
    {
        public static ItemInstance CreateItemInstance(ItemData itemData, int count)
        {
            ItemInstance instance = itemData switch
            {
                RangeWeaponData range => new RangedWeaponInstance(itemData,count),
                MeleeWeaponData melee => new MeleeWeaponInstance(itemData,count),
                ConsumeData consumeData => new ConsumeInstance(itemData,count),
                ToolData toolData => new ToolInstance(itemData,count),
                MaterialData materialData => new MaterialInstance(itemData,count),
                _ => null
            };
            
            return instance;
        }
    }
}
