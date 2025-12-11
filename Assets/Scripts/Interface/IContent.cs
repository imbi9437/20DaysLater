using UnityEngine.EventSystems;

namespace Interface
{
    public interface IContent : IEventSystemHandler
    {
        public void UpdateContent<T>(T data);
    }
}
