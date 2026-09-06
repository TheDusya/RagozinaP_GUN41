using UnityEngine;

namespace Assets.Scripts.Utilities
{
    public interface IPoolObject<T>
        where T : Component
    {
        public T Element { get; set; }
        public int ID { get; set; }
    }
}
