using System;
using Item.Instance;
using UnityEngine;

namespace Manager
{
    public class EventBus : MonoSingleton<EventBus>
    {
        public Action<Vector2> OnMove;
        public Action<bool> OnSprint;
        public Action<bool> OnCrouch;
        
        public Action<ChangeValue<float>> OnChangeStamina;
        public Action<ChangeValue<float>> OnChangeHp;
        public Action<ChangeValue<float>> OnChangeHunger;
        public Action<ChangeValue<float>> OnChangeThirst;
        public Action OnDie;

        public Action<int, ItemInstance> OnChangeSlotIndex;
        public Action<int, ItemInstance> OnChangeSlotItem;

        public Action<ItemInstance> OnChangeCurItemInfo;

        public Action OnCancel;
        public Action OnEnter;
        public Action OnTab;
        public Action OnPrev;
        public Action OnNext;
        
        public Action<bool> OnToggledTab;
        public Action<bool> OnInteracting;

        public Action<int> OnNumInput;

        public Action OnReload;
        
        public Action OnPrimary;
        public Action<bool> OnPrimaryContinue;
        
        public Action OnSecondary;
        public Action<bool> OnSecondaryContinue;
    }

    public struct ChangeValue<T>
    {
        public T prev;
        public T current;

        public ChangeValue(T prev, T current)
        {
            this.prev = prev;
            this.current = current;
        }
    }
}
