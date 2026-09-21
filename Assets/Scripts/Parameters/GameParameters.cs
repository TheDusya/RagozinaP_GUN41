using UnityEngine;

namespace Assets.Scripts.Parameters
{
    [CreateAssetMenu(fileName = "GameParameters")]
    public class GameParameters : ScriptableObject
    {
        [SerializeField]
        private int _inventorySize;
        public float InventorySize { get => _inventorySize; }
        [SerializeField]
        private float _dropletOilHeal;
        public float DropletOilHeal { get => _dropletOilHeal; }
        /*
        [SerializeField]
        private float _areaPickupColliderRadius;
        public float AreaPickupColliderRadius { get => _areaPickupColliderRadius; }
        [SerializeField]
        private float _inventoryPickupColliderRadius;
        public float InventoryPickupColliderRadius { get => _inventoryPickupColliderRadius; }
        */
        [SerializeField]
        private float _itemLightUpRadius;
        public float ItemLightUpRadius { get => _itemLightUpRadius; }
    }
}
