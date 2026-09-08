using UnityEngine.UI;

namespace Assets.Scripts.Items.Utilities
{
    public readonly struct Item
    {
        public readonly ItemType ItemType;
        public readonly string Name;
        public readonly string Description;
        //public readonly ObjectPool objectPool;

        public readonly Image Sprite;
        public readonly bool IsStackable;
        public readonly bool IsEquippable;
        public readonly bool IsUsableInCraft;

        public bool IsEqual(Item other) => other.ItemType == ItemType;
    }
}
