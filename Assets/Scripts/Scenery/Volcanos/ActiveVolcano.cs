using Assets.Scripts.Items.Instruments;
using Assets.Scripts.Player;
using Assets.Scripts.Utilities.Interaction.Interactables;

namespace Assets.Scripts.Scenery
{
    public class ActiveVolcano : InteractableWithInstrument, ISceneryState
    {
        public EntityType Entity => EntityType.VolcanoAtNight;
        public void Activate() => gameObject.SetActive(true);
        public void Deactivate() => gameObject.SetActive(false);
        public override void Interact(PlayerBaseController player)
        {
            player.Unequip();
            player.Lose(EntityType.Stone);
            player.Obtain(EntityType.IronPiece);
        }
    }
}
