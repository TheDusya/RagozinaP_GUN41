using Assets.Scripts.Utilities.Buses;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Utilities
{
    public class TimeManager : MonoBehaviour
    {
        [Inject]
        UISignalBus _UIsignalBus;
        Dictionary<WindowType, bool> _windowsAreOpen;
        bool _isAnyOpen => _windowsAreOpen.Where(el => el.Value).Any();

        private void Start()
        {
            _windowsAreOpen = new();
            foreach (var type in Enum.GetValues(typeof(WindowType)))
                _windowsAreOpen[(WindowType)type] = false; //TODO: Пока так 
            _UIsignalBus.CraftMenu += OnCraft;
            _UIsignalBus.InventoryMenu += OnInventory;
            _UIsignalBus.PauseMenu += OnPause;
        }
        private void SetValue(WindowType type, bool value)
        {
            _windowsAreOpen[type] = value;
            if (value)
                PauseGame();
            else if (!_isAnyOpen)
                ResumeGame();
        }
        private void OnCraft(bool value) => SetValue(WindowType.Craft, value);
        private void OnInventory(bool value) => SetValue(WindowType.Inventory, value);
        private void OnPause(bool value) => SetValue(WindowType.Pause, value);
        public void PauseGame() => Time.timeScale = 0;
        public void ResumeGame() => Time.timeScale = 1;
        private void OnDestroy()
        {
            _UIsignalBus.CraftMenu -= OnCraft;
            _UIsignalBus.InventoryMenu -= OnInventory;
            _UIsignalBus.PauseMenu -= OnPause;

        }
    }
}
