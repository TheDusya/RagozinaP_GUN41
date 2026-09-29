using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Utilities.Dictionaries
{
    public class LazyDictionary<Tkey, TValue> : ScriptableObject
    {
        [Serializable]
        private struct ListItem
        {
            public Tkey Key;
            public TValue Value;
        }

        [SerializeField]
        private TValue _placeholder;

        [SerializeField]
        private List<ListItem> _list;

        private Dictionary<Tkey, TValue> _dictionary;
        public bool TryGetValue(Tkey key, out TValue value)
        {
            value = _placeholder;
            _dictionary ??= new();
            if (_dictionary.TryGetValue(key, out value))
                return true;
            var found = _list.Where(el => el.Key.Equals(key));
            var count = found.Count();
            if (count == 1)
            {
                _dictionary[key] = found.First().Value;
                value = _dictionary[key];
                return true;
            }
            else if (count == 0)
                Debug.LogWarning($"Value for key {key} not found!");
            else if (count > 0)
                Debug.LogError($"Ambiguous: several values for key {key}!");
            return false;
        }

        public virtual TValue GetValue(Tkey key)
        {
            if (_dictionary.TryGetValue(key, out var value))
                return value;
            else
                return GetDefault();
        }

        public TValue GetDefault() => _placeholder;
    }
}
