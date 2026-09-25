using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts.UI
{
    internal class UISignalBus : MonoBehaviour
    {
        public event Action<InventorySlot> PickSlot;
        public event Action<InventorySlot> JustUnpickSlot;

        public void OnPickSlot(InventorySlot slot) => PickSlot?.Invoke(slot);
        public void OnJustUnpickSlot(InventorySlot slot) => JustUnpickSlot?.Invoke(slot);
    }
}
