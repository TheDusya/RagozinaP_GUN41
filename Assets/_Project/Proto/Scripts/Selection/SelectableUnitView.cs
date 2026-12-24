using UnityEngine;

namespace EcsWebinar.Proto.Assets._Project.Proto.Scripts.Selection
{
    public class SelectableUnitView : ProtoUnitView
    {
        [SerializeField]
        private Material _selectionMaterial;
        private Material _baseMaterial;
        private Renderer _renderer = null;
        private bool _isOn;
        private void Awake()
        {
            _renderer = GetComponentInChildren<Renderer>();
            if (_renderer == null) { enabled = false; return; }
            _baseMaterial = _renderer.sharedMaterial;
        }
        public void SelectOn()
        {
            if (_isOn)
                return;
            if (_renderer != null && _selectionMaterial != null)
                _renderer.material = _selectionMaterial;
            _isOn = true;
        }
        public void SelectOff()
        {
            if (!_isOn)
                return;
            if (_renderer != null && _baseMaterial != null)
                _renderer.sharedMaterial = _baseMaterial;
            _isOn = false;
        }
    }
}
