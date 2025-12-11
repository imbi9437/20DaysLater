using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Extensions;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Manager
{
    public enum SceneType
    {
        Title,
        Loading,
        Main,
        Ending
    }
    public class SceneController : MonoSingleton<SceneController>
    {
        private Dictionary<SceneType, int> _sceneDic;

        public static SceneType Target;
        
        protected override void Awake()
        {
            base.Awake();
            _sceneDic = new Dictionary<SceneType, int>();

            foreach (SceneType value in Enum.GetValues(typeof(SceneType)))
            {
                _sceneDic.TryAdd(value, (int)value);
            }
        }

        public static void LoadScene(SceneType type, float delay) => Instance.LoadSceneAsync(type, delay).Forget();
        public static void LoadScene(SceneType type) => Instance.LoadSceneAsync(type).Forget();
        public static void LoadActiveTarget(float delay) => Instance.ActiveTargetSceneAsync(delay).Forget();

        private async UniTaskVoid LoadSceneAsync(SceneType type)
        {
            Target = type;
            var operation = SceneManager.LoadSceneAsync(_sceneDic[SceneType.Loading]);
            operation.allowSceneActivation = false;
            
            await UniTask.WaitUntil(operation.WaitUntilLoadScene);
            operation.allowSceneActivation = true;
        }

        private async UniTaskVoid ActiveTargetSceneAsync(float delay)
        {
            var operation = SceneManager.LoadSceneAsync(_sceneDic[Target]);
            operation.allowSceneActivation = false;
        
            var loadingTask = UniTask.WaitUntil(operation.WaitUntilLoadScene);
            var delayTask = UniTask.Delay(TimeSpan.FromSeconds(delay));
        
            await UniTask.WhenAll(loadingTask, delayTask);
            operation.allowSceneActivation = true;
        }
        
        private async UniTaskVoid LoadSceneAsync(SceneType type, float delay)
        {
            var operation = SceneManager.LoadSceneAsync(_sceneDic[type]);
            operation.allowSceneActivation = false;
            
            var loadingTask = UniTask.WaitUntil(operation.WaitUntilLoadScene);
            var delayTask = UniTask.Delay(TimeSpan.FromSeconds(delay));
            
            await UniTask.WhenAll(loadingTask, delayTask);
            operation.allowSceneActivation = true;
        }
        
    }
}
