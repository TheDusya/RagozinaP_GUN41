using Assets.Scripts.Items.Pickups;
using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Player
{
    [RequireComponent(typeof(SphereCollider))]
    internal class AreaPickupController : MonoBehaviour
    {
        int _pickupLayer;

        private void OnEnable()
        {
            _pickupLayer = LayerMask.NameToLayer(NameConstants.LayerNames.PickupLayer);
        }
        void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.layer != _pickupLayer || 
                !other.TryGetComponent<IPickable>(out var pickup) || 
                pickup is not AreaPickup areaPickup)
                return;
            areaPickup.Pick();
        }
    }
}
