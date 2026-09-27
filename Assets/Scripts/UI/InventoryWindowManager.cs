using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using Assets.Scripts.Text;
using Assets.Scripts.Utilities;
using Assets.Scripts.Utilities.Buses;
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
        UISignalBus _UIsignalBus;
        [Inject]
        TextManager _textManager;
        [SerializeField]
        Button _confirmButton;
        [SerializeField]
        Image _currentItemImage;
        [SerializeField]
        TextMeshProUGUI _currentItemText;
        [SerializeField]
        InventorySlot _slotPrefab;
        [SerializeField]
        GridLayoutGroup _slotGrid;

        Item _currentItem;
        ObjectPool<InventorySlot> _slotPool;
        Dictionary<InventoryItem, InventorySlot> _inventorySlots;
        int _inventorySize;

        [Inject]
        private void OnInject(InventorySlotFactory inventorySlotFactory, GameParameters gameParameters)
        {
            _inventorySize = gameParameters.InventoryCapacity;
            if (_confirmButton == null)
                Debug.LogError("No confirm button!");

            /*if (_currentItemWindow == null)
                Debug.LogError("No current item object");
            _currentItemImage = _currentItemWindow.GetComponent<Image>();
            if (_currentItemImage == null)
                Debug.LogError("No current item image!");*/

            _slotPool = new ObjectPool<InventorySlot>(inventorySlotFactory, _slotPrefab, _inventorySize);
            _inventorySlots = new();
        }

        private void OnEnable()
        {
            _UIsignalBus.PickSlot += PickSlot;
            _UIsignalBus.JustUnpickSlot += JustUnpickSlot;
            _UIsignalBus.AddItem += AddSlot;
            _UIsignalBus.RemoveItem += RemoveSlot;
            _UIsignalBus.UpdateItem += UpdateSlot;
            SetNulls();
        }

        private void AddSlot(InventoryItem item)
        {
            var newSlot = _slotPool.Take();
            newSlot.SetItem(item.Item, item.Num);
            _inventorySlots[item] = newSlot;
        }

        private void RemoveSlot(InventoryItem item)
        {
            Debug.Assert(_inventorySlots.ContainsKey(item), $"Slot for {item} not found.");
            var slot = _inventorySlots[item];
            _inventorySlots.Remove(item);
            _slotPool.PutBack(slot);
        }

        private void UpdateSlot(InventoryItem item, int number) => _inventorySlots[item].UpdateNumber(number);

        private void SetNulls()
        {
            _currentItem = null;
            _confirmButton.interactable = false;
            _currentItemImage.enabled = false;
            _currentItemText.text = _textManager.GetDefault(); //TODO: better text management
            _currentItemImage.sprite = null;
        }

        private void PickSlot(InventorySlot slot)
        {
            _currentItem = slot.Item;
            _currentItemImage.enabled = true;
            _currentItemImage.sprite = _currentItem.Sprite;
            _confirmButton.interactable = _currentItem.IsEquippable;
            _currentItemText.text = _currentItem.Description ;
        }
        private void JustUnpickSlot(InventorySlot slot) => SetNulls();
        public void Equip()
        {
            if (!_currentItem.IsEquippable)
                Debug.LogError($"Trying to equip unequippable item {_currentItem}");
            else if (_currentItem == null)
                Debug.LogError($"Trying to equip null");
            else 
                _UIsignalBus.OnEquipItem(_currentItem);
        }
        
        private void OnDisable()
        {
            _UIsignalBus.PickSlot -= PickSlot;
            _UIsignalBus.JustUnpickSlot -= JustUnpickSlot;
            _UIsignalBus.AddItem -= AddSlot;
            _UIsignalBus.RemoveItem -= RemoveSlot;
            _UIsignalBus.UpdateItem -= UpdateSlot;
        }

        private void OnDestroy()
        {
            _slotPool?.Destroy(); //TODO
        }
    }
}
