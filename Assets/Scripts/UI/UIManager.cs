using Assets.Scripts.Utilities.Buses;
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
        private GameObject _inventoryWindow;
        [SerializeField]
        private GameObject _craftWindow;
        [SerializeField]
        private GameObject _pauseWindow;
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
            _UISignalBus.Inventory += SetInventoryActivityState;
            _UISignalBus.Craft += SetCraftActivityState;
            _UISignalBus.Pause += SetPauseActivityState;
            SetInventoryActivityState(false);
            SetCraftActivityState(false);
            SetPauseActivityState(false);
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

        public void SetInventoryActivityState(bool value) => _inventoryWindow.SetActive(value);
        public void SetCraftActivityState(bool value) => _craftWindow.SetActive(value);
        public void SetPauseActivityState(bool value) => _pauseWindow.SetActive(value);

        public void OnDestroy()
        {
            _playerSignalBus.AddFuel -= AddFuel;
            _playerSignalBus.TakeDamage -= TakeDamage;
            _playerSignalBus.FuelTick -= UpdateFuel;

        }
    }
}
