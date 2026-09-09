using Assets.Scripts.UI;
using UnityEditor.UIElements;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Player
{
    public class PlayerOilController : MonoBehaviour
    {
        PlayerSignalBus _signalBus;
        float _oil;
        float _maxOil;
        float _oilLossPerSec;
        float _checkEveryXsec;
        float _secondsPassedSinceLoss;

        [Inject]
        public void Inject(PlayerParameters playerParameters, PlayerSignalBus signalBus)
        {
            _signalBus = signalBus;
            _oil = playerParameters.MaxOil;
            _maxOil = playerParameters.MaxOil;
            _oilLossPerSec = playerParameters.OilLossPerSec;
            _checkEveryXsec = playerParameters.OilLossPerSec;
            _secondsPassedSinceLoss = 0;
        }

        public void OnEnable()
        {
            _signalBus.AddFuel += AddFuel;
            _signalBus.TakeDamage += TakeDamage;
        }

        public void Update()
        {
            _oil -= _oilLossPerSec * Time.deltaTime;
            if (_oil <= 0)
            {
                _signalBus.OnDie();
                return;
            }
            _secondsPassedSinceLoss += Time.deltaTime;
            if (_secondsPassedSinceLoss >= _checkEveryXsec)
            {
                _secondsPassedSinceLoss -= _checkEveryXsec;
                _signalBus.OnFuelTick(_oil);
            }
        }

        public void AddFuel(float fuel) => _oil = Mathf.Min(_oil + fuel, _maxOil);
        public void TakeDamage(float fuel)
        {
            _oil = Mathf.Max(_oil - fuel, 0);
            if (_oil <= 0)
                _signalBus.OnDie();
        }
        public void OnDisable()
        {
            _signalBus.AddFuel -= AddFuel;
            _signalBus.TakeDamage -= TakeDamage;
        }
    }
}
