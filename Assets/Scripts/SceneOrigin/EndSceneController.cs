using System;
using Manager;
using ScriptableObjects.Audio;
using SoundPlay;
using UnityEngine;

namespace SceneOrigin
{
    public class EndSceneController : MonoBehaviour
    {
        [SerializeField] private float delay;

        private float curDelay;
        
        private SoundObject endBGMObject;

        private void Start()
        {
            endBGMObject = AudioManager.Instance.Play(SoundType.EndingBGM, Vector3.zero);
        }

        private void Update()
        {
            curDelay += Time.deltaTime;
            if (delay >= curDelay) return;
            
            SceneController.LoadScene(SceneType.Title);
        }

        private void OnDestroy()
        {
            endBGMObject?.Stop();
        }
    }
}
