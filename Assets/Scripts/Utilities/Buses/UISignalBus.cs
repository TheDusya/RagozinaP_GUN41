using Assets.Scripts.Items.Utilities;
using Assets.Scripts.UI;
using System;
using UnityEngine;

namespace Assets.Scripts.Utilities.Buses
{
    internal class UISignalBus : MonoBehaviour
    {
        public event Action<bool> InventoryWindowSetActivityState;
        public event Action<bool> CraftWindowSetActivityState;

        public event Action<InventorySlot> PickSlot;
        public event Action<InventorySlot> JustUnpickSlot;

        public event Action<InventoryItem> AddItem;
        public event Action<InventoryItem> RemoveItem;
        public event Action<InventoryItem, int> UpdateItem;
        public event Action<Item> EquipItem;
        public event Action UnequipItem; //TODO

        public event Action<Item> AddItemToCraft;
        public event Action<Item> RemoveItemFromCraft;

        public void OnInventoryWindowSetActivityState(bool value) => InventoryWindowSetActivityState?.Invoke(value);
        public void OnCraftWindowSetActivityState(bool value) => CraftWindowSetActivityState?.Invoke(value);

        public void OnPickSlot(InventorySlot slot) => PickSlot?.Invoke(slot);
        public void OnJustUnpickSlot(InventorySlot slot) => JustUnpickSlot?.Invoke(slot);
        public void OnAddItem(InventoryItem item) => AddItem?.Invoke(item);
        public void OnRemoveItem(InventoryItem item) => RemoveItem?.Invoke(item);
        public void OnUpdateItem(InventoryItem item, int number) => UpdateItem?.Invoke(item, number);
        public void OnEquipItem(Item item) => EquipItem?.Invoke(item);
        public void OnUnequipItem() => UnequipItem?.Invoke();
        public void OnAddItemToCraft(Item item) => AddItemToCraft?.Invoke(item);
        public void OnRemoveItemFromCraft(Item item) => RemoveItemFromCraft?.Invoke(item);

    }
}
