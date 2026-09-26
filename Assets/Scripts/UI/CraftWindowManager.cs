using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using Assets.Scripts.Text;
using Assets.Scripts.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Assets.Scripts.UI
{
    internal class CraftWindowManager : MonoBehaviour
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
        DragNDropSlot _slotPrefab;
        [SerializeField]
        GridLayoutGroup _slotGrid;
        [SerializeField]
        List<CraftSlot> _craftSlots;
        ObjectPool<DragNDropSlot> _inventorySlotPool;
        Dictionary<InventoryItem, DragNDropSlot> _inventorySlots;

        Image _confirmButtonImage;
        Image _currentItemImage;
        InventorySlot _currentSlot;


        [Inject]
        private void OnInject(DragNDropSlotFactory inventorySlotFactory, GameParameters gameParameters)
        {
            _inventorySlotPool = new ObjectPool<DragNDropSlot>(inventorySlotFactory, _slotPrefab, gameParameters.InventoryCapacity);
            _inventorySlots = new();
        }

        public void OnEnable()
        {
            _UIsignalBus.AddItem += AddSlot;
            _UIsignalBus.RemoveItem += RemoveSlot;
            _UIsignalBus.UpdateItem += UpdateSlot;
        }

        private void AddSlot(InventoryItem item)
        {
            var newSlot = _inventorySlotPool.Take();
            newSlot.SetItem(item.Item, item.Num);
            _inventorySlots[item] = newSlot;
        }

        private void RemoveSlot(InventoryItem item)
        {
            Debug.Assert(_inventorySlots.ContainsKey(item), $"Slot for {item} not found.");
            var slot = _inventorySlots[item];
            _inventorySlots.Remove(item);
            _inventorySlotPool.PutBack(slot);
        }

        private void UpdateSlot(InventoryItem item, int number) => _inventorySlots[item].UpdateNumber(number);

        private void OnValidate()
        {
            if (_craftSlots.Count < Constants.Numbers.MaxRecipeLength)
                Debug.LogWarning("Not enough craft slots!");
            if (_craftSlots.Count > Constants.Numbers.MaxRecipeLength)
                _craftSlots.RemoveRange(Constants.Numbers.MaxRecipeLength, _craftSlots.Count - Constants.Numbers.MaxRecipeLength);
        }
    }
}
