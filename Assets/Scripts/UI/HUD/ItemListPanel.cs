using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace UI.HUD
{
    public class ItemListPanel : MonoBehaviour
    {
        [SerializeField] private Image highlight;
        
        [SerializeField] private Vector2 direction;
        [SerializeField] private RectTransform rectTransform;
        
        private Vector2 WideVector => new(Mathf.Abs(direction.y), Mathf.Abs(direction.x));

        private Sequence _sequence;
        
        private Vector2 _defaultSize;
        private bool _isInitialized;

        private int indexCount;
        private int centerIndex;
        private float[] posTable;

        private List<ItemInfoPanel> infoPanels;

        public bool horizontal;
        public bool vertical;

        public float space;

        public int maxIndex;
        public int currentIndex;
        
        
        #region Initializer
        
        public void Initialize()
        {
            if (_isInitialized) return;

            infoPanels = new List<ItemInfoPanel>();
            
            _defaultSize = new Vector2(rectTransform.rect.width, rectTransform.rect.height);
            
            foreach (RectTransform child in transform)
            {
                if (child == highlight.rectTransform) continue;
                if (child.TryGetComponent(out ItemInfoPanel panel) == false) continue;
                
                infoPanels.Add(panel);
            }
            
            CalculatePosTable();
            InitChildSizeAndPos();
            
            _isInitialized = true;
        }
        private void InitChildSizeAndPos()
        {
            highlight.rectTransform.sizeDelta = _defaultSize + Vector2.one * 26f;
            
            Vector2 dir = horizontal && vertical == false ? Vector2.right : Vector2.up;

            IEnumerator enumerator = posTable.GetEnumerator();

            foreach (var panel in infoPanels)
            {
                if (enumerator.MoveNext() == false) break;
                
                float distance = (float)enumerator.Current;
                ((RectTransform)panel.transform).anchoredPosition = dir * distance;
            }
        }
        private void CalculatePosTable()
        {
            indexCount = infoPanels.Count;
            centerIndex = indexCount / 2;
            posTable = new float[indexCount];
            
            float cellSize = horizontal && vertical == false ? _defaultSize.x : _defaultSize.y;
            
            for (int i = 0; i < posTable.Length; i++)
            {
                posTable[i] = (i - centerIndex) * (cellSize + space);
            }
        }
        
        #endregion
        
        public void ShowListPanel()
        {
            TogglePanel(true);
        
            if (_sequence.IsActive()) _sequence.Kill();
            _sequence = DOTween.Sequence();
        
            var moveTween = rectTransform.DOAnchorPos(_defaultSize.y * direction, 0.5f);
            var wideTween = rectTransform.DOSizeDelta(_defaultSize * 2 * WideVector, 0.5f);
        
            _sequence.Append(moveTween);
            _sequence.Append(wideTween);
            _sequence.SetEase(Ease.Linear);
        }
    
        public void CloseListPanel()
        {
            if (_sequence.IsActive()) _sequence.Kill();
            _sequence = DOTween.Sequence();
        
            var wideTween = rectTransform.DOSizeDelta(Vector2.zero, 0.5f);
            var moveTween = rectTransform.DOAnchorPos(Vector2.zero, 0.5f);
        
            _sequence.Append(wideTween);
            _sequence.Append(moveTween);
            _sequence.SetEase(Ease.Linear);
            _sequence.onComplete += () => TogglePanel(false);
        }

        public void MoveInfoPanel(bool isNext)
        {
            Vector2 dir = horizontal && vertical == false ? Vector2.right : Vector2.up;
            currentIndex += isNext ? 1 : -1;
            currentIndex %= indexCount;
        }

        private void TogglePanel(bool isActive)
        {
            gameObject.SetActive(isActive);
            highlight.enabled = isActive;
        }
    }
}
