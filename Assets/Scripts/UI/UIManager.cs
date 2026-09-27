using Assets.Scripts.Utilities.Buses;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.UI
{
    internal class UIManager : MonoBehaviour
    {
        [SerializeField]
        private OilBar _oilBar;
        [SerializeField]
        private GameObject _inventoryWindow;
        [SerializeField]
        private GameObject _craftWindow;
        [SerializeField]
        private GameObject _pauseWindow;

        PlayerSignalBus _playerSignalBus;
        float _curHealth;
        float _maxHealth;

        [Inject]
        private void Inject(PlayerParameters playerParameters, PlayerSignalBus playerSignalBus)
        {
            _playerSignalBus = playerSignalBus;
            _maxHealth = playerParameters.MaxHealth;
            _curHealth = playerParameters.MaxHealth;
            playerSignalBus.AddFuel += AddFuel;
            playerSignalBus.TakeDamage += TakeDamage;
            playerSignalBus.FuelTick += UpdateFuel;
            OnCloseInventory();
            OnCloseCraft();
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

        public void OnOpenInventory() => _inventoryWindow.SetActive(true);
        public void OnCloseInventory() =>_inventoryWindow.SetActive(false);

        public void OnOpenCraft() => _craftWindow.SetActive(true);
        public void OnCloseCraft() => _craftWindow.SetActive(false);

        public void OnDestroy()
        {
            _playerSignalBus.AddFuel -= AddFuel;
            _playerSignalBus.TakeDamage -= TakeDamage;
            _playerSignalBus.FuelTick -= UpdateFuel;

        }
    }
}
