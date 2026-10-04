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
                var foundElem = found.First();
                if (foundElem.Value == null)
                {
                    Debug.LogWarning("Null equippable value");
                    return null;
                }
                var instantinated = Instantiate(foundElem.Value.gameObject);
                if (instantinated != null && instantinated.TryGetComponent<Equippable>(out var res) == true)
                {
                    _realDictionary[key] = res;
                    instantinated.SetActive(false);
                    return _realDictionary[key];
                }
                else
                {
                    if (instantinated != null)
                        Destroy(instantinated);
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
