using UnityEngine;

namespace SoundPlay
{
    public class SoundDampingObject : MonoBehaviour, IDampingSound
    {
        [Range(0,1f)]
        public float dampingValue;
    
        public float DampingValue => dampingValue;

    }
}
