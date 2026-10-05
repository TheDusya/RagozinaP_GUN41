using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using Assets.Scripts.Utilities.Buses;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Assets.Scripts.UI
{
    public class EquippedItemWindow : MonoBehaviour
    {
        [Inject]
        UISignalBus _UISignalBus;
        [Inject]
        PlayerSignalBus _playerSignalBus;
        Image _spriteImage;
        EntityType _equippedEntity;
        bool _isEquipped;

        [Inject]
        private void OnInject()
        {
            _spriteImage = gameObject.GetComponentsInChildren<Image>().Where(el => el.gameObject.CompareTag(Constants.TagNames.SpriteTag)).FirstOrDefault();
            if (_spriteImage == null)
                Debug.LogError("Sprite not found!");
            _spriteImage.sprite = null;
            _spriteImage.enabled = false;
            _isEquipped = false;
        }

        private void OnEnable()
        {
            _spriteImage.sprite = null;
            _UISignalBus.EquipItem += Equip;
            _UISignalBus.UnequipItem += Unequip;
            _UISignalBus.RemoveItem += Remove;
        }

        private void Equip(Item item)
        {
            _spriteImage.enabled = true;
            _spriteImage.sprite = item.Sprite;
            _equippedEntity = item.EntityType;
            _isEquipped = true;
        }
        private void Unequip()
        {
            _spriteImage.enabled = false;
            _spriteImage.sprite = null;
            _isEquipped = false;
        }
        private void Remove(InventoryItem item)
        {
            if (_isEquipped && _equippedEntity == item.Item.EntityType)
                Unequip();
        }
        private void OnDisable()
        {
            _UISignalBus.EquipItem -= Equip;
            _UISignalBus.UnequipItem -= Unequip;
            _UISignalBus.RemoveItem -= Remove;
        }
    }
}
