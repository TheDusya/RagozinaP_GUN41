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
            public DescriptionsSet DescriptionsSet;
        }

        [SerializeField]
        List<LanguageDescriptionSetPair> DescriptionsOnLanguages;

        private Language _currentLanguage = Language.English;
        private DescriptionsSet _currentDescriptionsSet;

        public event Action<string> WriteText;

        public void SetDescription(Language language)
        {
            var descriptions = DescriptionsOnLanguages.Where(el => el.Language == language);
            if (descriptions.Count() != 1)
                Debug.LogError($"{descriptions.Count()} sets of descriptions for language {language}, should be 1");
            else
                _currentDescriptionsSet = descriptions.First().DescriptionsSet;
        }

        public void AskForTextAbout(EntityType entityType) => 
            WriteText.Invoke(_currentDescriptionsSet.GetDescription(entityType));
    }
}
