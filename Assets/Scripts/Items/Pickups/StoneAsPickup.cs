using Assets.Scripts.Items.Utilities;
using UnityEngine;

namespace Assets.Scripts.Items.Pickups
{
    internal class StoneAsPickup : InventoryPickup
    {
        [SerializeField]
        private Item _item;
        public override Item Item => _item;
    }
}
