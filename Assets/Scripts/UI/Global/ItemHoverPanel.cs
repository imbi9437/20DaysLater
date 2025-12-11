using System;
using DG.Tweening;
using Item.Instance;
using Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Global
{
    public class ItemHoverPanel : GlobalPanel
    {
        public override GlobalUIType UIType => GlobalUIType.ItemTooltip;
    
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text nameText;

        private float movement => ((RectTransform)transform).sizeDelta.x * 0.5f;
        
        public override void Show(object param, Action<object> callback)
        {
            if (param is not ItemInstance itemInstance) return;
        
            icon.sprite = itemInstance.itemData.itemIcon;
            nameText.text = itemInstance.itemData.itemName;
            gameObject.SetActive(true);
            
            if (_sequence.IsActive()) _sequence.Kill();
            _sequence = DOTween.Sequence();
            
            var rect = (RectTransform)transform;

            var tween = rect.DOAnchorPosX(-movement, animationTime).SetEase(moveType);
            _sequence.Join(tween);
        }

        public override void Hide()
        {
            if (_sequence.IsActive()) _sequence.Kill();
            _sequence = DOTween.Sequence();
            
            var rect = (RectTransform)transform;

            var tween = rect.DOAnchorPosX(movement, animationTime).SetEase(moveType);
            _sequence.Join(tween);
            _sequence.OnComplete(() => gameObject.SetActive(false));
        }
    }
}
