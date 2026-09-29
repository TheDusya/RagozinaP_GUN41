using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Player;
using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

namespace Assets.Scripts.Items.Pickups
{
    public class InventoryPickup : MonoBehaviour, IPickable
    {
        PlayerBaseController _player;
        public bool IsReachable { get; set; }
        [SerializeField]
        protected EntityType _item; //TODO: Entity : Dictionary
        public EntityType Item { get => _item; }

        [Inject]
        private void OnInject(PlayerBaseController player)
        {
            _player = player;
            IsReachable = false;
        }
        public void Pick()
        {
            _player.Obtain(Item);
            BackToPool();
        }
        //public string GetDescription() => Item.Description;
        public void BackToPool()
        {
            this.gameObject.SetActive(false); //placeholder, TODO: real pool
        }
    }
}
