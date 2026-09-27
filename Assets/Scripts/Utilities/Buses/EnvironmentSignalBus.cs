using System;
using UnityEngine;

namespace Assets.Scripts.Utilities.Buses
{
    internal class EnvironmentSignalBus : MonoBehaviour
    {
        public Action<TimeOfTheDay> TimeChanged;
        public void OnTimeChanged(TimeOfTheDay newTimeOfTheDay) => TimeChanged?.Invoke(newTimeOfTheDay);
    }
}
