using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Player
{
    public class PlayerBehaviourController : Character
    {
        private OilTank _oilTank;
        public Instrument _currentItem;

        [Inject]
        private void Inject(PlayerParameters _playerParameters, UIManager _UIManager)
        {
            _oilTank = new OilTank(_UIManager.OilBar, _playerParameters.MaxOil, _playerParameters.OilLossPerSec, _playerParameters.CheckOilEveryXSec);
        }

        private void Update()
        {
            if (!_oilTank.TryTick())
                Die();
        }

        private void EquipInstrument(GameObject instrumentPrefab)
        {
            _currentItem = Instantiate(instrumentPrefab).GetComponent<Instrument>();
            if (_currentItem == null)
            {
                Debug.LogError("Instrument Not Found!");
                return;
            }
            Transform handle = _currentItem.Handle;
            if (handle != null)
            {
                Vector3 positionOffset = _rightSocket.position - handle.position;
                Quaternion rotationOffset = _rightSocket.rotation * Quaternion.Inverse(handle.rotation);
                _currentItem.transform.SetPositionAndRotation(_currentItem.transform.position + positionOffset,
                                                                rotationOffset * _currentItem.transform.rotation);
            }
            else
                Debug.LogError("No handle found!");
            _currentItem.transform.SetParent(_rightSocket);
        }

        private void DisableInstrument()
        {
            if (_currentItem == null)
                return;
            Destroy(_currentItem.gameObject);
            _currentItem = null;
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
        public override void Fuel(float healingPower) => _oilTank.Fuel(healingPower);
    }
}
