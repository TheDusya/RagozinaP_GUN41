using Assets.Scripts.Utilities.Buses;
using UnityEngine;
using Unity.VisualScripting;
using Zenject;
using Assets.Scripts.Utilities;

namespace Assets.Scripts.Scenery
{
    public class CompositeVolcano : CompositeScenery
    {
        [Inject]
        EnvironmentSignalBus _environmentSignalBus;
        public void OnEnable()
        {
            _environmentSignalBus.TimeChanged += TimeChanged;
        }

        private void TimeChanged(TimeOfTheDay newTimeOfTheDay)
        {
            switch (newTimeOfTheDay)
            {
                case TimeOfTheDay.Day:
                    SetState(EntityType.VolcanoAtDay);
                    break;
                case TimeOfTheDay.Night:
                    SetState(EntityType.VolcanoAtNight);
                    break;
                default:
                    throw new UnexpectedEnumValueException<TimeOfTheDay>(newTimeOfTheDay);
            }
        }
        public void OnDisable()
        {
            _environmentSignalBus.TimeChanged -= TimeChanged;
        }
    }
}
