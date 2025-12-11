using Interface;
using Item.Instance;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Global
{
    public class ItemInfoDescPanel : MonoBehaviour, IContent
    {
        public Image itemImage;
        public TMP_Text itemName;
        public TMP_Text itemDesc;

        public void UpdateContent<T>(T data)
        {
            ItemInstance itemInstance = data as ItemInstance;
        
            SetItemInfo(itemInstance);
        }
    
        private void SetItemInfo(ItemInstance itemInstance)
        {
            bool isNoData = itemInstance == null || itemInstance.itemData == null;

            itemImage.enabled = !isNoData;
            itemName.enabled = !isNoData;
            itemDesc.enabled = !isNoData;
            
            if (isNoData) return;
            
            itemImage.sprite = itemInstance.itemData.itemIcon;
            itemName.text = itemInstance.itemData.itemName;
            itemDesc.text = itemInstance.itemData.itemDescription;
        }
    }
}