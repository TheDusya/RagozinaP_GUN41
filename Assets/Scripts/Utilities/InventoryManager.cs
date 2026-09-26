using Assets.Scripts.Parameters;
using Assets.Scripts.Player;
using Assets.Scripts.UI;
using Assets.Scripts.Utilities;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using static Assets.Scripts.Parameters.Constants;
using static UnityEditor.Progress;

namespace Assets.Scripts.Items.Utilities
{
    public class InventoryManager : MonoBehaviour
    {
        private int _inventoryCapacity;
        private int _slotCapacity;

        private InventorySlotFactory _inventorySlotFactory;
        private PlayerSignalBus _signalBus;
        private UISignalBus _UIsignalBus;
        private List<InventoryItem> _itemList;
        private bool IsFull => _itemList.Count >= _inventoryCapacity;

        [Inject]
        private void OnInject(InventorySlotFactory inventorySlotFactory, PlayerSignalBus signalBus, UISignalBus uISignalBus, GameParameters gameParameters)
        {
            _inventorySlotFactory = inventorySlotFactory;
            _signalBus = signalBus;
            _UIsignalBus = uISignalBus;
            _signalBus.Obtain += AddItem;
            _itemList = new List<InventoryItem>();
            _inventoryCapacity = gameParameters.InventoryCapacity;
            _slotCapacity = gameParameters.SlotCapacity;
        }

        public void AddItem(Item newItem, int number = 1) 
        {
            if (newItem.IsStackable)
            {
                foreach (var oldItem in _itemList.ToList())
                    if (oldItem.Item.IsEqual(newItem))
                    {
                        oldItem.Add(number);
                        _UIsignalBus.OnUpdateItem(oldItem, number);
                        return;
                    }
            }
            else if (IsFull)
                _signalBus.OnInventaryFull(); //TODO: to ui
            var newInvItem = new InventoryItem(newItem, number, _slotCapacity);
            _itemList.Add(newInvItem);
            _UIsignalBus.OnAddItem(newInvItem);
        }

        public bool TakeItem(Item item) //just 1 for now, TODO: more clear logic
        {
            int itemToDelete = -1;
            InventoryItem takenItem = new();
            bool res = false;
            for (int i = 0; i < _itemList.Count; i++)
                if (_itemList[i].Item.IsEqual(item))
                {
                    takenItem = _itemList[i];
                    if (takenItem.TryTakeAndCheckIfLeft())
                        itemToDelete = i;
                    res = true;
                    break;
                }
            if (itemToDelete != -1)
            {
                var deletedItem = _itemList[itemToDelete];
                _itemList.Remove(deletedItem);
                _UIsignalBus.OnRemoveItem(deletedItem);
            }
            else if (res)
                _UIsignalBus.OnUpdateItem(takenItem, -1);
            return res;
        }

        public void OnDisable()
        {
            _signalBus.Obtain -= AddItem;
        }
    }
}
