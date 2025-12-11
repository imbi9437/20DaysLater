using System;
using Character.Player;
using Interface;
using Item.Instance;
using Manager;
using ScriptableObjects.Audio;
using ScriptableObjects.Item;
using UnityEngine;

namespace Item.Object
{
    public class MeleeWeaponObject : ItemObject
    {
        private Collider[] target = new Collider[8];
        
        private MeleeWeaponInstance meleeInstance;
        private MeleeWeaponData meleeData;

        public override void Init(ItemInstance itemInstance, bool isWorld = false)
        {
            base.Init(itemInstance, isWorld);
            meleeInstance = itemInstance as MeleeWeaponInstance;
            itemInstance.TryGetData(out meleeData);
        }

        public override void PrimaryAction(PlayerItemController player)
        {
            if (meleeInstance == null) return;
            if (meleeInstance.CanUse() == false) return;
        
            meleeInstance.ResetCoolDown();
        
            //급하니까 하드 코딩
            var center = player.GetComponent<CharacterController>().center + player.transform.position;
            var radius = player.GetComponent<CharacterController>().radius;
            var dir = player.transform.forward;
            dir.y = 0;

            var pos = center + dir * (radius + meleeData.splashRadius);
            Physics.OverlapSphereNonAlloc(pos, meleeData.splashRadius, target);
            
            foreach (var col in target)
            {
                if (col == null) continue;
                if (col.TryGetComponent(out IHitable hit) == false) continue;
                
                hit.Hit(meleeData.damage);
            }
        
            AudioManager.Instance.Play(SoundType.MeleeAttack, transform.position);
            player.SetAnimationClip(0, meleeData.useAnimations[0]);
            player.SetAnimation(Character.Player.Player.Default, true);
        }

        public override void SecondaryAction(PlayerItemController player)
        {
            if (meleeInstance == null) return;
            if (meleeInstance.CanUse() == false) return;
        
            meleeInstance.ResetCoolDown();
        
            //급하니까 하드 코딩
            var center = player.GetComponent<CharacterController>().center + player.transform.position;
            var radius = player.GetComponent<CharacterController>().radius;
            var dir = player.transform.forward;
            dir.y = 0;

            var pos = center + dir * (radius + meleeData.splashRadius);
            Physics.OverlapSphereNonAlloc(pos, meleeData.splashRadius, target);

            foreach (var col in target)
            {
                if (col == null) continue;
                if (col.TryGetComponent(out IHitable hit) == false) continue;
                
                hit.Hit(meleeData.damage);
            }

            AudioManager.Instance.Play(SoundType.MeleeAttack, transform.position);
            player.SetAnimationClip(1, meleeData.useAnimations[1]);
            player.SetAnimation(Character.Player.Player.Secondary, true);
        }
    }
}
