using Assets.Scripts.Items.Utilities;
using UnityEngine;

namespace Assets.Scripts.Items.Pickups
{
    internal class StoneAsPickup : InventoryPickup
    {
        [SerializeField]
        private Item _item;
        public override Item Item => _item;
        public override string GetDescription() => "The iron content in the rocks on this planet is very high. If only you could find a way to smelt it!";
    }
}
