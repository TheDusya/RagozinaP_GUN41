using System;
using UnityEngine;

namespace Assets.Scripts.Utilities.Dictionaries
{
    [CreateAssetMenu(fileName = "LanguageSetsDictionary")]
    public class LanguageSetsDictionary : LazyDictionary<Language, DescriptionsStorage> //TODO: better implementation
    {
        public event Action<string> WriteText;
        private Language _currentLanguage = Language.English;
        public string GetDefaultText() => GetValue(_currentLanguage)?.GetDefault(); //TODO:Fix

        public void AskForTextAbout(EntityType entityType) => 
            WriteText?.Invoke(GetValue(_currentLanguage)?.GetDescription(entityType));
    }
}
