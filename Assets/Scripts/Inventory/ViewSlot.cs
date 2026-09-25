using Assets.Scripts.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Scripts.Inventory
{
    public class ViewSlot : Slot
    {
        InventorySlot _parentSlot;
        public bool IsActive { get; private set; }

        private void OnEnable()
        {
        }

        public void SetActive()
        {
            IsActive = true;
            _signalBus.PickSlot += SetParent;
            _signalBus.JustUnpickSlot += UnsetParent;
        }

        public void SetInactive()
        {
            IsActive = false;
            _signalBus.PickSlot -= SetParent;
            _signalBus.JustUnpickSlot -= UnsetParent;
        }

        public void SetParent(InventorySlot slot)
        {
            _parentSlot = slot;
            SetItem(slot.Item);
        }

        public void UnsetParent(InventorySlot slot)
        {
            if (!slot.IsEqual(_parentSlot))
            {
                Debug.LogError($"Unexpected slot unpicked: expected {_parentSlot.Item.Item.Name}, got {slot.Item.Item.name}");
            }
            _parentSlot = null;
            UnsetItem();
        }

        public override void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.clickCount >= 2)
            {
                _parentSlot.Unpick();
                UnsetParent(_parentSlot);
            }
            else
            {
                
            }
        }

        private void OnDisable()
        {
            if (!IsActive)
                return;
            _signalBus.PickSlot -= SetParent;
            _signalBus.JustUnpickSlot -= UnsetParent;
        }

    }
}
