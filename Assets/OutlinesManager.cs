namespace Assets
{
    using Assets.Scripts.Items.Utilities;
    using Assets.Scripts.Parameters;
    using Assets.Scripts.Player;
    using UnityEngine;
    using UnityEngine.InputSystem;
    using Zenject;

    public class OutlinesManager : MonoBehaviour
    {
        private int _layerMask;
        private float _distance;
        private ItemOutline _current;
        Transform _player;

        [Inject]
        private void OnInject(GameParameters gameParameters, PlayerBaseController player)
        {
            _current = null;
            _layerMask = LayerMask.GetMask(NameConstants.LayerNames.PickupLayer, NameConstants.LayerNames.SceneryLayer);
            _distance = gameParameters.ItemLightUpRadius;
            _player = player.transform;
        }

        void Update()
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit hit;
            ItemOutline outline = null;
            bool isHit = Physics.Raycast(ray, out hit, Mathf.Infinity, _layerMask);
            bool isCloseEnough = Vector3.Distance(transform.position, hit.point) > _distance;
            bool hasOutline = isCloseEnough && hit.collider.gameObject.TryGetComponent<ItemOutline>(out outline);

            if (isHit && isCloseEnough && hasOutline && outline != _current)
            {
                if (_current != null)
                    _current.SetOutline(false);
                _current = outline;
                _current.SetOutline(true);
            }
            else if (outline != _current && _current != null)
            {
                _current.SetOutline(false);
                _current = null;
            }
        }
    }
}
