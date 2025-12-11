using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using ScriptableObjects.Audio;
using UnityEngine;
using UnityEngine.Pool;

namespace SoundPlay
{
    [RequireComponent(typeof(AudioSource))]
    public class SoundObject : MonoBehaviour
    {
        [SerializeField] private AudioSource audioSource;
        
        private ObjectPool<SoundObject> _soundPool;
        private CancellationTokenSource _cancellationTokenSource;

        public void Init(SoundInfo info, Vector3 pos)
        {
            transform.position = pos;
            
            audioSource.clip = info.clip;
            audioSource.loop = info.loop;
            audioSource.volume = info.volume;
            audioSource.spatialBlend = info.spatialBlend;

            if (info.loop == false)
            {
                _cancellationTokenSource = new CancellationTokenSource();
                WaitPlayEnd(_cancellationTokenSource.Token).Forget();
            }
            
            audioSource.Play();
        }
        
        public void SetPool(ObjectPool<SoundObject> pool) => _soundPool = pool;
        
        public void Stop() => Cancel();
        
        private async UniTaskVoid WaitPlayEnd(CancellationToken token)
        {
            await UniTask.WaitUntil(IsStoped, cancellationToken: token);
            _soundPool.Release(this);
        }

        private void Cancel()
        {
            _cancellationTokenSource?.Cancel();
            _cancellationTokenSource?.Dispose();
            _cancellationTokenSource = null;
            
            audioSource.Stop();
            _soundPool.Release(this);
        }
        private bool IsStoped() => audioSource.isPlaying == false;
        
        #if UNITY_EDITOR

        private void Reset()
        {
            audioSource = GetComponent<AudioSource>();
        }

        #endif
    }
}
