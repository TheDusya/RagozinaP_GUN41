using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Utilities.Dictionaries
{
    [CreateAssetMenu(fileName = "DescriptionsStorage")]
    public class DescriptionsStorage : ScriptableObject
    {
        [Serializable]
        private struct DescriptionItem
        {
            public EntityType Entity;
            [TextArea(1, 20)]
            public string Description;
        }

        [SerializeField]
        private string _templateText;

        [SerializeField]
        private List<DescriptionItem> _descriptionsList;

        private Dictionary<EntityType, string> _descriptionsDictionary;
        public string GetDescription(EntityType type)
        {
            _descriptionsDictionary ??= new();
            if (_descriptionsDictionary.TryGetValue(type, out var description))
                return description;
            var found = _descriptionsList.Where(el => el.Entity == type);
            var count = found.Count();
            if (count == 1)
            {
                _descriptionsDictionary[type] = found.First().Description;
                return _descriptionsDictionary[type];
            }
            else if (count == 0)
                Debug.LogWarning($"Description for {type} not found!");
            else if (count > 0)
                Debug.LogError($"Ambiguous: several descriptions for {type}!");
            return _templateText;
        }

        public string GetDefault() => _templateText;
    }
}
