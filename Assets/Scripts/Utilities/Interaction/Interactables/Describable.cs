using Assets.Scripts.Parameters;
using Assets.Scripts.Player;
using Assets.Scripts.Text;
using Assets.Scripts.Utilities.Dictionaries;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Utilities.Interaction.Interactables
{
    public class Describable : Interactable
    {
        [Inject]
        LanguageSetsDictionary _textManager;
        [SerializeField]
        EntityType _entityType;

        [Inject]
        private void OnInject(GameParameters gameParameters)
        {
            _requiredMode = PlayerMode.Research;
            _interactableColor = gameParameters.ResearchColor;
            //right now I think I don't need seenColor here
        }

        public override void Interact(PlayerBaseController player) => _textManager.AskForTextAbout(_entityType);
    }
}
