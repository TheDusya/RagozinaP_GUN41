using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using Assets.Scripts.Player;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Items.Pickups
{
    public class Droplet : AreaPickup
    {
        public override EntityType Item => EntityType.Droplet; //we don't need it for now
        private float _healingPower;

        [Inject]
        public void Inject(GameParameters gameParameters) => _healingPower = gameParameters.DropletOilHeal;
        public override void Pick()
        {
            _player.AddFuel(_healingPower);
            BackToPool();
        }
    }
}
