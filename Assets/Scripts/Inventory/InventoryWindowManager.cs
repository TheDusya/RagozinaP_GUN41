using Assets.Scripts.Inventory;
using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using Assets.Scripts.Utilities;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Assets.Scripts.UI
{
    internal class InventoryWindowManager : MonoBehaviour
    {
        [Inject]
        InventorySignalBus _signalBus;
        [SerializeField]
        InventorySlot _slotPrefab;
        [SerializeField]
        GridLayoutGroup _slotGrid;
        [SerializeField]
        Sprite _goodSprite;
        [SerializeField]
        Sprite _badSprite;
        [SerializeField]
        GameObject _confirmButton;
        [SerializeField]
        ViewSlot _currentItem;
        [SerializeField]
        TextMeshProUGUI _currentItemText;

        Image _confirmButtonImage;
        Image _currentItemImage;
        ObjectPool<InventorySlot> _slotPool;
        Dictionary<Item, InventorySlot> _activeSlots;

        [Inject]
        private void OnInject(InventorySlotFactory inventorySlotFactory, GameParameters gameParameters, InventorySignalBus signalBus)
        {
            //_signalBus.PickSlot += PickSlot;
            //_signalBus.JustUnpickSlot += JustUnpickSlot;

            if (_confirmButton == null)
                Debug.LogError("No confirm button!");
            _confirmButtonImage = _confirmButton.GetComponent<Image>();
            if (_confirmButtonImage == null)
                Debug.LogError("No confirm button image!");

            if (_currentItem == null)
                Debug.LogError("No current item object");
            _currentItemImage = _currentItem.GetComponent<Image>();
            if (_currentItemImage == null)
                Debug.LogError("No current item image!");

            _slotPool = new ObjectPool<InventorySlot>(inventorySlotFactory, _slotPrefab, gameParameters.InventorySize);
        }
        private void OnEnable()
        {
            _signalBus.PlusSlot += AddSlot;
            _signalBus.MinusSlot += RemoveSlot;
            _currentItem.SetActive();
            _activeSlots = new();
            _confirmButtonImage.sprite = _badSprite;
            _currentItemText.text = "";

        }
        private void AddSlot(InventoryItem invItem)
        {
            if (_activeSlots.ContainsKey(invItem.Item))
                Debug.LogError($"For some reason, {invItem} is already present in slots.");
            else
            {
                var newSlot = _slotPool.Take();
                newSlot.SetItem(invItem);
                _activeSlots[invItem.Item] = newSlot;
            }
        }
        private void RemoveSlot(InventoryItem invItem)
        {
            if (!_activeSlots.TryGetValue(invItem.Item, out InventorySlot slot))
                Debug.LogError($"Unable to remove slot {invItem}.");
            else
            {
                _activeSlots.Remove(invItem.Item);
                _slotPool.PutBack(slot);
            }
        }
        private void JustUnpickSlot(InventorySlot slot)
        {
            /*
            _currentSlot = null;
            _currentItemImage.sprite = null;
            _confirmButtonImage.sprite = _badSprite;
            _currentItemText.text = "";*/

        }
        private void OnDisable()
        {
            _signalBus.PlusSlot -= AddSlot;
            _signalBus.MinusSlot -= RemoveSlot;
        }

    }
}
