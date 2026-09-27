using Assets.Scripts.Utilities.Buses;
using UnityEngine;
using Unity.VisualScripting;
using Zenject;

namespace Assets.Scripts.Scenery
{
    public class VolcanoMain : MonoBehaviour
    {
        [Inject]
        EnvironmentSignalBus _environmentSignalBus;
        [SerializeField]
        Volcano _activeVolcano;
        [SerializeField]
        Volcano _sleepingVolcano;
        bool _isActive;

        public void OnEnable()
        {
            _environmentSignalBus.TimeChanged += TimeChanged;
        }

        private void TimeChanged(TimeOfTheDay newTimeOfTheDay)
        {
            switch (newTimeOfTheDay)
            {
                case TimeOfTheDay.Day:
                    VolcanoOff();
                    break;
                case TimeOfTheDay.Night:
                    VolcanoOn();
                    break;
                default:
                    throw new UnexpectedEnumValueException<TimeOfTheDay>(newTimeOfTheDay);
            }
        }


        private void VolcanoOn()
        {
            _isActive = true;
            _activeVolcano.On();
            _sleepingVolcano.Off();
        }

        private void VolcanoOff()
        {
            _isActive = false;
            _activeVolcano.Off();
            _sleepingVolcano.On();
        }
        public void OnDisable()
        {
            _environmentSignalBus.TimeChanged -= TimeChanged;
        }
    }
}
