using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Extensions
{
    public static class NativeExtensions
    {
        public static void FisherYatesShuffle<T>(this IList<T> list, int count = -1)
        {
            if (list == null) return;
            if (list.Count <= 1) return;

            int loopCount = count <= 0 ? list.Count - 1 : Mathf.Min(count, list.Count - 1);
            
            for (int i = 0; i < loopCount; i++)
            {
                int index = Random.Range(i, list.Count);
                (list[i], list[index]) = (list[index], list[i]);
            }
        }
        
        public static int GetModulo(this int value, int mod)
        {
            return (value % mod + mod) % mod;
        }
    }
}