using Assets.Scripts.Player;
using Assets.Scripts.Utilities.Buses;
using Assets.Scripts.Utilities.Interaction.Interactables;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Utilities.Interaction
{
    public class WithInstrumentState : InteractState
    {
        public WithInstrumentState(PlayerBaseController player, int layerMask, float maxSeenDist, float maxReachDist) :
            base(player, layerMask, maxSeenDist, maxReachDist)
        { }

        protected override Interactable GetObserved(GameObject hitObject)
        {
            var components = hitObject.GetComponents<InteractableWithInstrument>();
            var correctComponents = components.Where(el => el.RequiredInstrument == _player.CurrentEquippable);
            if (correctComponents.Any())
            {
                Debug.Assert(correctComponents.Count() == 1, $"Too many components for instrument {_player.CurrentEquippable}");
                return (correctComponents.First());
            }
            return null;
        }
    }
}
