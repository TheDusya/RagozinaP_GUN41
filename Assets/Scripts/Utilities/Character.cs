using System;
using Unity.VisualScripting;
using UnityEngine;

namespace Assets.Scripts.Utilities
{
    public abstract class Character : MonoBehaviour
    {
        public abstract void Die();
        public abstract void TakeDamage(float damage);
    }
}
