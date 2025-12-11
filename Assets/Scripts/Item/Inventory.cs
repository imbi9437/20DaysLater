using System;
using System.Collections.Generic;
using System.Linq;
using Extensions;
using Item.Instance;
using Manager;
using Newtonsoft.Json;

namespace Item
{
    [Serializable]
    public class Inventory
    {
        public const int QuickSlotCount = 4;
        
        public List<ItemInstance> items = new List<ItemInstance>();
        public ItemInstance[] quickSlots = new ItemInstance[QuickSlotCount];
        
        public int currentSlotIndex = -1;

        //퀵슬롯 필터링용 Json 저장 안되게끔 초기화 시 갱신 필요
        [JsonIgnore] public Dictionary<int, List<ItemInstance>> ItemGroups;
        [JsonIgnore] public Dictionary<int, int> QuickSlotIndex;
    }
}
