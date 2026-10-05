using Assets.Scripts.Parameters;
using Assets.Scripts.UI;
using Assets.Scripts.Utilities.Buses;
using Assets.Scripts.Utilities.Dictionaries;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Items.Utilities
{
    public class InventoryManager : MonoBehaviour
    {
        private int _inventoryCapacity;
        private int _slotCapacity;

        [Inject]
        private PlayerSignalBus _signalBus;
        [Inject]
        private UISignalBus _UIsignalBus;
        [Inject]
        private ItemDictionary _itemDictionary;
        private List<InventoryItem> _itemList;
        private bool IsFull => _itemList.Count >= _inventoryCapacity;

        [Inject]
        private void OnInject(GameParameters gameParameters)
        {
            _UIsignalBus.EquipItem += Equip;
            _UIsignalBus.CraftFinished += CraftFinished;
            _signalBus.Obtain += ObtainEntity;
            _signalBus.Lose += LoseEntity;
            _itemList = new List<InventoryItem>();
            _inventoryCapacity = gameParameters.InventoryCapacity;
            _slotCapacity = gameParameters.SlotCapacity;
        }

        private void ObtainEntity(EntityType entityType, int number) => AddItem(_itemDictionary.GetValue(entityType), number);
        private void LoseEntity(EntityType entityType, int number) => TakeItem(_itemDictionary.GetValue(entityType));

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
                    if (!takenItem.TryTakeAndCheckIfLeft())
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

        public void CraftFinished(Recipe recipe)
        {
            foreach (var item in recipe.Ingredients)
            {
                if (item.IsDestroyed)
                    TakeItem(item.Item);
            }
            AddItem(recipe.Result);
        }

        public void Equip(Item item) => _signalBus.OnEquip(item); 

        public void OnDisable()
        {
            _UIsignalBus.EquipItem -= Equip;
            _signalBus.Obtain -= ObtainEntity;
            _signalBus.Lose -= LoseEntity;
            _UIsignalBus.CraftFinished -= CraftFinished;
        }
    }
}
