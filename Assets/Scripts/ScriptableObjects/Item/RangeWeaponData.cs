using System;
using System.Collections.Generic;
using ScriptableObjects.Audio;
using UnityEngine;

namespace ScriptableObjects.Item
{
    [CreateAssetMenu(menuName = "ScriptableObjects/Item/Ranged Weapon Data")]
    public class RangeWeaponData : WeaponData
    {
        public int maxAmmo;
        public MaterialData ammoData;

        public SoundType SoundType;
        
        #if UNITY_EDITOR
        
        protected override void SetDataParam()
        {
            itemType = ItemType.RangeWeapon;
            attackType = AttackType.Ranged;
            hand = Hand.Right;
            itemTags = new List<string>() { $"{itemType}" , $"{attackType}"};
            itemRarity = 0;

            isUnique = true;
            isStackable = false;
            coolDownTime = 0;
            
            randomCount = new Vector2Int(1, 1);
        }

        private void OnValidate()
        {
            if (itemTags.Count >= 2)
            {
                itemTags[0] = $"{itemType}";
                itemTags[1] = $"{attackType}";
            }
        }

#endif
    }
}
