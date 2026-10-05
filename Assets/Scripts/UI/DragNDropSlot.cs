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
        [SerializeField]
        private bool _isCraftSlot;
        public bool IsCraftSlot { get => _isCraftSlot; }
        TextMeshProUGUI _text;
        DragItem _dragItem;
        private bool HasText => _text != null;
        [Inject]
        private void OnInject()
        {
            _text = gameObject.GetComponentInChildren<TextMeshProUGUI>();
            _dragItem = GetComponentInChildren<DragItem>();
        }
        protected override void SetNumber(int number)
        {
            base.SetNumber(number);
            if (HasText)
                _text.text = number > 0 ? number.ToString() : ""; //TODO: better text management
        }
        public void SetDragItem()
        {
            if (_dragItem != null)
                _dragItem.SetItem(_item);
        }
        public override bool Equals(object other) => other is DragNDropSlot slot && slot != null && slot.Item == Item; //TODO: BETTER
    }
}
