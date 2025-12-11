using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Extensions;
using Interface;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UI
{
    public enum Axis
    {
        Horizontal,
        Vertical,
    }

    [RequireComponent(typeof(RectTransform))]
    public class LoopScroll : MonoBehaviour
    {
        [SerializeField] private Axis axis;
        [SerializeField] private float space;
        [SerializeField] private bool isResizingSquare;

        private RectTransform _rectTransform;
        private List<RectTransform> _child = new();
        private Dictionary<RectTransform, int> indexMap = new();

        private IList _data;

        private Sequence _sequence;

        private Vector2[] posMap;
        private Vector2 size;

        private int count;
        private int index;
        
        public int CurrentIndex => index;

        public void Initialize()
        {
            _rectTransform = (RectTransform)transform;
            BuildChildren();
            ComputeLayout();
        }

        public void MovePrev() => Move(false);
        public void MoveNext() => Move(true);

        private void BuildChildren()
        {
            _child.Clear();
            indexMap.Clear();

            foreach (Transform child in transform)
            {
                if (child is not RectTransform rt) continue;
                if (rt.TryGetComponent(out IContent _) == false) continue;
                _child.Add(rt);
            }
        }

        private void ComputeLayout()
        {
            if (_rectTransform == null) return;

            float sizeValue = axis == Axis.Horizontal ? _rectTransform.rect.width : _rectTransform.rect.height;
            size = new Vector2(sizeValue, sizeValue);

            if (isResizingSquare)
            {
                foreach (RectTransform child in _child)
                {
                    child.sizeDelta = size;
                }
            }

            if (_child.Count <= 0) return;

            int center = _child.Count / 2;
            float step = axis == Axis.Horizontal ? size.x + space : size.y + space;

            posMap = new Vector2[_child.Count];

            for (int i = 0; i < _child.Count; i++)
            {
                float mul = i - center;
                float x = axis == Axis.Horizontal ? mul * step : 0;
                float y = axis == Axis.Vertical ? mul * step : 0;

                posMap[i] = new Vector2(x, y);
                _child[i].anchoredPosition = posMap[i];
            }
        }

        private void Move(bool isNext)
        {
            if (_child.Count <= 0 || count <= 1 || indexMap.Count != _child.Count) return;

            if (_sequence.IsActive()) _sequence.Kill();
            _sequence = DOTween.Sequence();

            var recycle = isNext ? _child[0] : _child[^1];

            _child.Remove(recycle);
            if (isNext) _child.Add(recycle);
            else _child.Insert(0, recycle);

            ReBind(recycle, isNext);

            index += isNext ? 1 : -1;
            index = index.GetModulo(count);

            for (int i = 0; i < _child.Count; i++)
            {
                float time = 1f;
                if (isNext && i == _child.Count - 1) time = 0f;
                else if (isNext == false && i == 0) time = 0f;

                _sequence.Join(_child[i].DOAnchorPos(posMap[i], time));
            }
        }

        private void ReBind(RectTransform child, bool isLeft)
        {
            int value = indexMap[child];
            value += isLeft ? _child.Count : -_child.Count;
            value = value.GetModulo(count);

            indexMap[child] = value;

            DispatchUpdate(child, value);
        }

        public void ReBindAll<T>(List<T> list, int curIndex)
        {
            _data = list;
            int center = _child.Count / 2;

            index = curIndex;
            count = _data.Count;

            for (int i = 0; i < _child.Count; i++)
            {
                int value = curIndex + (i - center);
                value = value == 0 ? 0 : value.GetModulo(count);
                indexMap[_child[i]] = value;
                
                DispatchUpdate(_child[i], value);
            }
        }

        private void DispatchUpdate(RectTransform rect, int indexValue)
        {
            ExecuteEvents.Execute<IContent>(rect.gameObject, null, (c, d) =>
            {
                if (_data != null && indexValue >= 0 && indexValue < _data.Count)
                    c.UpdateContent(_data[indexValue]);
                else c.UpdateContent(indexValue);
            });
        }
    }
}