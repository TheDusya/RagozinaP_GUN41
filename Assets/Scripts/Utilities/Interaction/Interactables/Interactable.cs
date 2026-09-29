using Assets.Scripts.Items.Pickups;
using Assets.Scripts.Player;
using UnityEngine;

namespace Assets.Scripts.Utilities.Interaction.Interactables
{
    public abstract class Interactable : MonoBehaviour
    {
        protected Outline _outline;
        protected Color _seenColor;
        protected Color _interactableColor;
        protected PlayerMode _requiredMode;
        public bool IsInteractable(PlayerMode mode) => mode == _requiredMode;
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
        public void SetOutlineSeen(bool value)
        {
            if (_outline != null)
            {
                _outline.OutlineColor = _seenColor;
                _outline.enabled = value;
            }
        }
        public void SetOutlineInteractable(bool value)
        {
            if (_outline != null)
            {
                _outline.OutlineColor = _interactableColor;
                _outline.enabled = value;
            }
        }
        public abstract void Interact(PlayerBaseController player);
    }
}
