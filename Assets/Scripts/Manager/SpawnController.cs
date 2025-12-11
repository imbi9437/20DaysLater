using System;
using System.Collections.Generic;
using System.Linq;
using Character.Player;
using Character.Zombie;
using Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Pool;

namespace Manager
{
    public class SpawnController : MonoSingleton<SpawnController>
    {
        public Zombie prefab;
        public Vector2 spawnDistance;
        public float interval;
        public int spawnCount;
        public int maxCount;
    
        private ObjectPool<Zombie> zombiePool;
        private ScheduledEvent spawnEvent;

        private Transform _inactive;
        private Transform _active;
        
        private List<Zombie> _zombieList = new List<Zombie>();

        protected override void Awake()
        {
            base.Awake();
            
            _inactive = new GameObject("Inactive").transform;
            _inactive.SetParent(transform);
            _inactive.gameObject.SetActive(false);
        
            _active = new GameObject("Active").transform;
            _active.SetParent(transform);
            _active.gameObject.SetActive(true);

            zombiePool = new ObjectPool<Zombie>(CreateZombie, Get, Release);
            
            spawnEvent = new ScheduledEvent(Spawn, null, interval, true);
            Scheduler.RegisterEvent(spawnEvent);
        }

        private void OnDestroy()
        {
            spawnEvent.isEnd = true;
        }


        private void Spawn(object param)
        {
            if (maxCount < _zombieList.Count)
            {
                int releaseCount = _zombieList.Count - maxCount;
                var zombies = _zombieList.OrderBy(s =>
                        Vector3.Distance(s.transform.position, Character.Player.Player.localPlayer.transform.position))
                    .Take(releaseCount);

                foreach (var zombie in zombies)
                {
                    zombiePool.Release(zombie);
                }
            }

            for (int i = 0; i < spawnCount; i++)
            {
                var obj = zombiePool.Get();

                Vector3 playerPos = Character.Player.Player.localPlayer.transform.position;
                Vector3 pos = playerPos.GetRandomNavmeshPos(spawnDistance.x, spawnDistance.y);
                
                obj.transform.position = pos;
            }
        }
        
        private Zombie CreateZombie()
        {
            var zom = Instantiate(prefab, Vector3.zero, Quaternion.identity);
            zom.transform.SetParent(_inactive);
            zom.InitPool(zombiePool);
            
            return zom;
        }
        private void Get(Zombie z)
        {
            z.transform.SetParent(_active);
            _zombieList.Add(z);
        }
        private void Release(Zombie z)
        {
            if (z == null) return;
            z.transform.SetParent(_inactive);
            _zombieList.Remove(z);
        }
    }
}
