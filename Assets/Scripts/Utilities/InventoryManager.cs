using Assets.Scripts.Player;
using Assets.Scripts.UI;
using Assets.Scripts.Utilities;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Assets.Scripts.Items.Utilities
{
    public class InventoryManager : MonoBehaviour
    {
        private struct InventoryItem
        {
            public Item Item;
            public int Num;
            public void Add() => Num++;
        }
        [SerializeField, Min(0)]
        private int _inventorySize;
        [SerializeField]
        private InventorySlot _slotPrefab;
        [SerializeField]
        private GridLayoutGroup _slotGrid;

        private InventorySlotFactory _inventorySlotFactory;
        private PlayerSignalBus _signalBus;
        private List<InventorySlot> _itemList;
        private ObjectPool<InventorySlot> _slotPool;
        private bool IsFull => _itemList.Count >= _inventorySize;

        [Inject]
        private void OnInject(InventorySlotFactory inventorySlotFactory, PlayerSignalBus signalBus)
        {
            _inventorySlotFactory = inventorySlotFactory;
            _signalBus = signalBus;
            _slotPool = new ObjectPool<InventorySlot>(_inventorySlotFactory, _slotPrefab, _inventorySize);
            _signalBus.Obtain += AddItem;
            _itemList = new List<InventorySlot>();
        }

        public void AddItem(Item newItem, int number = 1) 
        {
            if (newItem.IsStackable)
            {
                foreach (var oldItem in _itemList.ToList())
                    if (oldItem.Item.IsEqual(newItem))
                    {
                        oldItem.AddItem(newItem, number);
                        return;
                    }
            }
            else if (IsFull)
                _signalBus.OnInventaryFull();
            _itemList.Add(NewItemSlot(newItem, number));
        }

        public bool TakeItem(Item item)
        {
            int itemToDelete = -1;
            bool res = false;
            for (int i = 0; i < _itemList.Count; i++)
                if (_itemList[i].Item.IsEqual(item))
                {
                    if (!_itemList[i].TryTakeAndCheckIfLeft())
                        itemToDelete = i;
                    res = true;
                }
            if (itemToDelete != -1)
            {
                var slot = _itemList[itemToDelete];
                _itemList.RemoveAt(itemToDelete);
                _slotPool.PutBack(slot);
            }
            return res;
        }

        private InventorySlot NewItemSlot(Item item, int number)
        {
            var itemSlot = _slotPool.Take();
            itemSlot.SetItem(item, number);
            itemSlot.transform.SetParent(_slotGrid.transform);
            return itemSlot;
        }

        public void OnDisable()
        {
            _slotPool?.Destroy();
            _signalBus.Obtain -= AddItem;
        }
    }
}
