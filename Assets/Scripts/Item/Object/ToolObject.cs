using System;
using Character.Player;
using Interface;
using Item.Instance;
using Manager;
using ScriptableObjects.Item;
using UnityEngine;

namespace Item.Object
{
    [RequireComponent(typeof(Rigidbody))]
    public class ToolObject : ItemObject
    {
        [SerializeField] private Rigidbody _rigid;
        
        private ToolInstance toolInstance;
        private ToolData toolData;

        private bool isHoloActive;
        private Vector3Int _key;
        private Mesh mesh;
        
        public override void Init(ItemInstance itemInstance, bool isWorld = false)
        {
            base.Init(itemInstance, isWorld);
            
            toolInstance = itemInstance as ToolInstance;
            itemInstance.TryGetData(out toolData);
            
            mesh = toolData.itemPrefab.GetComponent<MeshFilter>().sharedMesh;
        }

        public override void PrimaryAction(PlayerItemController player)
        {
            if (isHoloActive == false) return;
            if (toolInstance.count <= 0) return;
            
            Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            if (Physics.Raycast(ray, out RaycastHit hit, 100f) == false) return;
            Vector3Int pos = Vector3Int.RoundToInt(hit.point);
            
            if (BuildSystem.Instance.RegisterMap(pos) == false) return;
            toolInstance.count--;
            var obj = Instantiate(toolData.itemPrefab, pos, Quaternion.identity);
            obj.TryGetComponent(out ToolObject tool);
            var instance = DataManager.Instance.CreateItem(toolData, 1);
            tool.Init(instance, true);
            tool.Batch();
            if (toolInstance.count <= 0)
            {
                BuildSystem.Instance.HideHologram();
                DataManager.Instance.RemoveItem(toolInstance);
            }
        }

        public override void SecondaryAction(PlayerItemController player, bool isContinue)
        {
            isHoloActive = isContinue;
            
            if (isHoloActive == false)
            {
                BuildSystem.Instance.HideHologram();
                return;
            }
            
            Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            if (Physics.Raycast(ray, out RaycastHit hit, 100f) == false) return;
            
            var pos = Vector3Int.RoundToInt(hit.point);
            
            BuildSystem.Instance.ShowHologram(mesh, pos);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out IHitable hitable) == false) return;
            hitable.Hit(toolData.effectValue);
            toolInstance.curDurability--;

            if (toolInstance.curDurability > 0) return;
            
            BuildSystem.Instance.UnregisterMap(_key);
            Destroy(gameObject);
        }

        private void Batch()
        {
            mainCollider.isTrigger = true;
            isActive = false;
        }
    }
}
