using Assets.Scripts.Items.Utilities;
using Assets.Scripts.UI;
using System;
using UnityEngine;

namespace Assets.Scripts.Utilities.Buses
{
    internal class UISignalBus : MonoBehaviour
    {
        public event Action<bool> InventoryMenu;
        public event Action<bool> CraftMenu;
        public event Action<bool> PauseMenu;
        public event Action Escape;

        public event Action<InventorySlot> PickSlot;
        public event Action<InventorySlot> JustUnpickSlot;

        public event Action<InventoryItem> AddItem;
        public event Action<InventoryItem> RemoveItem;
        public event Action<InventoryItem, int> UpdateItem;
        public event Action<Item> EquipItem;
        public event Action UnequipItem; //TODO

        public event Action<Item> AddItemToCraft;
        public event Action<Item> RemoveItemFromCraft;
        public event Action<Recipe> CraftFinished;

        public event Action Quit;

        public void OnInventoryOnOff(bool value) => InventoryMenu?.Invoke(value);
        public void OnCraftOnOff(bool value) => CraftMenu?.Invoke(value);
        public void OnPauseOnOff(bool value) => PauseMenu?.Invoke(value);
        public void OnInventoryMenu() => InventoryMenu?.Invoke(true);
        public void OnCraftMenu() => CraftMenu?.Invoke(true);
        public void OnPauseMenu() => PauseMenu?.Invoke(true);
        public void OnEscape() => Escape?.Invoke();

        public void OnPickSlot(InventorySlot slot) => PickSlot?.Invoke(slot);
        public void OnJustUnpickSlot(InventorySlot slot) => JustUnpickSlot?.Invoke(slot);
        public void OnAddItem(InventoryItem item) => AddItem?.Invoke(item);
        public void OnRemoveItem(InventoryItem item) => RemoveItem?.Invoke(item);
        public void OnUpdateItem(InventoryItem item, int number) => UpdateItem?.Invoke(item, number);
        public void OnEquip(Item item) => EquipItem?.Invoke(item);
        public void OnUnequip() => UnequipItem?.Invoke();
        public void OnAddItemToCraft(Item item) => AddItemToCraft?.Invoke(item);
        public void OnRemoveItemFromCraft(Item item) => RemoveItemFromCraft?.Invoke(item);
        public void OnCraftFinished(Recipe recipe) => CraftFinished?.Invoke(recipe);

        public void OnQuit() => throw new NotImplementedException();

    }
}
