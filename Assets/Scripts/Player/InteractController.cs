using Assets.Scripts.Items.Utilities;
using Assets.Scripts.Parameters;
using Assets.Scripts.Utilities.Buses;
using Assets.Scripts.Utilities.Interaction;
using Assets.Scripts.Utilities.Interaction.Interactables;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Assets.Scripts.Player
{
    [RequireComponent(typeof(PlayerBaseController))]
    public class InteractController : MonoBehaviour
    {
        [Inject]
        PlayerSignalBus _signalBus;
        [Inject]
        PlayerBaseController _player;
        Dictionary<PlayerMode, InteractState> _modesToStates;
        PlayerMode _currentMode;
        PlayerMode _previousMode;
        InteractState _currentState;

        [Inject]
        private void OnInject(GameParameters gameParameters, PlayerSignalBus signalBus)
        {
            _modesToStates = new();
            var generalMask = LayerMask.GetMask(Constants.LayerNames.PickupLayer, Constants.LayerNames.SceneryLayer, Constants.LayerNames.EnemyLayer); //maybe I will need another later
            _modesToStates[PlayerMode.PickUp] = new PickUpState(_player, generalMask, gameParameters.ItemSeenRadius, gameParameters.ItemInteractionRadius);
            _modesToStates[PlayerMode.Research] = new ResearchState(_player, generalMask, gameParameters.ItemResearchedRadius, gameParameters.ItemResearchedRadius);
            _modesToStates[PlayerMode.WithInstrument] = new WithInstrumentState(_player, generalMask, gameParameters.ItemSeenRadius, gameParameters.ItemInteractionRadius);
            _signalBus = signalBus;
            SetMode(PlayerMode.PickUp);
            _signalBus.Click += OnPointerClick;
            _signalBus.Equip += OnEquip;
            _signalBus.Unequip += OnUnequip;
            _signalBus.ResearchClick += OnResearchClick;
        }

        public void SetMode(PlayerMode mode)
        {
            if (_currentMode != mode)
                _previousMode = _currentMode;
            _currentMode = mode;
            _currentState = _modesToStates[mode];
            _signalBus.OnSetMode(mode);
        }

        private void OnEquip(Item item) => SetMode(PlayerMode.WithInstrument);
        private void OnUnequip() => SetMode(_previousMode);
        private void OnResearchClick()
        {
            if (_currentMode == PlayerMode.Research)
                SetMode(_previousMode);
            else
                SetMode(PlayerMode.Research);
        }

        void Update() =>  _currentState.Update();
        public void OnPointerClick() => _currentState.OnPointerClick();

        public void OnDestroy()
        {
            _signalBus.Click -= OnPointerClick;
            _signalBus.Equip -= OnEquip;
            _signalBus.Unequip -= OnUnequip;
            _signalBus.ResearchClick -= OnResearchClick;
        }
    }
}
