using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Player;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Items.Pickups
{
    public abstract class AreaPickup : MonoBehaviour, IPickable
    {
        [Inject]
        protected PlayerBaseController _player;
        public abstract EntityType Item { get; }
        public abstract void Pick();
        public void BackToPool()
        {
            gameObject.SetActive(false); //TODO: placeholder
        }
    }
}
