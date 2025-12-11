using System;
using UnityEngine;

namespace ScriptableObjects.Item
{
    [CreateAssetMenu(menuName = "ScriptableObjects/Item/Material Data")]
    public class MaterialData : ItemData
    {
    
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
