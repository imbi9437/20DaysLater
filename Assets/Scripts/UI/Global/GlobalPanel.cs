using System;
using DG.Tweening;
using Manager;
using UnityEngine;

namespace UI.Global
{
    public abstract class GlobalPanel : MonoBehaviour
    {
        public abstract GlobalUIType UIType { get; }

        [SerializeField] protected float animationTime = 0.5f;
        [SerializeField] protected Ease moveType;
        
        protected Sequence _sequence;

        public virtual void Initialize() => Hide();
        
        public abstract void Show(object param, Action<object> callback);
        public abstract void Hide();
    }
}
