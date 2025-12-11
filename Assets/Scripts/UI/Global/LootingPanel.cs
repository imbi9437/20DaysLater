using System;
using System.Collections.Generic;
using DG.Tweening;
using Item.Instance;
using Manager;
using UnityEngine;

namespace UI.Global
{
    [RequireComponent(typeof(CanvasGroup))]
    public class LootingPanel : GlobalPanel
    {
        public override GlobalUIType UIType => GlobalUIType.LootingPopup;

        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private LoopScroll scroll;

        private List<ItemInstance> _items;
        private Action<object> _callback;
        
        public override void Initialize()
        {
            base.Initialize();
            scroll.Initialize();
        }

        public override void Show(object param, Action<object> callback)
        {
            if (param is not List<ItemInstance> list) return;
            
            _items = list;
            gameObject.SetActive(true);
            scroll.ReBindAll(list,0);
            _callback = callback;

            EventBus.Instance.OnPrev += scroll.MovePrev;
            EventBus.Instance.OnNext += scroll.MoveNext;
            EventBus.Instance.OnEnter += TakeItem;
            EventBus.Instance.OnCancel += Hide;
            
            if (_sequence.IsActive()) _sequence.Kill();
            _sequence = DOTween.Sequence();
            
            var tween = canvasGroup.DOFade(1, animationTime).SetEase(moveType);
            _sequence.Join(tween);
        }

        public override void Hide()
        {
            if (gameObject.activeSelf == false) return;
            
            _callback?.Invoke(null);
            
            EventBus.Instance.OnPrev -= scroll.MovePrev;
            EventBus.Instance.OnNext -= scroll.MoveNext;
            EventBus.Instance.OnEnter -= TakeItem;
            EventBus.Instance.OnCancel -= Hide;
            
            if (_sequence.IsActive()) _sequence.Kill();
            _sequence = DOTween.Sequence();
            
            var tween = canvasGroup.DOFade(0, animationTime).SetEase(moveType);
            _sequence.Join(tween);
            _sequence.OnComplete(() => gameObject.SetActive(false));
        }

        private void TakeItem()
        {
            DataManager.Instance.AddItem(_items[scroll.CurrentIndex], out _, out var swap);
            
            if (swap != null) _items[scroll.CurrentIndex] = swap;
            else _items.RemoveAt(scroll.CurrentIndex);

            if (_items.Count <= 0)
            {
                Hide();
                return;
            }
            
            int index = scroll.CurrentIndex;
            int nextIndex = index;
            if (nextIndex >= _items.Count) nextIndex--;
            
            scroll.ReBindAll(_items,nextIndex);
        }
    }
}
