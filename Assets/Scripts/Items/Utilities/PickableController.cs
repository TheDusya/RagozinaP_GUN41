using Assets.Scripts.Items.Pickups;
using UnityEngine;

namespace Assets.Scripts.Items.Utilities
{
    public class PickableController : MonoBehaviour
    {
        private Outline _outline;
        private InventoryPickup _inventoryPickup;

        private void OnEnable()
        {
            _outline = GetComponent<Outline>();
            _inventoryPickup = GetComponent<InventoryPickup>();
            SetOutline(false);
        }
        public void SetOutline(bool value)
        {
            if (_outline != null)
                _outline.enabled = value;
        }
        public void SetOutline(bool value, Color color)
        {
            if (_outline != null)
            {
                _outline.OutlineColor = color;
                _outline.enabled = value;
            }
        }
        public void ClickAndPick()
        {
            if (_inventoryPickup != null)
                _inventoryPickup.Pick();
        }
    }
}
