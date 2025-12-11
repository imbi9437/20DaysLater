using System;
using System.Collections.Generic;
using UI.Global;

namespace Manager
{
    public enum GlobalUIType
    {
        ItemTooltip,
        HoldPopup,
        LootingPopup,
        MixingPopup,
    }
    
    public class GlobalUIManager : MonoSingleton<GlobalUIManager>
    {
        private Dictionary<GlobalUIType, GlobalPanel> panels;
        
        protected override void Awake()
        {
            base.Awake();
            
            panels = new Dictionary<GlobalUIType, GlobalPanel>();
            
            var child = GetComponentsInChildren<GlobalPanel>(true);

            foreach (var panel in child)
            {
                panels.TryAdd(panel.UIType, panel);
                panel.Initialize();
                panel.gameObject.SetActive(false);
            }
        }

        public void Show(GlobalUIType type, object param = null, Action<object> callback = null)
        {
            panels[type].Show(param, callback);
        }
        
        public void Hide(GlobalUIType type) => panels[type].Hide();

        public void CloseAll()
        {
            foreach (var panel in panels.Values)
            {
                panel.Hide();
            }
        }
    }
}
