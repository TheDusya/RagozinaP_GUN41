using Assets.Scripts.Parameters;
using Assets.Scripts.Text;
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
        UISignalBus _UIsignalBus;
        [Inject]
        TextManager _textManager;
        [SerializeField]
        Sprite _goodSprite;
        [SerializeField]
        Sprite _badSprite;
        [SerializeField]
        GameObject _confirmButton;
        [SerializeField]
        GameObject _currentItem;
        [SerializeField]
        TextMeshProUGUI _currentItemText;
        [SerializeField]
        InventorySlot _slotPrefab;
        [SerializeField]
        GridLayoutGroup _slotGrid;

        Image _confirmButtonImage;
        Image _currentItemImage;
        InventorySlot _currentSlot;
        ObjectPool<InventorySlot> _slotPool;
        Dictionary<InventoryItem, InventorySlot> _inventorySlots;
        int _inventorySize;

        [Inject]
        private void OnInject(InventorySlotFactory inventorySlotFactory, GameParameters gameParameters)
        {
            _inventorySize = gameParameters.InventoryCapacity;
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
            _confirmButtonImage.sprite = _badSprite;
            _currentItemImage.enabled = false;
            _currentItemText.text = _textManager.GetDefault(); //TODO: better text management
            _currentItemImage.sprite = null;
        }

        private void PickSlot(InventorySlot slot)
        {
            _currentSlot = slot;
            _currentItemImage.enabled = true;
            _currentItemImage.sprite = slot.Item.Sprite;
            _confirmButtonImage.sprite = slot.IsEquippable ? _goodSprite : _badSprite;
            _currentItemText.text = slot.Item.Description ;
        }
        private void JustUnpickSlot(InventorySlot slot) => SetNulls();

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
