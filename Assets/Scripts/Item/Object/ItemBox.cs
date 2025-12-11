using System.Collections.Generic;
using EPOOutline;
using Interface;
using Item.Instance;
using Manager;
using UnityEngine;

namespace Item.Object
{
    [RequireComponent(typeof(Collider), typeof(Outlinable))]
    public class ItemBox : MonoBehaviour, IInteractable
    {
        public static Color ActiveColor = new Color(0.01f, 1f, 0.13f, 1f);
        public static Color InactiveColor = new Color(1f, .9f, 0.01f, 1f);
        
        private Outlinable _outlineAble;
        private Collider _collider;
        private List<ItemInstance> _items;

        [SerializeField] private List<string> tags;
        [SerializeField] private Vector2Int range;
        [SerializeField] private FilterType filterType;
        [SerializeField] private float regenDelay;
        
        private float _regenTimer;
        private bool isOpen = false;
        
        private void Awake()
        {
            _outlineAble = GetComponent<Outlinable>();
            _collider = GetComponent<Collider>();
            _items = new List<ItemInstance>();
            
            _regenTimer = regenDelay;
            
            _outlineAble.RenderStyle = RenderStyle.FrontBack;
            _outlineAble.BackParameters.Enabled = false;
        }

        private void Update()
        {
            bool isInteractable = _items.Count > 0 || _regenTimer > regenDelay;
            
            if (isInteractable == false)
                _regenTimer += Time.deltaTime;

            _outlineAble.FrontParameters.Color = isInteractable ? ActiveColor : InactiveColor;
        }

        public void HoveredEnter()
        {
            if (isOpen) return;
            GlobalUIManager.Instance.Show(GlobalUIType.HoldPopup, null, OpenBox);
        }

        public void HoveredExit()
        {
            if (isOpen) GlobalUIManager.Instance.Hide(GlobalUIType.LootingPopup);
            
            GlobalUIManager.Instance.Hide(GlobalUIType.HoldPopup);
        }

        public void Interact(IInteractor interactor) { }

        private void OpenBox(object param)
        {
            if (_items.Count <= 0 && _regenTimer < regenDelay) return;
            
            isOpen = true;

            if (_items.Count <= 0 && _regenTimer >= regenDelay)
            {
                DataManager.Instance.CreateItems(tags, range, filterType, _items);
                _regenTimer = 0;
            }
            
            GlobalUIManager.Instance.Hide(GlobalUIType.HoldPopup);
            GlobalUIManager.Instance.Show(GlobalUIType.LootingPopup, _items, CloseBox);
        }

        private void CloseBox(object param)
        {
            isOpen = false;
        }
    }
}
