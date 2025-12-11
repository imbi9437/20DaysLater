using System;
using Manager;
using UnityEngine;

namespace UI.HUD
{
    public class HUDController : MonoBehaviour
    {
        public QuickSlotControlHUD quickSlotControlHUD;
        private bool isChangeSlot;

        private void Start()
        {
            quickSlotControlHUD.gameObject.SetActive(false);
            isChangeSlot = false;
            
            EventBus.Instance.OnToggledTab += ToggleChangeHUD;
            EventBus.Instance.OnNumInput += ChangeSlot;
        }

        

        private void OnDestroy()
        {
            EventBus.Instance.OnToggledTab -= ToggleChangeHUD;
            EventBus.Instance.OnNumInput -= ChangeSlot;
        }

        private void ToggleChangeHUD(bool isOn)
        {
            isChangeSlot = isOn;
            quickSlotControlHUD.gameObject.SetActive(isOn);
        }

        private void ChangeSlot(int index)
        {
            if (isChangeSlot) quickSlotControlHUD.Toggle(index-1);
            else DataManager.Instance.ChangeCurSlotIndex(index-1);
        }
    }
}
