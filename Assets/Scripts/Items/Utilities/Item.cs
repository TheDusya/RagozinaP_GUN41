using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Scripts.Items.Utilities
{
    [CreateAssetMenu(fileName = "Items")]
    public class Item : ScriptableObject
    {
        [SerializeField] 
        private EntityType _itemType;
        public EntityType EntityType => _itemType;
        [SerializeField] 
        private string _name;
        public string Name => _name;
        [SerializeField] 
        private string _description;
        public string Description => _description;
        [SerializeField] 
        private Sprite _sprite;
        public Sprite Sprite => _sprite;
        [SerializeField] 
        private bool _isStackable;
        public bool IsStackable => _isStackable;
        [SerializeField] 
        private bool _isEquippable;
        public bool IsEquippable => _isEquippable;
        [SerializeField]
        private bool _isUsableInCraft;
        public bool IsUsableInCraft => _isUsableInCraft;

        public bool IsEqual(Item other) => other.EntityType == EntityType;
    }
}
