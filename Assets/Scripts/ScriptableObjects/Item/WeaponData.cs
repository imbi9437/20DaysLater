using System.Collections.Generic;
using UnityEngine;

namespace ScriptableObjects.Item
{
    public enum AttackType
    {
        Melee,
        Ranged,
        Throw,
    }
    
    public abstract class WeaponData : ItemData
    {
        public AttackType attackType;
        
        public float damage;
        public bool isSplash;
        public float splashRadius;
    }
}
