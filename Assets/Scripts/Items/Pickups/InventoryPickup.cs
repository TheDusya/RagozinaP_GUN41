using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Player;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Items.Pickups
{
    public class InventoryPickup : MonoBehaviour, IPickable
    {
        [Inject]
        PlayerBaseController _player;
        public bool IsReachable { get; set; }
        [SerializeField]
        protected EntityType _item;
        public EntityType Item { get => _item; }

        private void OnEnable()
        {
            IsReachable = false;
        }
        public void Pick()
        {
            _player.Obtain(Item);
            BackToPool();
        }
        public void BackToPool()
        {
            this.gameObject.SetActive(false); //placeholder, TODO: real pool
        }
    }
}
