using Assets.Scripts.Instruments;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Player
{
    public class PlayerBehaviourController : Character
    {
        [Inject]
        PlayerParameters _playerParameters; 
        public Instrument _currentInstrument;
        private float _maxOil;
        private float _oil;

        public override void SetParameters()
        {
            _health = _playerParameters.MaxHealth;
            _maxHealth = _playerParameters.MaxHealth;
            _oil = _playerParameters.MaxOil;
            _maxOil = _playerParameters.MaxOil;
        }

        public void RangedAttack()
        {

        }

        private void EquipInstrument(GameObject instrumentPrefab)
        {
            _currentInstrument = Instantiate(instrumentPrefab).GetComponent<Instrument>();
            if (_currentInstrument == null)
            {
                Debug.LogError("Instrument Not Found!");
                return;
            }
            Transform handle = _currentInstrument.Handle;
            if (handle != null)
            {
                Vector3 positionOffset = _rightSocket.position - handle.position;
                Quaternion rotationOffset = _rightSocket.rotation * Quaternion.Inverse(handle.rotation);
                _currentInstrument.transform.SetPositionAndRotation(_currentInstrument.transform.position + positionOffset,
                                                                rotationOffset * _currentInstrument.transform.rotation);
            }
            else
                Debug.LogError("No handle found!");
            _currentInstrument.transform.SetParent(_rightSocket);
        }

        private void DisableInstrument()
        {
            if (_currentInstrument == null)
                return;
            Destroy(_currentInstrument.gameObject);
            _currentInstrument = null;
        }

        public override void TakeDamage(float damage)
        {
            throw new System.NotImplementedException();
        }

        public override void Die()
        {
            throw new System.NotImplementedException();
        }
        public Weapon GetWeapon<Weapon>()
        {
            throw new System.NotImplementedException("GetWeaponOfType");
        }
        public void OnDisable()
        {
            DisableInstrument();
        }
    }
}
