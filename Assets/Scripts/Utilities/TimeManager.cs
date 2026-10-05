using Assets.Scripts.UI;
using Assets.Scripts.Utilities.Buses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Utilities
{
    public class TimeManager : MonoBehaviour
    {
        [Inject]
        UISignalBus _UIsignalBus;
        int _openWindowsCount;

        private void Start()
        {
            _openWindowsCount = 0;
            _UIsignalBus.CraftMenu += WindowEvent; //TODO: повторные вызовы
            _UIsignalBus.InventoryMenu += WindowEvent;
            _UIsignalBus.PauseMenu += WindowEvent;
        }
        public void WindowEvent(bool value)
        {
            if (value)
            {
                if (_openWindowsCount == 0)
                    PauseGame();
                _openWindowsCount++;
            }
            else
            {
                _openWindowsCount--;
                if (_openWindowsCount == 0)
                    ResumeGame();
            }
        }
        public void PauseGame() => Time.timeScale = 0;
        public void ResumeGame() => Time.timeScale = 1;
        private void OnDestroy()
        {
            _UIsignalBus.CraftMenu -= WindowEvent;
            _UIsignalBus.InventoryMenu -= WindowEvent;
            _UIsignalBus.PauseMenu -= WindowEvent;

        }
    }
}
