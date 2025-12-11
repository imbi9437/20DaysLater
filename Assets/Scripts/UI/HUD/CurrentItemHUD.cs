using System;
using Item.Instance;
using Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.HUD
{
    public class CurrentItemHUD : MonoBehaviour
    {
        public Image iconImage;
        public TMP_Text countText;
        private void OnEnable()
        {
            SetCurrentItemInfo(DataManager.Instance.GetSelectSlotItem());
            
            EventBus.Instance.OnChangeSlotIndex += ChangeQuickSlot;
            EventBus.Instance.OnChangeSlotItem += ChangeQuickSlotItem;
            EventBus.Instance.OnChangeCurItemInfo += SetCurrentItemInfo;
        }

        private void OnDisable()
        {
            EventBus.Instance.OnChangeSlotIndex -= ChangeQuickSlot;
            EventBus.Instance.OnChangeSlotItem -= ChangeQuickSlotItem;
            EventBus.Instance.OnChangeCurItemInfo -= SetCurrentItemInfo;
        }
        
        private void ChangeQuickSlot(int index, ItemInstance itemInstance) => SetCurrentItemInfo(itemInstance);
        private void ChangeQuickSlotItem(int index, ItemInstance itemInstance)
        {
            if (index != DataManager.Instance.GetSelectSlotIndex()) return;

            SetCurrentItemInfo(itemInstance);
        }

        private void SetCurrentItemInfo(ItemInstance itemInstance)
        {
            bool isNoData = itemInstance == null;
            
            iconImage.enabled = isNoData == false;
            countText.enabled = isNoData == false;

            if (isNoData) return;

            iconImage.sprite = itemInstance.itemData.itemIcon;
            countText.text = itemInstance.GetItemCount();
        }
    }
}
