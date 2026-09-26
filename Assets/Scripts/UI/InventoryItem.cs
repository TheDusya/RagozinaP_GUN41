using Assets.Scripts.Items.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts.UI
{
    public struct InventoryItem
    {
        public Item Item;
        public int Num;
        private int _maxNum;
        public InventoryItem(Item item, int number, int maxNum)
        {
            Item = item;
            Num = number;
            _maxNum = maxNum;
        }
        public void Add(int number)
        {
            if (Num + number > _maxNum)
                Debug.LogError($"Max item number exceeded for {Item.Name}!");
            else
                Num += number;
        }
        public bool TryTakeAndCheckIfLeft()
        {
            Debug.Assert(Num > 0, "InventoryItem empty");
            if (!Item.IsStackable)
                return false;
            Num--;
            return Num > 0;
        }
        public override bool Equals(object obj) => obj is InventoryItem inventoryItem && Item == inventoryItem.Item;
        public override int GetHashCode() => HashCode.Combine(Item); //TODO: hash
    }
}
