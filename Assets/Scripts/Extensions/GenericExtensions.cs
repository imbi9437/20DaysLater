using UnityEngine;

namespace Extensions
{
    public static class GenericExtensions
    {
        private const float SceneProgressLimit = 0.9f;
    
        public static bool WaitUntilLoadScene(this AsyncOperation operation)
        {
            return operation.progress >= SceneProgressLimit;
        }
    }
}
