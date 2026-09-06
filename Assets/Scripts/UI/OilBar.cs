using Assets.Scripts.Player;
using Zenject;
using System;

namespace Assets.Scripts.UI
{
    internal class OilBar : Bar
    {
        [Inject]
        PlayerParameters _playerParameters;

        private void OnEnable() => Init(_playerParameters.MaxHealth);
        protected override void BarEnd()
        {
            throw new NotImplementedException();
        }
    }
}
