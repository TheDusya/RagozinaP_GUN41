using Assets.Scripts.Items.Pickups;
using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using UnityEngine;

namespace Assets.Scripts.Player
{
    [RequireComponent(typeof(SphereCollider))]
    internal class InventoryPickupController : MonoBehaviour
    {
        PlayerBaseController _player;
        int _pickupLayer;

        private void OnEnable()
        {
            _player = GetComponentInParent<PlayerBaseController>();
            _pickupLayer = LayerMask.NameToLayer(NameConstants.LayerNames.PickupLayer);
        }

        void OnTriggerEnter(Collider other) => SetPickupReachState(other.gameObject, true);
        void OnTriggerExit(Collider other) => SetPickupReachState(other.gameObject, false);
        void SetPickupReachState(GameObject detectedObject, bool value)
        {
            if (detectedObject.layer != _pickupLayer || 
                !detectedObject.TryGetComponent<IPickable>(out var pickup) || 
                pickup is not InventoryPickup inventoryPickup)
                return;
            inventoryPickup.IsReachable = value;
        }
    }
}
