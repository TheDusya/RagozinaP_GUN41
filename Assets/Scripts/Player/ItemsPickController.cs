using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using Assets.Scripts.Utilities.Buses;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Assets.Scripts.Player
{
    [RequireComponent(typeof(PlayerBaseController))]
    public class ItemsPickController : MonoBehaviour
    {
        int _layerMask;
        float _maxLightUpDistance;
        float _maxPickUpDistance;
        float _currentDistance = float.MaxValue;
        ViewItemController _current;
        bool _isCurrentReachable; 
        PlayerSignalBus _signalBus;
        Color _okToPickColor;
        Color _notOkToPickColor;

        [Inject]
        private void OnInject(GameParameters gameParameters, PlayerSignalBus signalBus)
        {
            _current = null;
            _layerMask = LayerMask.GetMask(Constants.LayerNames.PickupLayer, Constants.LayerNames.SceneryLayer);
            _maxPickUpDistance = gameParameters.InventoryPickUoRadius;
            _maxLightUpDistance = gameParameters.ItemLightUpRadius;
            _okToPickColor = gameParameters.OkToPickColor;
            _notOkToPickColor = gameParameters.NotOkToPickColor;
            _signalBus = signalBus;
            _signalBus.Click += OnPointerClick;
            _isCurrentReachable = false;
        }

        void Update()
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit hit;
            ViewItemController outline = null;
            var isHit = Physics.Raycast(ray, out hit, Mathf.Infinity, _layerMask);
            _currentDistance = isHit ? Vector3.Distance(transform.position, hit.point) : float.MaxValue;
            _isCurrentReachable = _currentDistance <= _maxPickUpDistance;
            if (isHit && _currentDistance <= _maxLightUpDistance &&
                hit.collider.gameObject.TryGetComponent<ViewItemController>(out outline) &&
                outline != _current)
            {
                if (_current != null)
                    _current.SetOutline(false);
                _current = outline;
                _current.SetOutline(true, _isCurrentReachable ? _okToPickColor : _notOkToPickColor);
            }
            else if (outline != _current && _current != null)
            {
                _current.SetOutline(false);
                _current = null;
                _currentDistance = float.MaxValue;
            }
        }
        public void OnPointerClick()
        { 
            if (_current != null && _isCurrentReachable)
                _current.ClickAndPick();
            _current = null;
        }

        public void OnDestroy()
        {
            _signalBus.Click -= OnPointerClick;
        }
    }
}
