using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Utilities.Buses;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Player
{
    public class EquipmentController : MonoBehaviour
    {
        [Inject]
        PlayerSignalBus _signalBus;
        [Inject]
        UISignalBus _UISignalBus;
        [Inject]
        EquippableStorage _storage;
        [SerializeField]
        EquipmentSocket _equipmentSocket;
        Equippable _currentEquippable;
        public Equippable CurrentEquippable { get => _currentEquippable; }

        public void OnEnable()
        {
            _signalBus.Equip += Equip;
            _signalBus.Unequip += Unequip;
        }

        private void Equip(Item item)
        {
            var equippable = _storage.GetEquippable(item.EntityType);
            _currentEquippable = equippable;
            _currentEquippable.gameObject.SetActive(true);
            PhysicallyEquip();
        }

        private void PhysicallyEquip()
        {
            Transform handle = _currentEquippable.Handle;
            if (handle != null)
            {
                Vector3 positionOffset = _equipmentSocket.transform.position - handle.position;
                Quaternion rotationOffset = _equipmentSocket.transform.rotation * Quaternion.Inverse(handle.rotation);
                _currentEquippable.transform.SetPositionAndRotation(_currentEquippable.transform.position + positionOffset,
                                                                rotationOffset * _currentEquippable.transform.rotation);
            }
            else
                Debug.LogError("No handle found!");
            _currentEquippable.transform.SetParent(_equipmentSocket.transform);
        }

        private void DisableEquippable()
        {
            if (_currentEquippable == null)
                return;
            Destroy(_currentEquippable.gameObject);
            _currentEquippable = null;
        }

        private void Unequip()
        {
            if (_currentEquippable == null)
                return;
            _currentEquippable.gameObject.SetActive(false); //TODO: pool?
            _currentEquippable = null;
            _UISignalBus.OnUIUnequip(); //TODO: fix this horror
        }
        public void OnDisable()
        {
            _signalBus.Equip -= Equip;
            _signalBus.Unequip -= Unequip;
            DisableEquippable();
        }
    }
}
