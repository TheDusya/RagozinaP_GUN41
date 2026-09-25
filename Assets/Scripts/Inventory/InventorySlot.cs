using Assets.Scripts.Inventory;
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
    public class InventorySlot : Slot
    {
        Image _border;
        TextMeshProUGUI _numberText;

        public bool IsPicked { get; private set; }
        public bool IsEquippable => Item.IsEquippable;

        private void Start()
        {
            _border = gameObject.GetComponentsInChildren<Image>().Where(el => el.gameObject.CompareTag(Constants.TagNames.BorderTag)).FirstOrDefault();
            if (_border == null)
                Debug.LogError("Border not found!");
            _numberText = gameObject.GetComponentInChildren<TextMeshProUGUI>();
            if (_numberText == null)
                Debug.LogError("Number text not found!");
        }

        private void OnEnable()
        {
            _signalBus.PickSlot += OnOutsideClick;
        }

        public void Pick()
        {
            IsPicked = true;
            _border.enabled = true;
            _signalBus.OnPickSlot(this);
        }

        public void Unpick()
        {
            IsPicked = false;
            _border.enabled = false;
        }

        public override void OnPointerClick(PointerEventData eventData)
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

        private void OnDisable()
        {
            //TODO: Pool??
            _signalBus.PickSlot -= OnOutsideClick;
        }

        public bool IsEqual(InventorySlot other) => Item.IsEqual(other.Item);
    }
}
