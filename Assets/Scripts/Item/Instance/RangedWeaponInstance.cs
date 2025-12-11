using ScriptableObjects.Item;

namespace Item.Instance
{
    public class RangedWeaponInstance : ItemInstance
    {
        public int ammoCount;
        private int ammoMaxCount;
        
        public RangedWeaponInstance(ItemData itemData, int count) : base(itemData, count)
        {
            ammoMaxCount = ((RangeWeaponData)itemData).maxAmmo;
        }

        public override string GetItemCount()
        {
            return $"{ammoCount}/{ammoMaxCount}";
        }
    }
}
