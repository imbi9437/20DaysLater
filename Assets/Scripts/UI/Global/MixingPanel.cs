using System;
using System.Collections.Generic;
using DG.Tweening;
using Manager;
using ScriptableObjects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Global
{
    public class MixingPanel : GlobalPanel
    {
        public override GlobalUIType UIType => GlobalUIType.MixingPopup;

        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text nameText;

        private List<RecipeData> recipes;
        private int _index;

        public override void Show(object param, Action<object> callback)
        {
            gameObject.SetActive(true);

            recipes = DataManager.Instance.GetPossibleRecipes();
            _index = 0;

            ShowItem();

            if (recipes.Count > 0)
            {
                EventBus.Instance.OnPrev += ShowPrev;
                EventBus.Instance.OnNext += ShowNext;
                EventBus.Instance.OnEnter += MixItem;
            }


            if (_sequence.IsActive()) _sequence.Kill();
            _sequence = DOTween.Sequence();

            var tween = canvasGroup.DOFade(1, animationTime).SetEase(moveType);
            _sequence.Join(tween);
        }

        public override void Hide()
        {
            EventBus.Instance.OnPrev -= ShowPrev;
            EventBus.Instance.OnNext -= ShowNext;
            EventBus.Instance.OnEnter -= MixItem;

            if (_sequence.IsActive()) _sequence.Kill();
            _sequence = DOTween.Sequence();

            var tween = canvasGroup.DOFade(0, animationTime).SetEase(moveType);
            _sequence.Join(tween);
            _sequence.OnComplete(() => gameObject.SetActive(false));
        }

        private void ShowNext() => ChangeItem(true);
        private void ShowPrev() => ChangeItem(false);

        private void ChangeItem(bool isNext)
        {
            if (recipes.Count <= 1) return;

            if (isNext) _index++;
            else _index--;

            if (_index >= recipes.Count) _index = 0;
            if (_index < 0) _index = recipes.Count - 1;

            ShowItem();
        }

        private void ShowItem()
        {
            icon.enabled = recipes.Count > 0;
            nameText.enabled = recipes.Count > 0;

            if (recipes.Count <= 0) return;

            icon.sprite = recipes[_index].result.itemData.itemIcon;
            nameText.text = recipes[_index].result.itemData.itemName;
        }

        private void MixItem()
        {
            DataManager.Instance.MixItem(recipes[_index]);
            Hide();
        }
    }
}