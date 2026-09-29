using Assets.Scripts.Utilities.Buses;
using UnityEngine;
using Unity.VisualScripting;
using Zenject;

namespace Assets.Scripts.Scenery
{
    public class ChangingVolcano : MonoBehaviour
    {
        [Inject]
        EnvironmentSignalBus _environmentSignalBus;
        [SerializeField]
        SleepingVolcano _activeVolcano;
        [SerializeField]
        SleepingVolcano _sleepingVolcano;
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
            _activeVolcano.gameObject.SetActive(true);
            _sleepingVolcano.gameObject.SetActive(false);
        }

        private void VolcanoOff()
        {
            _isActive = false;
            _activeVolcano.gameObject.SetActive(false);
            _sleepingVolcano.gameObject.SetActive(true);
        }
        public void OnDisable()
        {
            _environmentSignalBus.TimeChanged -= TimeChanged;
        }
    }
}
