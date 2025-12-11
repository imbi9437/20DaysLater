using System;
using Item.Object;
using ScriptableObjects.Item;
using UnityEngine;

namespace Item
{
    public class ItemInitializer : MonoBehaviour
    {
        [SerializeField] private ItemData itemData;
        [SerializeField] private int count;

        private void Awake()
        {
            var obj = GetComponent<ItemObject>();
            var instance = ItemFactory.CreateItemInstance(itemData, count);
            obj.Init(instance,true);
            
            Destroy(this);
        }

        private void Reset()
        {
            count = 1;
        }
    }
}
