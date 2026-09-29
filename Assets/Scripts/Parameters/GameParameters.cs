using UnityEngine;

namespace Assets.Scripts.Parameters
{
    [CreateAssetMenu(fileName = "GameParameters")]
    public class GameParameters : ScriptableObject
    {
        [SerializeField]
        private int _inventoryCapacity;
        public int InventoryCapacity { get => _inventoryCapacity; }
        [SerializeField]
        private int _slotCapacity;
        public int SlotCapacity { get => _slotCapacity; }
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
        public float ItemInteractionRadius { get => _inventoryPickUpRadius; }
        [SerializeField]
        private float _itemLightUpRadius;
        public float ItemSeenRadius { get => _itemLightUpRadius; }
        [SerializeField]
        private float _itemResearchedRadius;
        public float ItemResearchedRadius { get => _itemResearchedRadius; }
        [SerializeField, Header("UI")]
        private Color _notOkToPickColor;
        public Color NotOkToPickColor { get => _notOkToPickColor; }
        [SerializeField]
        private Color _okToPickColor;
        public Color OkToPickColor { get => _okToPickColor; }
        [SerializeField]
        private Color _researchColor;
        public Color ResearchColor { get => _researchColor; }
        [SerializeField]
        private float _snapDistance;
        public float SnapDistance { get => _snapDistance; }
    }
}
