using Character.Player;
using Interface;
using Item.Instance;
using Manager;
using ScriptableObjects.Audio;
using ScriptableObjects.Item;
using UnityEngine;

namespace Item.Object
{
    public class RangeWeaponObject : ItemObject
    {   
        private Collider[] target = new Collider[32];
        
        private RangedWeaponInstance rangedInstance;
        private RangeWeaponData rangeData;
        private bool isAiming;
        private bool isReload;

        [SerializeField] private Transform handIk;
        [SerializeField] private ParticleSystem[] particle;
        
        public Transform IK => handPos;

        public override void Init(ItemInstance itemInstance, bool isWorld = false)
        {
            base.Init(itemInstance,isWorld);
            
            rangedInstance = itemInstance as RangedWeaponInstance;
            rangedInstance.TryGetData(out rangeData);
        }

        public override void PrimaryAction(PlayerItemController player, bool isContinue)
        {
            player.SetAimIk(isContinue ? 1f : 0f);
            base.PrimaryAction(player,isContinue);
            
            if (isReload) return;
            if (isContinue == false) return;
            if (isAiming == false) return;
            if (rangedInstance == null) return;
            if (rangedInstance.CanUse() == false) return;
            if (rangedInstance.ammoCount <= 0) return;
            rangedInstance.ResetCoolDown();
            rangedInstance.ammoCount--;
            
            //급하니까 하드 코딩
            var ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            int layer = ~(1 << LayerMask.NameToLayer("Player"));
            
            isAiming = false;
            player.SetAnimationClip(0, rangeData.useAnimations[0]);
            player.SetAnimation(Character.Player.Player.Default, true);
            SoundPlayManager.CreateSound(20f,transform.position);
            if (rangeData.SoundType != SoundType.Explosion)
                AudioManager.Instance.Play(rangeData.SoundType, transform.position);

            foreach (var p in particle)
            {
                p.Play();
            }
            
            EventBus.Instance.OnChangeCurItemInfo?.Invoke(rangedInstance);
            if (Physics.Raycast(ray, out var hit, 200f, layer) == false) return;
            
            if (rangeData.isSplash == false)
            {
                if (hit.collider.transform.TryGetComponent(out IHitable hitable))
                {
                    hitable.Hit(rangeData.damage);
                }
            }
            else if (rangeData.attackType == AttackType.Throw)
            {
                AudioManager.Instance.Play(rangeData.SoundType, hit.point);
                Physics.OverlapSphereNonAlloc(hit.point, rangeData.splashRadius, target, layer);

                foreach (var col in target)
                {
                    if (col == null) continue;
                    if (col.TryGetComponent(out IHitable hitable) == false) continue;
                    
                    hitable.Hit(rangeData.damage);
                }
            }
            else
            {
                var hits = Physics.SphereCastAll(ray, rangeData.splashRadius,30f,layer);

                foreach (var raycastHit in hits)
                {
                    raycastHit.collider.TryGetComponent(out IHitable hitable);
                    hitable?.Hit(rangeData.damage);
                }
            }
            
        }

        public override void SecondaryAction(PlayerItemController player, bool isContinue)
        {
            player.SetAimIk(isContinue ? 1f : 0f);
            isAiming = isContinue;
            player.SetAnimationClip(1, rangeData.useAnimations[1]);
            player.SetAnimation(Character.Player.Player.Secondary, isAiming);
        }

        public override void Reload(PlayerItemController player)
        {
            int reduceCount = rangeData.maxAmmo - rangedInstance.ammoCount;
            bool exist = DataManager.Instance.TryGetItemInstance(rangeData.ammoData ,out var ammo);

            if (exist == false) return;
            if (reduceCount <= 0) return;

            if (reduceCount >= ammo.count)
            {
                rangedInstance.ammoCount += ammo.count;
                DataManager.Instance.RemoveItem(ammo);
            }
            else
            {
                rangedInstance.ammoCount = rangeData.maxAmmo;
                ammo.count -= reduceCount;
            }
            player.SetAnimationClip(2, rangeData.useAnimations[2]);
            player.SetAnimation(Character.Player.Player.Reload, null);
            
            EventBus.Instance.OnChangeCurItemInfo?.Invoke(rangedInstance);
        }
    }
}
