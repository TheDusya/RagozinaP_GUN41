using UnityEngine;

namespace EcsWebinar.Proto.Assets._Project.Proto.Scripts.Selection
{
    public class SelectionView : MonoBehaviour
    {
        [SerializeField]
        private Material _selectionMaterial;
        private Material _baseMaterial;
        private Renderer _renderer = null;
        private void Awake()
        {
            _renderer = gameObject.GetComponentInChildren<Renderer>();
            _baseMaterial = _renderer.material;
            if (isActiveAndEnabled)
                Debug.LogError("Selection is on!"); 
        }
        private void OnEnable() => _renderer.material = _selectionMaterial;    
        public void OnDisable() => _renderer.material = _baseMaterial;
    }
}
