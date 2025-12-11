using System;
using System.Collections.Generic;
using UnityEngine;

namespace ScriptableObjects.Item
{
    public enum ConsumeType
    {
        Stamina,
        Hunger,
        Thirst,
    }
    
    [CreateAssetMenu(menuName = "ScriptableObjects/Item/Consume Data")]
    public class ConsumeData : ItemData
    {
        public ConsumeType consumeType;
        public float consumeValue;

        
        #if UNITY_EDITOR
        protected override void SetDataParam()
        {
            itemType = ItemType.Consumable;
            hand = Hand.Left;
            itemTags = new List<string>() { $"{itemType}" , $"{consumeType}"};
            itemRarity = 0;

            isUnique = false;
            isStackable = true;
            coolDownTime = 0;
            
            randomCount = new Vector2Int(1, 1);
        }

        private void OnValidate()
        {
            if (itemTags.Count >= 2)
            {
                itemTags[0] = $"{itemType}";
                itemTags[1] = $"{consumeType}";
            }
        }
#endif
    }
}
