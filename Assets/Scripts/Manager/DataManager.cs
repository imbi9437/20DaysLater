using System;
using System.Collections.Generic;
using ScriptableObjects.Item;

namespace Manager
{
    public partial class DataManager : MonoSingleton<DataManager>
    {
        private UserData _userData = new UserData();

        protected override void Awake()
        {
            base.Awake();
            
            Initialize();
        }

        private void Initialize()
        {
            InitUserData();
            
            InitInventory();
        }
    }
}
