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
        private UISignalBus _UISignalBus;
        [Inject]
        private ItemDictionary _itemDictionary;
        private List<InventoryItem> _itemList;
        private bool IsFull => _itemList.Count >= _inventoryCapacity;

        [Inject]
        private void OnInject(GameParameters gameParameters)
        {
            _UISignalBus.UIEquipItem += Equip;
            _UISignalBus.CraftFinished += CraftFinished;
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
                for (int i = 0; i< _itemList.Count; i++)
                    if (_itemList[i].Item.IsEqual(newItem))
                    {
                        _itemList[i].Add(number);
                        _UISignalBus.OnUpdateItem(_itemList[i].Item, number);
                        return;
                    }
            }
            else if (IsFull)
                _signalBus.OnInventaryFull(); //TODO: to ui
            var newInvItem = new InventoryItem(newItem, number, _slotCapacity);
            _itemList.Add(newInvItem);
            _UISignalBus.OnAddItem(newItem, number);
        }

        public bool TakeItem(Item item) //just 1 for now, TODO: more clear logic
        {
            int itemToDelete = -1;
            bool res = false;
            for (int i = 0; i < _itemList.Count; i++)
                if (_itemList[i].Item.IsEqual(item))
                {
                    var takenItem = _itemList[i];
                    if (!takenItem.TryTakeAndCheckIfLeft())
                        itemToDelete = i;
                    res = true;
                    break;
                }
            if (itemToDelete != -1)
            {
                var deletedItem = _itemList[itemToDelete];
                _itemList.Remove(deletedItem);
                _UISignalBus.OnRemoveItem(item);
            }
            else if (res)
                _UISignalBus.OnUpdateItem(item, -1);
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
            _UISignalBus.UIEquipItem -= Equip;
            _signalBus.Obtain -= ObtainEntity;
            _signalBus.Lose -= LoseEntity;
            _UISignalBus.CraftFinished -= CraftFinished;
        }
    }
}
