using System;
using System.Collections.Generic;
using Item.Instance;
using Manager;
using UnityEngine;
using UnityEngine.UI;

namespace UI.HUD
{
    [Serializable]
    public class QuickSlotControlElement
    {
        public ItemInfoPanel currentPanel;
        public ItemListPanel listPanel;
        public Sprite dPadDir;
    }
    
    public class QuickSlotControlHUD : MonoBehaviour
    {
        public Sprite dPadDefault;
        public Image dPadImage;
        
        public List<QuickSlotControlElement> ControlElements;

        private int curIndex = -1;
    
        private void OnEnable()
        {
            Initialize();
        }
        private void OnDisable()
        {
            EventBus.Instance.OnChangeSlotItem -= OnChangeSlot;
            
            EventBus.Instance.OnPrev -= ChangePrevItem;
            EventBus.Instance.OnNext -= ChangeNextItem;
        }

        private void Initialize()
        {
            for (int i = 0; i < ControlElements.Count; i++)
            {
                ControlElements[i].currentPanel.SetItemInfo(DataManager.Instance.QuickSlots[i]);
                
                ControlElements[i].listPanel.Initialize();
                ControlElements[i].listPanel.CloseListPanel();
            }
            
            dPadImage.sprite = dPadDefault;

            EventBus.Instance.OnChangeSlotItem += OnChangeSlot;
            EventBus.Instance.OnPrev += ChangePrevItem;
            EventBus.Instance.OnNext += ChangeNextItem;
        }

        private void ChangePrevItem() => DataManager.Instance.ChangeQuickSlotItem(curIndex, false);
        private void ChangeNextItem() => DataManager.Instance.ChangeQuickSlotItem(curIndex, true);

        public void Toggle(int index)
        {
            if (index == curIndex) return;

            if (curIndex >= 0)
            {
                //todo : 임시 비활성화 추후 다른 작업 완료 후 해당 부분 재작업
                //ControlElements[curIndex].listPanel.CloseListPanel();
                ControlElements[curIndex].currentPanel.Toggle.isOn = false;
            }
            
            curIndex = index;
            //todo : 임시 비활성화 추후 다른 작업 완료 후 해당 부분 재작업
            //ControlElements[curIndex].listPanel.ShowListPanel();
            ControlElements[curIndex].currentPanel.Toggle.isOn = true;
            dPadImage.sprite = ControlElements[curIndex].dPadDir;
        }
        
        private void OnChangeSlot(int index, ItemInstance itemInstance)
        {
            ControlElements[index].currentPanel.SetItemInfo(itemInstance);
        }
    }
}
