using UnityEngine;

namespace SoundPlay
{
    public interface ICanHearing
    {
        public Vector3 Position { get; }
        public void Hearing(Vector3 soundPos);
    }
}
