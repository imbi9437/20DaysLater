using System;
using System.Collections.Generic;
using ScriptableObjects.Item;
using UnityEngine;

namespace Manager
{
    public class BuildSystem : MonoSingleton<BuildSystem>
    {
        [SerializeField] private GameObject hologramPrefab;
        
        private GameObject hologram;
        private MeshFilter hologramMesh;
        
        private HashSet<Vector3Int> map;
        private Mesh _cachedMesh;

        protected override void Awake()
        {
            base.Awake();
            map = new HashSet<Vector3Int>();
            
            hologram = Instantiate(hologramPrefab);
            hologramMesh = hologram.GetComponent<MeshFilter>();
            hologram.SetActive(false);
        }   //초기화

        public void ShowHologram(Mesh mesh, Vector3 pos)
        {
            hologram.SetActive(true);
            hologram.transform.position = pos;
            hologramMesh.sharedMesh = mesh;
        }   //홀로그램 표기
        
        public void HideHologram()
        {
            hologram.SetActive(false);
        }   //홀로그램 제거

        public bool RegisterMap(Vector3Int pos)
        {
            return map.Add(pos);
        }   //건축 데이터 저장

        public bool UnregisterMap(Vector3Int pos)
        {
            return map.Remove(pos);
        }   //건축 데이터 제거
    }
}
