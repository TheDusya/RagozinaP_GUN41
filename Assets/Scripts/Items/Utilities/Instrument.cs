using Assets.Scripts.Parameters;
using System;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Items.Utilities
{
    public abstract class Instrument : MonoBehaviour
    {
        [SerializeField]
        protected Transform _handle;
        //[Inject]
        //protected AudioManager _audioManager;
        public Transform Handle { get => _handle; }
        public void Equip(Character wielder)
        {
            throw new NotImplementedException();
        }
        public void MakeSound(AudioClip clip)
        {
            throw new NotImplementedException();
        }
    }
}
