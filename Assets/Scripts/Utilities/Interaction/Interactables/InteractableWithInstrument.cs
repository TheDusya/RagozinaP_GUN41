using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using Assets.Scripts.Player;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Utilities.Interaction.Interactables
{
    public abstract class InteractableWithInstrument : Interactable
    {
        [SerializeField]
        protected EntityType _requiredInstrumentType;
        protected Equippable _requiredInstrument;
        public Equippable RequiredInstrument { get => _requiredInstrument; }

        [Inject]
        private void OnInject(GameParameters gameParameters, EquippableStorage equippableStorage)
        {
            _interactableColor = gameParameters.OkToPickColor;
            _seenColor = gameParameters.NotOkToPickColor;
            _requiredInstrument = equippableStorage.GetEquippable(_requiredInstrumentType);
        }
        protected bool IsRightInstrument(PlayerBaseController player) => player.CurrentEquippable.IsRightEntity(_requiredInstrumentType);
    }
}
