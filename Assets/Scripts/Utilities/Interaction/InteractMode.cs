using Assets.Scripts.Utilities.Interaction.Interactables;
using System;

namespace Assets.Scripts.Utilities.Interaction
{
    public readonly struct InteractMode
    {
        readonly Type _requiredInteractableType;
        public readonly int LayerMask;
        public readonly float MaxSeenDistance;
        public readonly float MaxReachableDistance;
        public InteractMode(Type type, int mask, float maxSeenDistance, float maxInteractDistance)
        {
            _requiredInteractableType = type;
            LayerMask = mask;
            MaxSeenDistance = maxSeenDistance;
            MaxReachableDistance = maxInteractDistance;
        }
        public bool IsRequiredType(Interactable interactable) => (interactable.GetType() == _requiredInteractableType);
    }
}
