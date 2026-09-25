using Assets.Scripts.Inventory;
using Assets.Scripts.Items.Utilities;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts.UI
{
    public class InventorySignalBus : MonoBehaviour
    {
        public event Action<bool> SetInventoryWindowState;
        public event Action<bool> SetCraftWindowState;

        public event Action<InventorySlot> PickSlot;
        public event Action<InventorySlot> JustUnpickSlot;
        public event Action<Item> SlotFull;
        public event Action InventoryFull;

        public event Action<Item, int> Obtain;
        public event Action<Item> Lose;
        public event Action<InventoryItem> PlusSlot;
        public event Action<InventoryItem> MinusSlot;

        public void OnOpenInventoryWindow() => SetInventoryWindowState.Invoke(true);
        public void OnCloseInventoryWindow() => SetInventoryWindowState.Invoke(false);

        public void OnOpenCraftWindow() => SetCraftWindowState.Invoke(true);
        public void OnCloseCraftWindow() => SetCraftWindowState.Invoke(false);

        public void OnPickSlot(InventorySlot slot) => PickSlot?.Invoke(slot);
        public void OnJustUnpickSlot(InventorySlot slot) => JustUnpickSlot?.Invoke(slot);
        public void OnSlotFull(Item item) => SlotFull?.Invoke(item);
        public void OnInventoryFull() => InventoryFull?.Invoke();

        public void OnObtain(Item item, int number = 1) => Obtain?.Invoke(item, number);
        public void OnLose(Item item) => Lose?.Invoke(item);
        public void OnPlusSlot(InventoryItem item) => PlusSlot?.Invoke(item);
        public void OnMinusSlot(InventoryItem item) => MinusSlot?.Invoke(item);
    }
}
