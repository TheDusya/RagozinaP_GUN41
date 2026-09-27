using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Utilities.Buses;
using Zenject;

namespace Assets.Scripts.UI
{
    public class CraftSlot : DragNDropSlot
    {
        [Inject]
        UISignalBus _UISignalBus;
        public void SetItem(Item item)
        {
            base.SetItem(item);
            _UISignalBus.OnAddItemToCraft(item);
        }
        public new void ExtractItem(Item item)
        {
            base.ExtractItem(item);
            _UISignalBus.OnRemoveItemFromCraft(item);
        }
    }
}
