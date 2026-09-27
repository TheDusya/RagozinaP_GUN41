using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Items.Utilities
{
    public class EquippableStorage : MonoBehaviour //TODO: common class
    {
        [Serializable]
        private struct ListElem
        {
            public EntityType Type;
            public Equippable EquippablePrefab;
        }
        [SerializeField]
        List<ListElem> _listElems;

        Dictionary<EntityType, Equippable> _equippablesDictionary;

        public Equippable GetEquippable(EntityType type)
        {
            _equippablesDictionary ??= new();
            if (_equippablesDictionary.TryGetValue(type, out var res))
                return res;
            var found = _listElems.Where(x => x.Type == type);
            var count = found.Count();
            if (count == 1)
            {
                var foundOne = Instantiate(found.First().EquippablePrefab);
                _equippablesDictionary[type] = foundOne;
                return foundOne;
            }
            else if (count == 0)
                Debug.LogError($"Equippable for {type} not found!");
            else if (count > 0)
                Debug.LogError($"Ambiguous: several equippables for {type}!");
            return null;
        }


    }
}
