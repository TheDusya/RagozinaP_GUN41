using Assets.Scripts.Items.Utilities;
using UnityEngine;

namespace Assets.Scripts.Items.Pickups
{
    internal class StoneAsPickup : MonoBehaviour, IPickable
    {
        [SerializeField]
        private Item _item;
        public Item Item => _item;

        public void Pick(Character character)
        {
            throw new System.NotImplementedException();
        }
    }
}
