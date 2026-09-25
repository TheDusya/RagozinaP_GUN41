using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using Assets.Scripts.Player;
using Assets.Scripts.UI;
using Assets.Scripts.Utilities;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Inventory
{
    public class InventoryBase : MonoBehaviour
    {
        [SerializeField, Min(0)]
        private int _inventorySize;
        private InventorySignalBus _inventorySignalBus;
        private List<InventoryItem> _itemList;
        private int _maxItemNumberInSlot;
        private bool IsFull => _itemList.Count >= _inventorySize;
        [Inject]
        private void OnInject(InventorySignalBus inventorySignalBus, GameParameters gameParameters)
        {
            _maxItemNumberInSlot = gameParameters.MaxItemAmount;
            _inventorySignalBus = inventorySignalBus;
            _inventorySignalBus.Obtain += AddItem;
            _itemList = new List<InventoryItem>();
        }

        public void AddItem(Item newItem, int number = 1)
        {
            if (newItem.IsStackable)
                foreach (var oldItem in _itemList.ToList())
                    if (oldItem.Contains(newItem))
                    {
                        if (!oldItem.TryAddItem(number))
                            _inventorySignalBus.OnSlotFull(newItem);
                        return;
                    }
            if (IsFull)
                _inventorySignalBus.OnInventoryFull();
            else
            {
                var newInventoryItem = new InventoryItem(newItem, _maxItemNumberInSlot, number);
                _itemList.Add(newInventoryItem);
                _inventorySignalBus.OnPlusSlot(newInventoryItem);
            }
        }

        public bool TakeItem(Item item)
        {
            int itemToDelete = -1;
            bool res = false;
            for (int i = 0; i < _itemList.Count; i++)
                if (_itemList[i].Contains(item))
                {
                    if (!_itemList[i].TryTakeAndCheckIfLeft())
                        itemToDelete = i;
                    res = true;
                }
            if (itemToDelete != -1)
            {
                var removedInventoryItem = _itemList[itemToDelete];
                _itemList.RemoveAt(itemToDelete);
                _inventorySignalBus.OnMinusSlot(removedInventoryItem);
            }
            return res;
        }
    }
}
