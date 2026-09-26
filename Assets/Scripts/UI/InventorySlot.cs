using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using ModestTree;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;

namespace Assets.Scripts.UI
{
    public class InventorySlot : Slot, IPointerClickHandler
    {
        UISignalBus _signalBus;
        Image _border;
        TextMeshProUGUI _text;
        //TODO: check maxnumber correctness
        public bool IsPicked { get; private set; }
        public bool IsEquippable => _item != null && _item.IsEquippable;

        [Inject]
        private void OnInject(UISignalBus signalBus, GameParameters gameParameters)
        {
            _signalBus = signalBus;
            _signalBus.PickSlot += OnOutsideClick;

            _border = gameObject.GetComponentsInChildren<Image>().Where(el => el.gameObject.CompareTag(Constants.TagNames.BorderTag)).FirstOrDefault();
            if (_border == null)
                Debug.LogError("Border not found!");
            _text = gameObject.GetComponentInChildren<TextMeshProUGUI>();
            if (_text == null)
                Debug.LogError("Number text not found!");
        }

        private void Pick()
        {
            IsPicked = true;
            _border.enabled = true;
            _signalBus.OnPickSlot(this);
        }

        private void Unpick()
        {
            IsPicked = false;
            _border.enabled = false;
        }

        protected override void SetNumber(int number)
        {
            base.SetNumber(number);
            _text.text = number > 0 ? number.ToString() : ""; //TODO: better text management
        }

        /*public void AddItem(Item item, int addedNumber = 1)
        {
            if (item != _item)
                Debug.LogError("Wrong item added!");
            else if (_number + addedNumber > _maxNumber)
                Debug.LogError("Max item number exceeded!");
            else
                SetNumber(_number + addedNumber);
        }

        public bool TryTakeAndCheckIfLeft()
        {
            Debug.Assert(_number > 0, "InventoryItem empty");
            if (!Item.IsStackable)
                return false;
            _number--;
            return _number > 0;
        }*/

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!IsPicked)
                Pick();
            else
            {
                Unpick();
                _signalBus.OnJustUnpickSlot(this);
            }
        }

        public void OnOutsideClick(InventorySlot slot)
        {
            if (slot != this)
                Unpick();
        }
        public bool IsEqual(object other) => other is InventorySlot slot && slot.Item == this.Item;
        private void OnDestroy()
        {
            //TODO: Pool??
            _signalBus.PickSlot -= OnOutsideClick;
        }
    }
}
