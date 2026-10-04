using Assets.Scripts.Utilities.Dictionaries;
using TMPro;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Text
{
    public class DynamicTextTablet : MonoBehaviour
    {
        [Inject]
        LanguageSetsDictionary _textManager;
        TextMeshProUGUI _text;

        private void Start()
        {
            _text = GetComponentInChildren<TextMeshProUGUI>();
            if (_text == null)
                Debug.LogError("Text for text field not found!");
        }
        public void OnEnable()
        {
            _textManager.WriteText += WriteText;
        }
        private void WriteText(string text)
        {
            if (_text != null)
                _text.text = text;
        }
        public void OnDisable()
        {
            _textManager.WriteText -= WriteText;
        }
    }
}
