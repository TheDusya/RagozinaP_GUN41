using System;
using Unity.VisualScripting;
using UnityEngine;

namespace Assets.Scripts
{
    public abstract class Character : MonoBehaviour
    {
        [SerializeField, AllowsNull]
        protected Transform _rightSocket;
        [SerializeField, AllowsNull]
        protected Transform _leftSocket;
        public float Speed { get; protected set; }
        public abstract void Die();
        public abstract void TakeDamage(float damage);
        public abstract void AddFuel(float healingPower);
    }
}
