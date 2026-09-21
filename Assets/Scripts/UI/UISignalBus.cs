using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts.UI
{
    internal class UISignalBus : MonoBehaviour
    {
        public event Action<InventorySlot> ClickSlot;

        public void OnClickSlot(InventorySlot slot) => ClickSlot.Invoke(slot);
    }
}
