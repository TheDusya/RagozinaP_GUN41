using Assets.Scripts.UI;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Player
{
    internal class OilControlller : MonoBehaviour
    {
        [SerializeField]
        OilBar _bar;
        [Inject]
        PlayerParameters _playerParameters;
        float _oil;
        float _oilLossPerSec;
        float _secondsPassedSinceLoss;
        float _checkEveryXsec;


        public void OnEnable()
        {
            _oil = _playerParameters.MaxOil;
            _oilLossPerSec = _playerParameters.OilLossPerSec;
            _checkEveryXsec = _playerParameters.CheckOilEveryXSec;
            _secondsPassedSinceLoss = 0;
        }

        public void Update()
        {
            _oil -= _oilLossPerSec * Time.deltaTime;
            _secondsPassedSinceLoss += Time.deltaTime;
            if (_secondsPassedSinceLoss > _checkEveryXsec)
            {
                _secondsPassedSinceLoss -= _checkEveryXsec;
                _bar.Set(_oil);
            }
        }

    }
}
