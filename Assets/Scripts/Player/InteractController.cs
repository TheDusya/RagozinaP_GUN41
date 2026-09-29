using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using Assets.Scripts.Utilities.Buses;
using Assets.Scripts.Utilities.Interaction;
using Assets.Scripts.Utilities.Interaction.Interactables;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Assets.Scripts.Player
{
    [RequireComponent(typeof(PlayerBaseController))]
    public class InteractController : MonoBehaviour
    {
        [Inject]
        PlayerSignalBus _signalBus;
        [Inject]
        PlayerBaseController _player;
        Dictionary<PlayerMode, InteractMode> _modes;
        float _currentDistance = float.MaxValue;
        Interactable _currentObservedObject;
        InteractMode _currentMode;
        bool _isCurrentReachable;

        [Inject]
        private void OnInject(GameParameters gameParameters, PlayerSignalBus signalBus)
        {
            _currentObservedObject = null;
            _modes = new();
            var generalMask = LayerMask.GetMask(Constants.LayerNames.PickupLayer, Constants.LayerNames.SceneryLayer); //maybe I will need another later
            _modes[PlayerMode.PickUp] = new InteractMode(typeof(Pickable), generalMask, gameParameters.ItemSeenRadius, gameParameters.ItemInteractionRadius);
            _modes[PlayerMode.Research] = new InteractMode(typeof(Describable), generalMask, gameParameters.ItemResearchedRadius, gameParameters.ItemResearchedRadius);
            _modes[PlayerMode.WithInstrument] = new InteractMode(typeof(InteractableWithInstrument), generalMask, gameParameters.ItemSeenRadius, gameParameters.ItemInteractionRadius);
            _signalBus = signalBus;
            _currentMode = _modes[PlayerMode.PickUp];
            _signalBus.Click += OnPointerClick;
            _signalBus.SetMode += SetMode;
            _isCurrentReachable = false;
        }

        public void SetMode(PlayerMode mode) => _currentMode = _modes[mode];

        void Update() //TODO: fix the monstrousity function
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit hit;
            Interactable newObservednObject = null;
            var isHit = Physics.Raycast(ray, out hit, Mathf.Infinity, _currentMode.LayerMask);
            _currentDistance = isHit ? Vector3.Distance(transform.position, hit.point) : float.MaxValue;
            var isCurrentSeen = _currentDistance <= _currentMode.MaxSeenDistance;
            _isCurrentReachable = _currentDistance <= _currentMode.MaxReachableDistance;
            if (isHit && isCurrentSeen &&
                hit.collider.gameObject.TryGetComponent<Interactable>(out newObservednObject) &&
                _currentMode.IsRequiredType(newObservednObject) &&
                newObservednObject != _currentObservedObject)
            {
                if (_currentObservedObject != null)
                    _currentObservedObject.SetOutline(false);
                _currentObservedObject = newObservednObject;

                if (_isCurrentReachable)
                    _currentObservedObject.SetOutlineInteractable(true);
                else
                    _currentObservedObject.SetOutlineSeen(true);
            }
            else if (newObservednObject != _currentObservedObject && _currentObservedObject != null)
            {
                _currentObservedObject.SetOutline(false);
                _currentObservedObject = null;
                _currentDistance = float.MaxValue;
            }
        }
        public void OnPointerClick()
        { 
            if (_currentObservedObject != null && _isCurrentReachable)
                _currentObservedObject.Interact(_player);
            _currentObservedObject = null;
        }

        public void OnDestroy()
        {
            _signalBus.Click -= OnPointerClick;
            _signalBus.SetMode -= SetMode;
        }
    }
}
