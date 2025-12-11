using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Manager;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Global
{
    [RequireComponent(typeof(CanvasGroup))]
    public class HoldPopupPanel : GlobalPanel
    {
        public const float InputTime = 1.0f;
        public override GlobalUIType UIType => GlobalUIType.HoldPopup;
        
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Image fillImage;
        
        private float _curInputTime;
        private Action<object> _callback;
        private CancellationTokenSource _cts;

        public override void Show(object param, Action<object> callback)
        {
            _callback = callback;
            _curInputTime = 0;
            
            _cts = new CancellationTokenSource();
            WaitInputDelay(_cts.Token).Forget();
            
            EventBus.Instance.OnInteracting += InputCheck;
            
            //Dotween Animation
            if (_sequence.IsActive()) _sequence.Kill();
            _sequence = DOTween.Sequence();
            
            gameObject.SetActive(true);
            
            var tween = canvasGroup.DOFade(1, animationTime).SetEase(moveType);
            _sequence.Join(tween);

        }

        public override void Hide()
        {
            _callback = null;
            
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;
            
            EventBus.Instance.OnInteracting -= InputCheck;
            
            //Dotween Animation
            if (_sequence.IsActive()) _sequence.Kill();
            _sequence = DOTween.Sequence();
            
            var tween = canvasGroup.DOFade(0, animationTime).SetEase(moveType);
            _sequence.Join(tween);
            _sequence.OnComplete(() => gameObject.SetActive(false));
        }

        private void InputCheck(bool isInput)
        {
            if (isInput)
            {
                fillImage.fillAmount = _curInputTime / InputTime;
                _curInputTime += Time.deltaTime;
            }
            else
            {
                fillImage.fillAmount = _curInputTime / InputTime;
                _curInputTime = 0;
            }
        }

        private async UniTaskVoid WaitInputDelay(CancellationToken token)
        {
            await UniTask.WaitUntil(() => _curInputTime >= InputTime, cancellationToken: token);
            
            _callback?.Invoke(null);
        }
    }
}
