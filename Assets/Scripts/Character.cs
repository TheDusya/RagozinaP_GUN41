using Unity.VisualScripting;
using UnityEngine;

namespace Assets.Scripts
{
    public abstract class Character : DestructableGameObject
    {
        [SerializeField, AllowsNull]
        protected Transform _rightSocket;
        [SerializeField, AllowsNull]
        protected Transform _leftSocket;
        public float Speed { get; protected set; }

        public override abstract void Die();
    }
}
