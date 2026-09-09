using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using Assets.Scripts.Player;
using Zenject;

namespace Assets.Scripts.Items.Pickups
{
    public class Droplet : IPickable
    {
        public Item Item => null; //we don't need it for now
        private float _healingPower;

        [Inject]
        public void Inject(GameParameters gameParameters)
        {
            _healingPower = gameParameters.DropletOilHeal;
        }
        public void Pick(Character character)
        {
            character.AddFuel(_healingPower);
        }
    }
}
