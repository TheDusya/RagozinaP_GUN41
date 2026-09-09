using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Player;
using UnityEngine;

namespace Assets.Scripts.Items.Pickups
{
    public abstract class InventoryPickup : MonoBehaviour, IPickable
    {
        public abstract Item Item { get; }
        public void Pick(PlayerBaseController player) => player.Obtain(Item);
    }
}
