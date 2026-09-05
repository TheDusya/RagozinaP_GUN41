using Assets.Scripts.Parameters;
using System.Transactions;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Instruments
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
        public abstract void Equip(Character wielder);
        public void MakeSound(AudioClip clip)
        {
            //audioManager.
        }
    }
}
