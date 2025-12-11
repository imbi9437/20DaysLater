using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Manager;
using ScriptableObjects.Audio;
using SoundPlay;
using UnityEngine;
using UnityEngine.UI;

namespace SceneOrigin
{
    public class LoadSceneController : MonoBehaviour
    {
        [SerializeField] private Slider loadingSlider;

        [SerializeField] private float delay;

        private TweenerCore<float, float, FloatOptions> tween;

        private SoundObject bgmObject;
        
        private void Start()
        {
            SceneController.LoadActiveTarget(delay);
            
            loadingSlider.value = 0f;
            tween = DOTween.To(() => loadingSlider.value, x => loadingSlider.value = x, 1, delay).SetEase(Ease.Linear);
            tween.SetAutoKill(true);
            
            bgmObject = AudioManager.Instance.Play(SoundType.LoadingBGM, Vector3.zero);
        }

        private void OnDestroy()
        {
            if (tween.IsActive()) tween.Kill();
            
            bgmObject?.Stop();
        }
    }
}
