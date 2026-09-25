using Assets.Scripts.Items.Utilities;
using Assets.Scripts.UI;
using System.Diagnostics;
using static Assets.Scripts.Parameters.Constants;

namespace Assets.Scripts.Inventory
{
    public class InventoryItem
    {
        readonly Item _item;
        public Item Item { get => _item; }
        int _number;
        public int Number { get => _number; }
        private readonly int _maxNumber;
        public bool IsEquippable => _item != null && _item.IsEquippable;

        public InventoryItem(Item item, int maxNumber, int number = 1)
        {
            _item = item;
            _number = number;
            _maxNumber = maxNumber;
        }

        public bool TryAddItem(int addedNumber = 1)
        {
            if (_number + addedNumber > _maxNumber)
            {
                _number = _maxNumber;
                return false;
            }
            else
                _number = _number + addedNumber;
            return true;
        }

        public bool TryTakeAndCheckIfLeft()
        {
            Debug.Assert(_number > 0, "InventoryItem empty");
            if (!_item.IsStackable)
                return false;
            _number--;
            return _number > 0;
        }
        public bool IsEqual(InventoryItem other) => other._item == this._item && other._number == _number;
        public bool Contains(Item other) => other == this._item;
    }
}
