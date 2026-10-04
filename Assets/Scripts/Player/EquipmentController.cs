using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Utilities.Buses;
using Unity.VisualScripting;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Player
{
    public class EquipmentController : MonoBehaviour
    {
        [Inject]
        PlayerSignalBus _signalBus;
        [Inject]
        EquippableStorage _storage;
        Equippable _currentEquippable;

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
        }

        private void Unequip()
        {
            if (_currentEquippable == null)
                return;
            _currentEquippable.gameObject.SetActive(false); //TODO: pool?
            _currentEquippable = null;
        }
        public void OnDisable()
        {
            _signalBus.Equip -= Equip;
            _signalBus.Unequip -= Unequip;
        }
    }
}
