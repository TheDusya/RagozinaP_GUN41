using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Utilities;
using Assets.Scripts.Utilities.Buses;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Player
{
    public class PlayerBaseController : Character
    {
        private Equippable _currentItem;
        public Equippable CurrentItem { get => _currentItem; }
        private PlayerSignalBus _signalBus;

        [Inject]
        private void Inject(PlayerSignalBus signalBus)
        {
            _signalBus = signalBus;
        }

        private void OnEnable()
        {
            _signalBus.Die += Die;
        }
        public void Obtain(EntityType item, int number = 1) => _signalBus.OnObtain(item, number);
        public void Lose(EntityType item) => _signalBus.OnLose(item);
        public void Unequip() => _signalBus.OnUnequip();


        private void EquipInstrument(GameObject instrumentPrefab)
        {
            _currentItem = Instantiate(instrumentPrefab).GetComponent<Equippable>();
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

        public override void TakeDamage(float damage) => _signalBus.OnTakeDamage(damage);
        public void AddFuel(float healingPower) => _signalBus.OnAddFuel(healingPower);
        public override void Die()
        {
            throw new System.NotImplementedException();
        }
        public void OnDisable()
        {
            _signalBus.Die -= Die;
            DisableInstrument();
        }
    }
}
