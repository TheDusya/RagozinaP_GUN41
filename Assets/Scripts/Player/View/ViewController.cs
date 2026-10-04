using Assets.Scripts.Parameters;
using Assets.Scripts.Utilities.Buses;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Assets.Scripts.Player
{
    internal class ViewController : MonoBehaviour
    {
        [Inject] 
        AimingParameters _aimingParameters;
        [Inject] 
        PlayerParameters _playerParameters;

        PlayerSignalBus _signalBus;
        Rigidbody _rigidbody;
        Camera _camera;
        float _maxAimDistance;
        float _turningSpeed;

        private void OnEnable()
        {
            _signalBus = GetComponent<PlayerSignalBus>();
            _rigidbody = GetComponent<Rigidbody>();
            _camera = Camera.main;

            if (_camera == null)
            {
                Debug.LogError("MainCamera not found");
                enabled = false;
                return;
            }
            _maxAimDistance = _playerParameters.MaxAimDistance;
            _turningSpeed = _playerParameters.TurningSpeed;
            _signalBus.Aim += ChangeState;
        }

        private void Update()
        {
            if (Mouse.current == null)
                return;

            Vector2 mousePos = Mouse.current.position.ReadValue();
            if (mousePos.x < 0 || mousePos.y < 0 ||
                mousePos.x > Screen.width || mousePos.y > Screen.height)
                return;

            Plane groundPlane = new Plane(Vector3.up, _rigidbody.position);
            Ray ray = _camera.ScreenPointToRay(mousePos);
            if (!groundPlane.Raycast(ray, out float enter))
                return;

            Vector3 targetPoint = ray.GetPoint(enter);

            Vector3 dir = targetPoint - _rigidbody.position;
            dir.y = 0f;

            if (dir.sqrMagnitude > _maxAimDistance * _maxAimDistance)
                dir = dir.normalized * _maxAimDistance;

            if (dir.sqrMagnitude < 0.0001f) //TODO
                return;

            Quaternion targetRot = Quaternion.LookRotation(dir, Vector3.up);
            Quaternion newRot = Quaternion.RotateTowards(
                _rigidbody.rotation,
                targetRot,
                _turningSpeed * Time.deltaTime * Mathf.Rad2Deg);

            _rigidbody.MoveRotation(newRot);
            _rigidbody.angularVelocity = Vector3.zero;
        }

        private void ChangeState(bool isAiming)
        {
            _turningSpeed = isAiming
                ? _aimingParameters.TurningSpeed
                : _playerParameters.TurningSpeed;
        }

        private void OnDestroy()
        {
            if (_signalBus != null)
                _signalBus.Aim -= ChangeState;
        }
    }
}