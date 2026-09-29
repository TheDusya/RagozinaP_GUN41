using Assets.Scripts.Items.Utilities;
using UnityEngine;

namespace Assets.Scripts.Utilities.Dictionaries
{
    [CreateAssetMenu(fileName = "ItemDictionary")]
    public class ItemDictionary : LazyDictionary<EntityType, Item>
    {
    }
}
