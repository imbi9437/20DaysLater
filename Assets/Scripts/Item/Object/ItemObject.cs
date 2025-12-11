using System;
using Character.Player;
using EPOOutline;
using Interface;
using Item.Instance;
using Manager;
using ScriptableObjects.Item;
using UnityEngine;


namespace Item.Object
{
    [RequireComponent(typeof(Collider), typeof(Outlinable))]
    public abstract class ItemObject : MonoBehaviour, IInteractable
    {
        [SerializeField] protected Collider mainCollider;
        [SerializeField] private Outlinable outlineAble;
        [SerializeField] protected Transform handPos;

        private ItemInstance ItemInstance;

        protected bool isActive = true;

        public ItemData GetData() => ItemInstance.itemData;
        
        protected virtual void Awake()
        {
            if (mainCollider == null) mainCollider = GetComponent<Collider>();
            if (outlineAble == null) outlineAble = GetComponent<Outlinable>();
        }

        protected virtual void OnEnable()
        {
            outlineAble.enabled = false;
        }

        protected virtual void Update()
        {
            if (ItemInstance != null) ItemInstance.Tick();
        }

        public void ToggledWorldObject(bool isOn) => mainCollider.enabled = isOn;
        public void SetHandPos()
        {
            if (handPos == null) return;
            
            transform.localPosition = handPos.localPosition;
            transform.localRotation = handPos.localRotation;
        }
        public virtual void Init(ItemInstance itemInstance, bool isWorld = false)
        {
            ItemInstance = itemInstance;
            ToggledWorldObject(isWorld);
        }

        public virtual void PrimaryAction(PlayerItemController player) {}
        public virtual void SecondaryAction(PlayerItemController player) {}

        public virtual void PrimaryAction(PlayerItemController player, bool onClick)
        {
            if (onClick == false) player.SetAnimation(Character.Player.Player.Default, false);
        }

        public virtual void SecondaryAction(PlayerItemController player, bool onClick)
        {
            if (onClick == false) player.SetAnimation(Character.Player.Player.Secondary, false);
        }
        public virtual void Reload(PlayerItemController player) {}

        public void HoveredEnter()
        {
            if (isActive == false) return;
            
            outlineAble.enabled = true;
            
            GlobalUIManager.Instance.Show(GlobalUIType.ItemTooltip, ItemInstance);
        }
        public void HoveredExit()
        {
            if (isActive == false) return;
            
            outlineAble.enabled = false;
            GlobalUIManager.Instance.Hide(GlobalUIType.ItemTooltip);
        }
        public void Interact(IInteractor interactor)
        {
            if (isActive == false) return;
            
            DataManager.Instance.AddItem(ItemInstance, out bool isDestroy, out var swap);
            interactor.SelectInteractable = null;
            GlobalUIManager.Instance.Hide(GlobalUIType.ItemTooltip);
            
            if (swap != null) ItemInstance = swap;
            if (!isDestroy || gameObject == null) return;
            
            mainCollider.enabled = false;
            Destroy(gameObject);
        }

        private void Reset()
        {
            mainCollider = GetComponent<Collider>();
            outlineAble = GetComponent<Outlinable>();
            
            var hand = transform.Find("HandPos");
            
            if (hand != null) handPos = hand.transform;
            else handPos = new GameObject("HandPos").transform;
            handPos.SetParent(transform);
        }
    }
}
