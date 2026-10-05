using System;
using UnityEngine;

namespace Assets.Scripts.Utilities.Dictionaries
{
    [CreateAssetMenu(fileName = "LanguageSetsDictionary")]
    public class TextManager : LazyDictionary<Language, DescriptionsStorage> //TODO: better implementation
    {
        public event Action<string> WriteText;
        private Language _currentLanguage = Language.English;
        public string GetDefaultText() => GetValue(_currentLanguage)?.GetDefault(); //TODO:Fix

        public void AskForTextAbout(EntityType entityType) => 
            WriteText?.Invoke(GetValue(_currentLanguage)?.GetDescription(entityType));

        public void PrintMessage(string text) => WriteText?.Invoke(text); //TODO: It's a placeholder to save time
        public void Clear() => PrintMessage("");
    }
}
