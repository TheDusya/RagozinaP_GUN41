using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Utilities.Buses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts.Player.View
{
    public abstract class InteractionController : MonoBehaviour
    {
        protected int _layerMask;
        protected float _maxLightUpDistance;
        protected float _currentDistance = float.MaxValue;
        protected PickableController _current;
        bool _isCurrentReachable;
        PlayerSignalBus _signalBus;
        Color _okToPickColor;
        Color _notOkToPickColor;
    }
}
