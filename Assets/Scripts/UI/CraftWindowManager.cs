using Assets.Scripts.Text;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Assets.Scripts.UI
{
    internal class CraftWindowManager : MonoBehaviour
    {
        [Inject]
        UISignalBus _signalBus;
        [Inject]
        TextManager _textManager;
        [SerializeField]
        Sprite _goodSprite;
        [SerializeField]
        Sprite _badSprite;
        [SerializeField]
        GameObject _confirmButton;

        Image _confirmButtonImage;
        Image _currentItemImage;
        InventorySlot _currentSlot;
    }
}
