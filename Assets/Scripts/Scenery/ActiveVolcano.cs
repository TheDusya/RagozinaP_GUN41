using Assets.Scripts.Items.Instruments;
using Assets.Scripts.Player;
using Assets.Scripts.Utilities.Interaction.Interactables;

namespace Assets.Scripts.Scenery
{
    public class ActiveVolcano : InteractableWithInstrument
    {
        public override void Interact(PlayerBaseController player)
        {
            player.Unequip();
            player.Lose(EntityType.Stone);
            player.Obtain(EntityType.IronPiece);
        }
    }
}
