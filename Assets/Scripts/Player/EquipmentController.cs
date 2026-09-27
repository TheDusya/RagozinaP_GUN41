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
        EquippableStorage _storage;
        Equippable _currentEquippable;

        private void Equip(Item item)
        {
            var equippable = _storage.GetEquippable(item.ItemType);
            _currentEquippable = equippable;
            _currentEquippable.gameObject.SetActive(true);
        }

        private void Unequip(Item item)
        {
            var equippable = _storage.GetEquippable(item.ItemType);
            if (_currentEquippable != equippable)
                Debug.LogError("Wrong equippable");
            _currentEquippable.gameObject.SetActive(false);
            _currentEquippable = null;
        }

    }
}
