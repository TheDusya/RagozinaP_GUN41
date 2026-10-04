using Assets.Scripts.Utilities.Buses;
using System.Linq;
using UnityEditor.PackageManager.UI;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.UI
{
    internal class UIManager : MonoBehaviour
    {
        [Inject]
        PlayerSignalBus _playerSignalBus;
        [Inject]
        UISignalBus _UISignalBus;
        [SerializeField]
        private OilBar _oilBar;
        [SerializeField]
        private Window _inventoryWindow; //TODO: non-gameobject script
        [SerializeField]
        private Window _craftWindow;
        [SerializeField]
        private Window _pauseWindow;
        Window[] _allWindows;
        float _curHealth;
        float _maxHealth;

        [Inject]
        private void Inject(PlayerParameters playerParameters)
        {
            _maxHealth = playerParameters.MaxHealth;
            _curHealth = playerParameters.MaxHealth;
            _playerSignalBus.AddFuel += AddFuel;
            _playerSignalBus.TakeDamage += TakeDamage;
            _playerSignalBus.FuelTick += UpdateFuel;
            _UISignalBus.InventoryMenu += SetInventoryActivityState;
            _UISignalBus.CraftMenu += SetCraftActivityState;
            _UISignalBus.PauseMenu += SetPauseActivityState;
            _UISignalBus.Escape += OnEscape;
            SetInventoryActivityState(false);
            SetCraftActivityState(false);
            SetPauseActivityState(false);
            _allWindows = new Window[3] {_inventoryWindow, _craftWindow, _pauseWindow};
        }

        public void UpdateFuel(float newHealth) => _oilBar.Set(newHealth);
        private void AddFuel(float amount)
        {
            _curHealth = Mathf.Min(_curHealth + amount, _maxHealth);
            UpdateFuel(_curHealth);
        }
        private void TakeDamage(float amount)
        {
            _curHealth = Mathf.Max(_curHealth - amount, 0);
            UpdateFuel(_curHealth);
        }

        public void SetInventoryActivityState(bool value) => _inventoryWindow.SetActive(value); //TODO: Вынести в разные типы окон
        public void SetCraftActivityState(bool value) => _craftWindow.SetActive(value);
        public void SetPauseActivityState(bool value) => _pauseWindow.SetActive(value);
        public void OnEscape()
        {
            bool wasSomethingClosed= false;
            if (_inventoryWindow.IsActive())
            {
                _UISignalBus.OnInventoryOnOff(false);
                wasSomethingClosed = true;
            }
            if (_craftWindow.IsActive())
            {
                _UISignalBus.OnCraftOnOff(false);
                wasSomethingClosed = true;
            }
            if (_pauseWindow.IsActive())
            {
                _UISignalBus.OnPauseOnOff(false);
                wasSomethingClosed = true;
            }
            if (!wasSomethingClosed)
                _UISignalBus.OnPauseOnOff(true);
        }

        public void OnDestroy()
        {
            _playerSignalBus.AddFuel -= AddFuel;
            _playerSignalBus.TakeDamage -= TakeDamage;
            _playerSignalBus.FuelTick -= UpdateFuel;
            _UISignalBus.InventoryMenu -= SetInventoryActivityState;
            _UISignalBus.CraftMenu -= SetCraftActivityState;
            _UISignalBus.PauseMenu -= SetPauseActivityState;
            _UISignalBus.Escape -= OnEscape;
        }
    }
}
