using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Utilities.Interaction.Interactables
{
    public abstract class InteractableWithInstrument : Interactable
    {
        protected EntityType _requiredInstrument;
        public bool IsRequiredInstrument(Equippable instrument) => instrument.EntityType == _requiredInstrument;

        [Inject]
        private void OnInject(GameParameters gameParameters)
        {
            _interactableColor = gameParameters.OkToPickColor;
            _seenColor = gameParameters.NotOkToPickColor;
        }
    }
}
