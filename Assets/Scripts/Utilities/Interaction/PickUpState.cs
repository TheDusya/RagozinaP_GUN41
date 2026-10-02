using Assets.Scripts.Player;
using Assets.Scripts.Utilities.Buses;
using Assets.Scripts.Utilities.Interaction.Interactables;
using UnityEngine;

namespace Assets.Scripts.Utilities.Interaction
{
    public class PickUpState : InteractState
    {
        public PickUpState(PlayerBaseController player, int layerMask, float maxSeenDist, float maxReachDist) :
            base(player, layerMask, maxSeenDist, maxReachDist) { }

        protected override Interactable GetObserved(GameObject hitObject) => hitObject.GetComponent<Pickable>();
    }
}
