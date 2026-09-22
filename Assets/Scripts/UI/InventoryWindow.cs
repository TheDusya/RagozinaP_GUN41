using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;
using Zenject;

namespace Assets.Scripts.UI
{
    internal class InventoryWindow : MonoBehaviour
    {
        [Inject]
        UISignalBus _signalBus;
        [SerializeField]
        Sprite _goodSprite;
        [SerializeField]
        Sprite _badSprite;
        [SerializeField]
        Image ConfirmButton;

    }
}
