using Assets.Scripts.Parameters;
using Assets.Scripts.Player;
using Assets.Scripts.Utilities.Buses;
using Assets.Scripts.Utilities.Interaction.Interactables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;
using static UnityEngine.UI.ContentSizeFitter;

namespace Assets.Scripts.Utilities.Interaction
{
    public abstract class InteractState
    {
        protected readonly PlayerBaseController _player;
        readonly int _layerMask;
        readonly float _maxSeenDistance;
        readonly float _maxReachableDistance;
        Interactable _currentObservedObject;
        bool _isCurrentReachable;
        float _currentDistance;

        public InteractState(PlayerBaseController player, int layerMask, float maxSeenDist, float maxReachDist)
        {
            _player = player;
            _layerMask = layerMask;
            _maxSeenDistance = maxSeenDist;
            _maxReachableDistance = maxReachDist;
            _currentObservedObject = null;
            _isCurrentReachable = false;
        }
        protected abstract Interactable GetObserved(GameObject hitObject);
        public void Update() //TODO: fix the monstrousity function
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit hit;
            Interactable newObservednObject = null;
            var isHit = Physics.Raycast(ray, out hit, Mathf.Infinity, _layerMask);
            _currentDistance = isHit ? Vector3.Distance(_player.transform.position, hit.point) : float.MaxValue;
            var isCurrentSeen = _currentDistance <= _maxSeenDistance;
            _isCurrentReachable = _currentDistance <= _maxReachableDistance;
            newObservednObject = hit.collider == null ? null : GetObserved(hit.collider.gameObject);
            if (isHit && isCurrentSeen && newObservednObject != null &&
                newObservednObject != _currentObservedObject)
            {
                _currentObservedObject?.OutlineOff();
                _currentObservedObject = newObservednObject;
                if (_isCurrentReachable)
                    _currentObservedObject.OutlineInteractableOn();
                else
                    _currentObservedObject.OutlineSeenOn();
            }
            else if (newObservednObject != _currentObservedObject && _currentObservedObject != null)
            {
                _currentObservedObject.OutlineOff();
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
    }
}
