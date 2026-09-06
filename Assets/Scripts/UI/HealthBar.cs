using Assets.Scripts.Player;
using Zenject;
using System;

namespace Assets.Scripts.UI
{
    internal class HealthBar : Bar
    {
        [Inject]
        PlayerParameters _playerParameters;
        [Inject]
        PlayerSignalBus _signalBus;

        private void OnEnable() => Init(_playerParameters.MaxHealth);

        protected override void BarEnd()
        {
            throw new NotImplementedException();
        }
    }
}
