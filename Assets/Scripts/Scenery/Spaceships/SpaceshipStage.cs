using Assets.Scripts.Player;
using Assets.Scripts.Utilities.Dictionaries;
using Assets.Scripts.Utilities.Interaction.Interactables;
using System;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Scenery.Spaceships
{
    public class SpaceshipStage : InteractableWithInstrument, ISceneryState
    {
        [Inject]
        TextManager _textManager;
        [SerializeField]
        protected EntityType _spaceshipEntity;
        [SerializeField]
        protected int _requiredAmount;
        protected int _currentAmount;
        CompositeSpaceship _parentShip;

        private void Start()
        {
            _parentShip = GetComponentInParent<CompositeSpaceship>();
            if (_parentShip == null)
                Debug.LogError("Parent spaceship not found!");
        }
        public EntityType Entity => _spaceshipEntity;
        public void Activate() => gameObject.SetActive(true);
        public void Deactivate() => gameObject.SetActive(false);
        public void SendMessage(string message) => _textManager.PrintMessage($"{_currentAmount} out of {_requiredAmount}!");
        private void PlayEffect() { } //TODO
        public override void Interact(PlayerBaseController player)
        {
            if (!IsRightInstrument(player))
            {
                return;
                //TODO: more things
            }
            else
            {
                player.Unequip();
                player.Lose(_requiredInstrumentType);
                _currentAmount++; //TODO: messaging
                if (_currentAmount == _requiredAmount)
                {
                    SendMessage("Hurray!");
                    PlayEffect();
                    _parentShip.NextStageFrom(this);
                }
                SendMessage($"{_requiredAmount - _currentAmount} left!");
            }
        }
    }
}
