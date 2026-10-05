using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using Assets.Scripts.Utilities;
using Assets.Scripts.Utilities.Buses;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Assets.Scripts.UI
{
    internal class CraftWindowManager : MonoBehaviour
    {
        [Inject]
        UISignalBus _UIsignalBus;
        [SerializeField]
        GameObject _confirmButton;
        [SerializeField]
        GameObject _hintButton;
        [SerializeField]
        DragNDropSlot _slotPrefab;
        [SerializeField]
        GridLayoutGroup _slotGrid;
        [SerializeField]
        List<CraftSlot> _craftSlots;
        ObjectPool<DragNDropSlot> _inventorySlotPool;
        Dictionary<Item, DragNDropSlot> _inventorySlots;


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

        private void AddSlot(Item item, int num)
        {
            var newSlot = _inventorySlotPool.Take();
            newSlot.SetItem(item, num);
            newSlot.SetDragItem();
            _inventorySlots[item] = newSlot;
        }

        private void RemoveSlot(Item item)
        {
            Debug.Assert(_inventorySlots.ContainsKey(item), $"Slot for {item} not found.");
            var slot = _inventorySlots[item];
            _inventorySlots.Remove(item);
            _inventorySlotPool.PutBack(slot);
        }

        private void UpdateSlot(Item item, int number) => _inventorySlots[item].UpdateNumber(number);
        private void OnDisable()
        {
            _UIsignalBus.AddItem += AddSlot;
            _UIsignalBus.RemoveItem += RemoveSlot;
            _UIsignalBus.UpdateItem += UpdateSlot;
        }

        private void OnValidate()
        {
            if (_craftSlots.Count < Constants.Numbers.MaxRecipeLength)
                Debug.LogWarning("Not enough craft slots!");
            if (_craftSlots.Count > Constants.Numbers.MaxRecipeLength)
                _craftSlots.RemoveRange(Constants.Numbers.MaxRecipeLength, _craftSlots.Count - Constants.Numbers.MaxRecipeLength);
        }
    }
}
