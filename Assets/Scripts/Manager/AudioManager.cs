using System.Collections.Generic;
using System.Linq;
using ScriptableObjects.Audio;
using SoundPlay;
using UnityEngine;
using UnityEngine.Pool;

namespace Manager
{
    
    public class AudioManager : MonoSingleton<AudioManager>
    {
        public SoundObject audioObject;
        public List<SoundInfo> infos;
        
        private ObjectPool<SoundObject> _audioPool;

        private Transform _active;
        private Transform _inactive;

        protected override void Awake()
        {
            base.Awake();
            
            _active = new GameObject("Active").transform;
            _active.SetParent(transform);
            _active.gameObject.SetActive(true);
            
            _inactive = new GameObject("Inactive").transform;
            _inactive.SetParent(transform);
            _inactive.gameObject.SetActive(false);

            _audioPool = new ObjectPool<SoundObject>(Create, Get, Release, Destroy);
        }

        private SoundObject Create()
        {
            var obj = Instantiate(audioObject);
            obj.SetPool(_audioPool);
            return obj;
        }

        private void Get(SoundObject obj) => obj.transform.SetParent(_active);
        private void Release(SoundObject obj) => obj.transform.SetParent(_inactive);
        private void Destroy(SoundObject obj) => Destroy(obj.gameObject);

        public SoundObject Play(SoundType type, Vector3 pos)
        {
            var obj = _audioPool.Get();
            var info = infos.FirstOrDefault(i => i.soundType == type);
            obj.Init(info, pos);

            return obj;
        }
    }
}
