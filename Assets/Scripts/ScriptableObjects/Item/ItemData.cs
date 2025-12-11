using System;
using System.Collections.Generic;
using UnityEngine;

namespace ScriptableObjects.Item
{
    public enum ItemType
    {
        None = 0,
        MeleeWeapon,
        RangeWeapon,
        Consumable,
        Tools,
        Materials,
    }

    public enum Hand { Left, Right }
    
    public abstract class ItemData : ScriptableObject
    {
        # region Default Params
        [Header("Default Params"), Space(3)]
        
        public int uid;
        public string itemName;
        [TextArea(5,5)]public string itemDescription;
        
        [Space(10)]
        # endregion

        #region Data Params
        [Header("Data Params"), Space(3)]
        
        public ItemType itemType;
        public Hand hand;
        public List<string> itemTags;
        public int itemRarity;
        
        public bool isUnique;
        public bool isStackable;
        public float coolDownTime;

        public Vector2Int randomCount;
        
        [Space(10)]
        #endregion

        #region Scene Params
        [Header("Scene Params"), Space(3)]
        
        public Sprite itemIcon;
        public GameObject itemPrefab;
        
        public AnimationClip idleAnimation;
        public AnimationClip swapAnimation;
        public AnimationClip[] useAnimations;

        #endregion
        
        #if UNITY_EDITOR

        private void Reset()
        {
            SetDefaultParam();
            SetDataParam();
            SetSceneParam();
        }

        protected virtual void SetDefaultParam()
        {
            itemName = "New Item";
            itemDescription = "New Item Description";
        }

        protected virtual void SetDataParam()
        {
            itemType = ItemType.None;
            hand = Hand.Left;
            itemTags = new List<string>() { $"{itemType}" };
            itemRarity = 0;

            isUnique = false;
            isStackable = false;
            coolDownTime = 0;
            
            randomCount = new Vector2Int(1, 1);
        }

        protected virtual void SetSceneParam()
        {
            useAnimations = new AnimationClip[3];
        }
        
        #endif
    }
}
