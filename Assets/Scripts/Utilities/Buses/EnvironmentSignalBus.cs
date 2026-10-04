using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts.Utilities.Buses
{
    public class EnvironmentSignalBus : MonoBehaviour
    {
        public Action<TimeOfTheDay> TimeChanged;
        public void OnTimeChanged(TimeOfTheDay newTimeOfTheDay) => TimeChanged?.Invoke(newTimeOfTheDay);
    }
}
