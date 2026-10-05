using System;
using UnityEngine;

namespace Assets.Scripts.Utilities.Buses
{
    public class EnvironmentSignalBus : MonoBehaviour
    {
        public Action<TimeOfTheDay> TimeChanged;
        public void OnTimeChanged(TimeOfTheDay newTimeOfTheDay) => TimeChanged?.Invoke(newTimeOfTheDay);
    }
}
