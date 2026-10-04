using Assets.Scripts.Player;
using Assets.Scripts.Utilities.Interaction.Interactables;
using UnityEngine;

namespace Assets.Scripts.Enemies
{
    [RequireComponent(typeof(AlienBase))]
    public class ShaveableAlien : InteractableWithInstrument
    {
        private AlienBase _alien;
        private void Start()
        {
            _alien = GetComponent<AlienBase>();
        }
        public override void Interact(PlayerBaseController player)
        {
            if (IsRightInstrument(player))
            {
                player.Obtain(EntityType.AlienScale);
                _alien.ReactToShaving();
            }
        }
    }
}
