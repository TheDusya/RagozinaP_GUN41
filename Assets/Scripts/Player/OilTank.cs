using Assets.Scripts.UI;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Player
{
    public class OilTank
    {
        OilBar _oilBar;
        float _oil;
        readonly float _maxOil;
        readonly float _oilLossPerSec;
        readonly float _checkEveryXsec;
        float _secondsPassedSinceLoss;

        public OilTank(OilBar oilBar, float maxOil, float oilLossPerSec, float checkOilEveryXSec)
        {
            _oilBar = oilBar;
            _oil = maxOil;
            _maxOil = maxOil;
            _oilLossPerSec = oilLossPerSec;
            _checkEveryXsec = checkOilEveryXSec;
            _secondsPassedSinceLoss = 0;
        }

        public bool TryTick()
        {
            _oil -= _oilLossPerSec * Time.deltaTime;
            if (_oil < 0 )
                return false;
            _secondsPassedSinceLoss += Time.deltaTime;
            if (_secondsPassedSinceLoss > _checkEveryXsec)
            {
                _secondsPassedSinceLoss -= _checkEveryXsec;
                _oilBar.Set(_oil);
            }
            return true;
        }

        public void Fuel(float fuel)
        {
            _oil = Mathf.Min(_oil + fuel, _maxOil);
            _oilBar.Add(fuel);
        }
    }
}
