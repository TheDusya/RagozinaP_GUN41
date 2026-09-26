using Assets.Scripts.Items.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.UI
{
    public class DragNDropSlot : Slot //TODO: healthy slot class family
    {
        TextMeshProUGUI _text;
        private bool HasText => _text != null;
        [Inject]
        private void OnInject()
        {
            _text = gameObject.GetComponentInChildren<TextMeshProUGUI>();
        }
        protected override void SetNumber(int number)
        {
            base.SetNumber(number);
            if (HasText)
                _text.text = number > 0 ? number.ToString() : ""; //TODO: better text management
        }
        public override bool Equals(object other) => other is DragNDropSlot slot && slot != null && slot.Item == Item; //TODO: BETTER
    }
}
