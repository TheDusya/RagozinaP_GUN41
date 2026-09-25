using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Player;
using UnityEngine;
using UnityEngine.EventSystems;
using Assets.Scripts.Inventory;
using Zenject;

namespace Assets.Scripts.Items.Pickups
{
    public class InventoryPickup : MonoBehaviour, IPickable
    {
        InventoryBase _playerInventory;
        public bool IsReachable { get; set; }
        [SerializeField]
        protected Item _item;
        public Item Item { get => _item; }

        [Inject]
        private void OnInject(InventoryBase playerInventory)
        {
            _playerInventory = playerInventory;
            IsReachable = false;
        }
        public void Pick()
        {
            _playerInventory.AddItem(Item);
            BackToPool();
        }
        public string GetDescription() => Item.Description;
        public void BackToPool()
        {
            this.gameObject.SetActive(false); //placeholder
        }
    }
}
