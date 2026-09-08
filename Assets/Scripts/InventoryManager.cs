using Assets.Scripts.Items.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts
{
    public class InventoryManager : MonoBehaviour
    {
        private struct InventoryItem
        {
            public Item Item;
            public int Num;
            public void Add() => Num++;
            public bool TryTake()
            {
                Debug.Assert(Num > 0, "InventoryItem empty");
                Num--;
                return Num > 0;
            }
        }

        [SerializeField, Min(0)]
        private int _inventorySize;
        private List<InventoryItem> ItemList;
        private bool IsFull => _inventorySize >= ItemList.Count;

        public bool AddItem(Item newItem)
        {
            if (IsFull)
                throw new NotImplementedException(); //TODO
            if (newItem.IsStackable)
                foreach (var oldItem in ItemList.ToList())
                    if (oldItem.Item.IsEqual(newItem))
                    {
                        oldItem.Add();
                        return true;
                    }
            ItemList.Add(new InventoryItem { Item = newItem, Num = 1 });
            return true;
        }

        public bool Eq()
        {

        }
    }
}
