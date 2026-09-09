using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Player;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

namespace Assets.Scripts
{
    public class InventoryManager : MonoBehaviour
    {
        private struct InventoryItem
        {
            public Item Item;
            public int Num;
            public void Add() => Num++;
            public bool TryTakeAndCheckIfLeft()
            {
                Debug.Assert(Num > 0, "InventoryItem empty");
                if (!Item.IsStackable)
                    return false;
                Num--;
                return Num > 0;
            }
        }

        [Inject]
        private PlayerSignalBus _signalBus;
        [SerializeField, Min(0)]
        private int _inventorySize;
        private List<InventoryItem> ItemList;
        private bool IsFull => _inventorySize >= ItemList.Count;

        public void OnEnable()
        {
            _signalBus.Obtain += AddItem;
        }

        public void AddItem(Item newItem)
        {
            if (IsFull)
                _signalBus.OnInventaryFull();
            if (newItem.IsStackable)
                foreach (var oldItem in ItemList.ToList())
                    if (oldItem.Item.IsEqual(newItem))
                    {
                        oldItem.Add();
                        return;
                    }
            ItemList.Add(new InventoryItem { Item = newItem, Num = 1 });
        }

        public bool TakeItem(Item item)
        {
            int itemToDelete = -1;
            bool res = false;
            for (int i = 0; i < ItemList.Count; i++)
                if (ItemList[i].Item.IsEqual(item))
                {
                    if (!ItemList[i].TryTakeAndCheckIfLeft())
                        itemToDelete = i;
                    res = true;
                }
            if (itemToDelete != -1)
                ItemList.RemoveAt(itemToDelete);
            return res;
        }

        public void OnDisable()
        {
            _signalBus.Obtain -= AddItem;
        }
    }
}
