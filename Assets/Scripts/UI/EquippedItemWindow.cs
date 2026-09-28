using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using Assets.Scripts.Utilities.Buses;
using System;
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
        Image _spriteImage;

        [Inject]
        private void OnInject()
        {
            _spriteImage = gameObject.GetComponentsInChildren<Image>().Where(el => el.gameObject.CompareTag(Constants.TagNames.SpriteTag)).FirstOrDefault();
            if (_spriteImage == null)
                Debug.LogError("Sprite not found!");
            _spriteImage.sprite = null;
            _spriteImage.enabled = false;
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
        }
        private void Unequip()
        {
            _spriteImage.enabled = false;
            _spriteImage.sprite = null;
        }
        private void Remove(InventoryItem item)
        {
            throw new NotImplementedException();
        }
        private void OnDisable()
        {
            _UISignalBus.EquipItem -= Equip;
            _UISignalBus.UnequipItem -= Unequip;
            _UISignalBus.RemoveItem -= Remove;
        }
    }
}
