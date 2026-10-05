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

        public event Action<Item, int> AddItem;
        public event Action<Item> RemoveItem;
        public event Action<Item, int> UpdateItem;
        public event Action<Item> UIEquipItem;
        public event Action UIUnequipItem; //TODO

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
        public void OnAddItem(Item item, int num = 1) => AddItem?.Invoke(item, num);
        public void OnRemoveItem(Item item) => RemoveItem?.Invoke(item);
        public void OnUpdateItem(Item item, int num = 1) => UpdateItem?.Invoke(item, num);
        public void OnUIEquip(Item item) => UIEquipItem?.Invoke(item);
        public void OnUIUnequip() => UIUnequipItem?.Invoke();
        public void OnAddItemToCraft(Item item) => AddItemToCraft?.Invoke(item);
        public void OnRemoveItemFromCraft(Item item) => RemoveItemFromCraft?.Invoke(item);
        public void OnCraftFinished(Recipe recipe) => CraftFinished?.Invoke(recipe);

        public void OnQuit() => throw new NotImplementedException();

    }
}
