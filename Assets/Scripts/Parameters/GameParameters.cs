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
    }
}
