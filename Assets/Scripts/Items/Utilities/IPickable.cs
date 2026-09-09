using Assets.Scripts.Player;

namespace Assets.Scripts.Items.Utilities
{
    public interface IPickable
    {
        public Item Item { get; }
        public abstract void Pick(PlayerBaseController player);
    }
}
