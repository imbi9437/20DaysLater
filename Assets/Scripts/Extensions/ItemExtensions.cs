using System.Collections.Generic;
using Item;
using Item.Instance;
using ScriptableObjects.Item;

namespace Extensions
{
    public static partial class ExtensionMethods
    {
        public static int GetItemTypeIndex(this ItemInstance item)
        {
            int index = item switch
            {
                RangedWeaponInstance => 0,
                MeleeWeaponInstance => 1,
                ConsumeInstance => 2,
                ToolInstance => 3,
                _ => 4,
            };
            
            return index;
        }
    }
}
