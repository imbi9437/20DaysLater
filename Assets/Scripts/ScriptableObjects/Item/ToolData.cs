using System;
using UnityEngine;

namespace ScriptableObjects.Item
{
    [CreateAssetMenu(menuName = "ScriptableObjects/Item/Tool Data")]
    public class ToolData : ItemData
    {
        public int durability;
        public float effectValue;
        
        #if UNITY_EDITOR

        private void OnValidate()
        {
            if (itemTags.Count >= 1)
            {
                itemTags[0] = $"{itemType}";
            }
        }

#endif
    }
}
