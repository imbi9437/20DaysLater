using System;
using System.Collections.Generic;
using System.Linq;
using Extensions;
using Item;
using Item.Instance;
using Item.Object;
using ScriptableObjects.Item;
using UnityEngine;

namespace Manager
{
    public partial class DataManager
    {
        private Inventory Inventory => _userData.playerData.inventory;
        public ItemInstance[] QuickSlots => Inventory.quickSlots;

        public int GetSelectSlotIndex() => Inventory.currentSlotIndex;

        public ItemInstance GetSelectSlotItem() => Inventory.currentSlotIndex == -1 ? null : QuickSlots[Inventory.currentSlotIndex];
        
        private void InitInventory()
        {
            Inventory.ItemGroups = new Dictionary<int, List<ItemInstance>>();
            Inventory.QuickSlotIndex = new Dictionary<int, int>();
            
            for (int i = 0; i < Inventory.QuickSlotCount + 1; i++)
            {
                Inventory.ItemGroups.Add(i, new List<ItemInstance>());
                Inventory.QuickSlotIndex.Add(i, -1);
            }

            foreach (var item in Inventory.items)
            {
                int index = item.GetItemTypeIndex();
                
                if (Inventory.ItemGroups.ContainsKey(index) == false) Inventory.ItemGroups.Add(index, new List<ItemInstance>());
                
                Inventory.ItemGroups[index].Add(item);
            }
        }

        public void AddItem(ItemInstance instance, out bool isDestroy, out ItemInstance swapInstance)
        {
            isDestroy = false;
            swapInstance = null;
            
            if (instance == null || instance.count <= 0) return;

            int index = Inventory.items.FindIndex(x => x.uid == instance.uid);
            int typeIndex = instance.GetItemTypeIndex();
            
            bool isUnique = instance.itemData.isUnique;
            bool isStackable = instance.itemData.isStackable;
            
            isDestroy = index == -1 || isUnique == false;

            if (index == -1)
            {
                Inventory.items.Add(instance);
                Inventory.ItemGroups[typeIndex].Add(instance);
            }
            else if (isUnique)
            {
                swapInstance = Inventory.items[index];

                Inventory.items[index] = instance;
                Inventory.ItemGroups[typeIndex].Remove(swapInstance);
                Inventory.ItemGroups[typeIndex].Add(instance);
            }
            else if (isStackable) Inventory.items[index].count += instance.count;
            else
            {
                Inventory.items.Add(instance);
                Inventory.ItemGroups[typeIndex].Add(instance);
            }
            
            CheckFillQuickSlot(instance);
        }
        public void RemoveItem(ItemInstance instance)
        {
            if (Inventory.items.Contains(instance) == false) return;

            int typeIndex = instance.GetItemTypeIndex();
            
            Inventory.items.Remove(instance);
            Inventory.ItemGroups[typeIndex].Remove(instance);
            
            bool isQuickSlot = typeIndex >= 0 && typeIndex < Inventory.QuickSlotCount;
            isQuickSlot = isQuickSlot && Inventory.quickSlots[typeIndex] == instance;

            if (isQuickSlot)
            {
                Inventory.quickSlots[typeIndex] = null;
                EventBus.Instance.OnChangeSlotItem?.Invoke(typeIndex,null);
                
                if (Inventory.currentSlotIndex == typeIndex)
                    EventBus.Instance.OnChangeSlotIndex?.Invoke(typeIndex, null);
            }
        }

        public void ChangeQuickSlotItem(int slotIndex, bool isNext)
        {
            if (slotIndex < 0 || slotIndex >= Inventory.QuickSlotCount) return;
            
            int itemCount = Inventory.ItemGroups[slotIndex].Count;
            if (itemCount <= 0) return;

            int curItemIndex = Inventory.QuickSlotIndex[slotIndex];
            int targetItemIndex = isNext ? curItemIndex + 1 : curItemIndex - 1;
            targetItemIndex = targetItemIndex.GetModulo(itemCount);
            
            Inventory.quickSlots[slotIndex] = Inventory.ItemGroups[slotIndex][targetItemIndex];
            Inventory.QuickSlotIndex[slotIndex] = targetItemIndex;
            EventBus.Instance.OnChangeSlotItem?.Invoke(slotIndex, Inventory.quickSlots[slotIndex]);
        }
        public void ChangeCurSlotIndex(int index)
        {
            if (index < 0 || index >= Inventory.QuickSlotCount) return;
            bool isOn = index != Inventory.currentSlotIndex;

            Inventory.currentSlotIndex = isOn ? index : -1;
            
            var quickSlotItem = isOn ? Inventory.quickSlots[index] : null;
            EventBus.Instance.OnChangeSlotIndex?.Invoke(index, quickSlotItem);
        }
        private void CheckFillQuickSlot(ItemInstance item)
        {
            if (item == null) return;

            int index = item.GetItemTypeIndex();
            
            if (index < 0 || index >= Inventory.QuickSlotCount) return;
            if (Inventory.quickSlots[index] != null) return;
            
            Inventory.quickSlots[index] = item;
            Inventory.QuickSlotIndex[index] = Inventory.ItemGroups[index].FindIndex(x => x.uid == item.uid);
            EventBus.Instance.OnChangeSlotItem?.Invoke(index, item);
        }

        public bool TryGetItemInstance(ItemData data,out ItemInstance instance)
        {
            instance = null;
            if (data == null) return false;
            if (Inventory.items.Any(x => x.itemData == data) == false) return false;
            
            instance = Inventory.items.Find(x => x.itemData == data);
            return true;
        }
    }
}
