using UnityEngine;

namespace Interface
{
    public interface IHitable
    {
        public float Hp { get; }
        public void Hit(float damage);
    }
}
