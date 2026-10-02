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
            OutlineOff();
        }
        public void OutlineOff()
        {
            if (_outline != null)
                _outline.enabled = false;
        }
        public void OutlineSeenOn()
        {
            if (_outline != null)
            {
                _outline.OutlineColor = _seenColor;
                _outline.enabled = true;
            }
        }
        public void OutlineInteractableOn()
        {
            if (_outline != null)
            {
                _outline.OutlineColor = _interactableColor;
                _outline.enabled = true;
            }
        }
        public abstract void Interact(PlayerBaseController player);
    }
}
