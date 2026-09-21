using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Scripts.Items.Utilities
{
    public class ItemOutline : MonoBehaviour
    {
        private Outline _outline;

        private void OnEnable()
        {
            _outline = GetComponent<Outline>();
            SetOutline(false);
        }
        public void SetOutline(bool value)
        {
            if (_outline != null)
                _outline.enabled = value;
        }
    }
}
