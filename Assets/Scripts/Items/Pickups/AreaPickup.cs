using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Player;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Items.Pickups
{
    public abstract class AreaPickup : MonoBehaviour, IPickable
    {
        protected PlayerBaseController _player;
        public abstract EntityType Item { get; }

        [Inject]
        private void OnInject(PlayerBaseController player)
        {
            _player = player;
        }
        public abstract void Pick();
        public void BackToPool()
        {
            this.gameObject.SetActive(false); //placeholder
        }
    }
}
