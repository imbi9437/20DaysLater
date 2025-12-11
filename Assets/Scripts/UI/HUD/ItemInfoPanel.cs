using System;
using Interface;
using Item.Instance;
using Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.HUD
{
    public class ItemInfoPanel : MonoBehaviour, IContent
    {
        [SerializeField] private Toggle toggle;
        [SerializeField] private Image iconImage;
        [SerializeField] private TMP_Text infoText;
        
        public Toggle Toggle => toggle;
        
        public void SetItemInfo(ItemInstance itemInstance)
        {
            bool isNoData = itemInstance == null || itemInstance.itemData == null;

            iconImage.enabled = !isNoData;
            infoText.enabled = !isNoData;
            
            if (isNoData) return;
            
            iconImage.sprite = itemInstance.itemData.itemIcon;
            infoText.text = itemInstance.GetItemCount();
        }

        public void UpdateContent<T>(T data)
        {
            
        }
    }
}
