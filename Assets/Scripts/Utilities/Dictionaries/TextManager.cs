using System;
using UnityEngine;

namespace Assets.Scripts.Utilities.Dictionaries
{
    [CreateAssetMenu(fileName = "TextManager")]
    public class TextManager : LazyDictionary<Language, DescriptionsStorage>
    {
        public event Action<string> WriteText;
        private Language _currentLanguage = Language.English;
        private DescriptionsStorage _currentDescriptionsSet;

        public string GetDefaultText() =>  _currentDescriptionsSet == null ? null : _currentDescriptionsSet.GetDefault(); //TODO:Fix

        public void AskForTextAbout(EntityType entityType) => 
            WriteText?.Invoke(_currentDescriptionsSet.GetDescription(entityType));
    }
}
