using System;
using Interface;
using Manager;
using UnityEngine;

namespace Character
{
    [RequireComponent(typeof(Animator),typeof(Collider))]
    public abstract class Character : MonoBehaviour, IHitable
    {
        protected Collider _collider;
        protected Animator _animator;

        protected float _hp;
        public virtual float Hp => _hp;
        protected EventBus EventBus => EventBus.Instance;
        
        protected virtual void Awake()
        {
            _collider = GetComponent<Collider>();
            _animator = GetComponent<Animator>();
        }
        
        public abstract void Hit(float damage);
    }
}
