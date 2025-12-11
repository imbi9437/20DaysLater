using System.Collections.Generic;
using SoundPlay;
using UnityEngine;

namespace Manager
{
    public class SoundPlayManager : MonoSingleton<SoundPlayManager>
    {
        private List<ICanHearing> hearingList;
        private RaycastHit[] hits;

        [SerializeField] LayerMask dampingLayer;
        [SerializeField] private int maxDampingCount;

        protected override void Awake()
        {
            base.Awake();

            hearingList = new List<ICanHearing>();
            hits = new RaycastHit[maxDampingCount];
        }

        public static void CreateSound(float volume, Vector3 curPos)
        {
            foreach (var hearing in Instance.hearingList)
            {
                float distance = Vector3.Distance(curPos, hearing.Position);

                if (distance > volume) continue;
                float dampingVolume = CalculateDamping(curPos, hearing.Position, volume);
                if (distance > dampingVolume) continue;
            
                hearing.Hearing(curPos);
            }
        }

        private static float CalculateDamping(Vector3 from, Vector3 to, float volume)
        {
            float finalVolume = volume;
            Vector3 dir = (to - from).normalized;
            float distance = Vector3.Distance(from, to);

            Ray r = new Ray(from, dir);

            int hitCount = Physics.RaycastNonAlloc(r, Instance.hits, distance, Instance.dampingLayer);
            if (hitCount > 0)
            {
                for (int i = 0; i < hitCount; i++)
                {
                    var hit = Instance.hits[i];
                    if (hit.transform.TryGetComponent(out IDampingSound dampingSound) == false) continue;

                    finalVolume *= 1 - Mathf.Clamp01(dampingSound.DampingValue);
                }
            }
        
            return finalVolume;
        }

        public static void RegisterHearing(ICanHearing hearing)
        {
            if (Instance.hearingList.Contains(hearing)) return;
            Instance.hearingList.Add(hearing);
        }

        public static void UnregisterHearing(ICanHearing hearing)
        {
            if (Instance.hearingList.Contains(hearing) == false) return;
            Instance.hearingList.Remove(hearing);
        }
    }
}