using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Text
{
    public class TextManager : MonoBehaviour
    {
        [Serializable]
        private struct LanguageDescriptionSetPair
        {
            public Language Language;
            public DescriptionsStorage DescriptionsSet;
        }

        [SerializeField]
        List<LanguageDescriptionSetPair> DescriptionsOnLanguages;
        [SerializeField]
        Language _defaultLanguage;

        private Language _currentLanguage = Language.English;
        private DescriptionsStorage _currentDescriptionsSet;

        public event Action<string> WriteText;

        public void Awake() => SetDescription(_defaultLanguage);

        public void SetDescription(Language language)
        {
            _currentLanguage = language;
            var descriptions = DescriptionsOnLanguages.Where(el => el.Language == language);
            if (descriptions.Count() != 1)
                Debug.LogError($"{descriptions.Count()} sets of descriptions for language {language}, should be 1");
            else
                _currentDescriptionsSet = descriptions.First().DescriptionsSet;
            if (_currentDescriptionsSet == null)
                Debug.LogError("Description set was null");
        }

        public string GetDefault() =>  _currentDescriptionsSet == null ? null : _currentDescriptionsSet.GetDefault(); //TODO:Fix

        public void AskForTextAbout(EntityType entityType) => 
            WriteText.Invoke(_currentDescriptionsSet.GetDescription(entityType));
    }
}
