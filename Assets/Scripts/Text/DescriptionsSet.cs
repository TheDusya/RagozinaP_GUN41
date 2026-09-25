using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts.Text
{
    [CreateAssetMenu(fileName = "Descriptions")]
    public class DescriptionsSet : ScriptableObject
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
        private List<DescriptionItem> _descriptionsList = new();

        private Dictionary<EntityType, string> _descriptionsDictionary = null;
        public string GetDescription(EntityType entity)
        {
            if (_descriptionsDictionary == null)
                BuildLazyDictionary();
            return 
                _descriptionsDictionary.TryGetValue(entity, out var description) ? description : _templateText;
        }

        public void BuildLazyDictionary()
        {
            if (_descriptionsList.Select(el => el.Entity).ToHashSet().Count < _descriptionsList.Count)
            {
                Debug.LogError($"Description duplicates detected!");
                _descriptionsDictionary = new();
            }
            else
                _descriptionsDictionary = _descriptionsList.ToDictionary(keySelector: x => x.Entity, x => x.Description);
        }

        public string GetDefault() => _templateText;
    }
}
