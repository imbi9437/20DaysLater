using System;
using ScriptableObjects.Item;
using Unity.VisualScripting;
using UnityEngine;

namespace Item.Instance
{
    [Serializable]
    public abstract class ItemInstance
    {
        public ItemData itemData;
        public int count;
        public int uid;
        
        protected float curCooldown;

        protected ItemInstance(ItemData itemData, int count)
        {
            this.itemData = itemData;
            this.count = count;
            uid = itemData.uid;
            curCooldown = itemData.coolDownTime;
        }

        public abstract string GetItemCount();
        
        public bool TryGetData<T>(out T data) where T : ItemData
        {
            data = itemData as T;
            return data != null;
        }

        public void Tick()
        {
            if (curCooldown >= itemData.coolDownTime) return;
            curCooldown += Time.deltaTime;
        }
        public virtual bool CanUse() => curCooldown >= itemData.coolDownTime && count > 0;
        public void ResetCoolDown() => curCooldown = 0;
    }
}
