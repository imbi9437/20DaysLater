using ScriptableObjects.Item;

namespace Item.Instance
{
    public class MeleeWeaponInstance : ItemInstance
    {
        public MeleeWeaponInstance(ItemData itemData, int count) : base(itemData, count)
        {
        }

        public override string GetItemCount()
        {
            return "";
        }
    }
}
