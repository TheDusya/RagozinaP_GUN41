using UnityEngine;

namespace Assets.Scripts.Parameters
{
    [CreateAssetMenu(fileName = "GameParameters")]
    public class GameParameters : ScriptableObject
    {
        [SerializeField]
        private int _inventorySize;
        public int InventoryCapacity { get => _inventorySize; }
        [SerializeField]
        private float _dropletOilHeal;
        public float DropletOilHeal { get => _dropletOilHeal; }
        /*
        [SerializeField]
        private float _areaPickupColliderRadius;
        public float AreaPickupColliderRadius { get => _areaPickupColliderRadius; }
        */
        [SerializeField]
        private float _inventoryPickUpRadius;
        public float InventoryPickUoRadius { get => _inventoryPickUpRadius; }
        [SerializeField]
        private float _itemLightUpRadius;
        public float ItemLightUpRadius { get => _itemLightUpRadius; }
        [SerializeField]
        private Color _notOkToPickColor;
        public Color NotOkToPickColor { get => _notOkToPickColor; }
        [SerializeField]
        private Color _okToPickColor;
        public Color OkToPickColor { get => _okToPickColor; }
        [SerializeField]
        private int _maxItemAmount;
        public int SlotCapacity { get => _maxItemAmount; }
    }
}
