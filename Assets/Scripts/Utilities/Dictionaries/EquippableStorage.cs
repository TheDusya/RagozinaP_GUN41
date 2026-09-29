using Assets.Scripts.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts.Items.Utilities
{
    [CreateAssetMenu(fileName = "EquippableStorage")]
    public class EquippableStorage : ScriptableObject
    {
        [Serializable]
        private struct ListItem
        {
            public EntityType Key;
            public GameObject Value;
        }
        [SerializeField]
        private List<ListItem> _list;

        private Dictionary<EntityType, Equippable> _realDictionary = new();
        public Equippable GetEquippable(EntityType key)
        {
            if (_realDictionary.TryGetValue(key, out var equippable))
                return equippable;
            var found = _list.Where(el => el.Key.Equals(key));
            var count = found.Count();
            if (count == 1)
            {
                if (Instantiate(found.First().Value).TryGetComponent<Equippable>(out var res))
                {
                    _realDictionary[key] = res;
                    return _realDictionary[key];
                }
                else
                {
                    Debug.LogError($"Item for {key} is not an equippable!");
                    return null;
                }
            }
            else if (count == 0)
                Debug.LogWarning($"Value for key {key} not found!");
            else if (count > 0)
                Debug.LogError($"Ambiguous: several values for key {key}!");
            return null;
        }
    }
}
