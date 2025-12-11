using System;
using System.Linq;
using Item;
using Item.Instance;
using Manager;
using UnityEngine;
using UnityEngine.UI;

namespace UI.HUD
{
    public class ItemSlotHUD : MonoBehaviour
    {
        [SerializeField] private Toggle[] toggles;
        [SerializeField] private Image[] slotImage;

        private bool OpenTapPanel = false;
        
        private void OnEnable()
        {
            EventBus.Instance.OnChangeSlotIndex += SetSelectSlot;
            EventBus.Instance.OnChangeSlotItem += SetSlotIcon;
            
            Initialize();
        }
        private void OnDisable()
        {
            EventBus.Instance.OnChangeSlotIndex -= SetSelectSlot;
            EventBus.Instance.OnChangeSlotItem -= SetSlotIcon;
        }

        private void Initialize()
        {
            var quickSlotItems = DataManager.Instance.QuickSlots;
            
            for (int i = 0; i < slotImage.Length; i++)
            {
                slotImage[i].enabled = quickSlotItems[i] != null;
                if (quickSlotItems[i] == null) continue;
                slotImage[i].sprite = quickSlotItems[i].itemData.itemIcon;
            }
            
            
            int index = DataManager.Instance.GetSelectSlotIndex();
            
            foreach (var toggle in toggles.Where(t => t.isOn))
            {
                toggle.isOn = false;
            }
            
            if (index < 0 || index >= Inventory.QuickSlotCount) return;
            
            toggles[index].isOn = true;
        }
        private void SetSelectSlot(int index, ItemInstance itemInstance)
        {
            toggles[index].isOn = !toggles[index].isOn;
        }
        private void SetSlotIcon(int index, ItemInstance itemInstance)
        {
            slotImage[index].enabled = itemInstance != null;
            
            if (itemInstance == null) return;
            
            slotImage[index].sprite = itemInstance.itemData.itemIcon;
        }

        #if UNITY_EDITOR
        
        private void Reset()
        {
            toggles = GetComponentsInChildren<Toggle>();
            slotImage = new Image[toggles.Length];


            for (int i = 0; i < toggles.Length; i++)
            {
                slotImage[i] = toggles[i].transform.Find("Item/Icon").GetComponent<Image>();
            }
        }
        
        #endif
    }
}
