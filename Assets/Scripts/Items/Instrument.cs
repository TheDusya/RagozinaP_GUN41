using Assets.Scripts.Parameters;
using System;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Instruments.Instruments
{
    public abstract class Instrument : MonoBehaviour
    {
        [SerializeField]
        protected Transform _handle;
        [Inject]
        protected InstrumentParameters _weaponParameters;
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
