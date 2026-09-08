using UnityEngine;

namespace Assets.Scripts.Parameters
{
    public abstract class NPCParameters : ScriptableObject
    {
        [SerializeField]
        private float _speed;
        public float Speed { get => _speed; }

        [SerializeField]
        private float _strikePower;
        public float StrikePower { get => _strikePower; }

    }
}
