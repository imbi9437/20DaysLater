using System;
using System.Linq;
using DG.Tweening;
using Extensions;
using Item;
using Item.Instance;
using Item.Object;
using Manager;
using RootMotion.FinalIK;
using ScriptableObjects.Item;
using UnityEngine;

namespace Character.Player
{
    public class PlayerItemController : MonoBehaviour
    {
        private Animator _animator;
        private AnimatorOverrideController _controller;
        private int _bodyLayer;
        
        private Sequence _layerSequence;
        private float _layerWeight;
        
        private ItemObject _curItem;
        private ItemObject _cacheItem;

        [SerializeField] private AnimationClip[] swapClip;
        
        [SerializeField] private string[] overrideName;
        
        [Space(10f)]
        [SerializeField] private Transform leftHand;
        [SerializeField] private Transform rightHand;
        
        [SerializeField] private Pocket[] pockets;
        
        [SerializeField] private AimIK aimIK;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _controller = _animator.runtimeAnimatorController as AnimatorOverrideController;
            _bodyLayer = _animator.GetLayerIndex("BodyLayer");
            
            if (pockets.Length != Inventory.QuickSlotCount) Debug.LogError("Pockets count is not equal to QuickSlotCount");
        }

        private void OnEnable()
        {
            EventBus.Instance.OnChangeSlotIndex += ChangeCurItem;
            EventBus.Instance.OnChangeSlotItem += ChangeSlotItem;

            EventBus.Instance.OnPrimary += ItemPrimary;
            EventBus.Instance.OnPrimaryContinue += ItemPrimaryContinue;
            
            EventBus.Instance.OnSecondary += ItemSecondary;
            EventBus.Instance.OnSecondaryContinue += ItemSecondaryContinue;
            
            EventBus.Instance.OnReload += ItemReload;
        }
        
        private void OnDisable()
        {
            EventBus.Instance.OnChangeSlotIndex -= ChangeCurItem;
            EventBus.Instance.OnChangeSlotItem -= ChangeSlotItem;
            
            EventBus.Instance.OnPrimary -= ItemPrimary;
            EventBus.Instance.OnPrimaryContinue -= ItemPrimaryContinue;
            
            EventBus.Instance.OnSecondary -= ItemSecondary;
            EventBus.Instance.OnSecondaryContinue -= ItemSecondaryContinue;
            
            EventBus.Instance.OnReload -= ItemReload;
        }

        private void ItemPrimary() => _curItem?.PrimaryAction(this);
        private void ItemPrimaryContinue(bool isContinue) => _curItem?.PrimaryAction(this, isContinue);

        private void ItemSecondary() => _curItem?.SecondaryAction(this);
        private void ItemSecondaryContinue(bool isContinue) => _curItem?.SecondaryAction(this, isContinue);

        private void ItemReload() => _curItem?.Reload(this);
        
        
        private void SetLayerWeight(bool isOn)
        {
            if (_layerSequence.IsActive()) _layerSequence.Kill();
            _layerSequence = DOTween.Sequence();

            var tween = DOTween.To(() => _layerWeight, x => _layerWeight = x, isOn ? 1f : 0f, 0.2f);
            tween.SetEase(Ease.Linear).onUpdate += () => _animator.SetLayerWeight(_bodyLayer, _layerWeight);

            _layerSequence.Join(tween);
        }
        
        private void ChangeSlotItem(int index, ItemInstance itemInstance)
        {
            var pocket = pockets[index];
            bool isCurIndex = pocket.child && pocket.child == _curItem;

            if (itemInstance == null && pocket.child == null) return;

            
            if (itemInstance == null)
            {
                if (isCurIndex) TakeOffHand();
                Destroy(pocket.child.gameObject);
                pocket.child = null;
                return;
            }
            
            var parent = isCurIndex == false ? pocket.parent : (itemInstance.itemData.hand == Hand.Left ? leftHand : rightHand);
            
            if (isCurIndex) Destroy(_curItem.gameObject);
            else if (pocket.child != null) Destroy(pocket.child.gameObject);
            
            var obj = Instantiate(itemInstance.itemData.itemPrefab, parent);
            
            pocket.child = obj.GetComponent<ItemObject>();
            if (isCurIndex) _curItem = pocket.child;
            pocket.child.Init(itemInstance);
            
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localRotation = Quaternion.identity;
        }
        private void ChangeCurItem(int index, ItemInstance instance)
        {
            bool isTakeOff = _curItem != null;
            bool isNewTakeOn = instance != null;
            
            if (isTakeOff == false && isNewTakeOn == false) return;

            if (isTakeOff) _controller["TakeOff"] = _curItem.GetData().swapAnimation;
            if (isNewTakeOn) _controller["TakeOn"] = instance.itemData.swapAnimation;
                
            if (isNewTakeOn) SetLayerWeight(true);

            _animator.SetTrigger(isTakeOff ? Player.TakeOff : Player.TakeOn);
            _animator.SetBool(Player.HasNext, isNewTakeOn);

            _cacheItem = pockets[index].child;
        }

        public void TakeOffHand()
        {
            if (_curItem == null) return;
            
            var pocket = pockets.FirstOrDefault(p => p.child == _curItem);
            if (pocket == null) return;
            
            pocket.child.transform.SetParent(pocket.parent);
            pocket.child.transform.localPosition = Vector3.zero;
            pocket.child.transform.localRotation = Quaternion.identity;
            _curItem = null;
            
            if (_cacheItem == null) SetLayerWeight(false);
        }
        public void TakeOnHand()
        {
            if (_cacheItem == null) return;
            
            _curItem = _cacheItem;
            _cacheItem = null;
            
            var hand = _curItem.GetData().hand == Hand.Left ? leftHand : rightHand;
            _curItem.transform.SetParent(hand);
            _curItem.SetHandPos();

            if (_curItem is RangeWeaponObject obj) SetAimIk(obj.IK);
            
            SetLayerWeight(true);
            _controller["BodyIdle"] = _curItem.GetData().idleAnimation;
        }

        public void SetAnimationClip(int index, AnimationClip clip)
        {
            _controller[overrideName[index]] = clip;
        }
        public void SetAnimation(int id, object param)
        {
            switch (param)
            {
                case bool b:
                    _animator.SetBool(id, b);
                    break;
                case float f:
                    _animator.SetFloat(id, f);
                    break;
                case int i:
                    _animator.SetInteger(id, i);
                    break;
                default:
                    _animator.SetTrigger(id);
                    break;
            }
        }

        private void SetAimIk(Transform target) => aimIK.solver.transform = target;
        public void SetAimIk(float weight) => aimIK.solver.IKPositionWeight = weight;
    }

    [Serializable]
    public class Pocket
    {
        public ItemType itemType;
        public Transform parent;
        public ItemObject child;
    }
}
