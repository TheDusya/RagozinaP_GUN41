using Assets.Scripts.Items.Pickups;
using Assets.Scripts.Parameters;
using Assets.Scripts.Player;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Utilities.Interaction.Interactables
{
    public class Pickable : Interactable //TODO: future replacement for InventoryPickup
    {
        [SerializeField]
        EntityType _entity;

        [Inject]
        private void OnInject(GameParameters gameParameters)
        {
            _interactableColor = gameParameters.OkToPickColor;
            _seenColor = gameParameters.NotOkToPickColor;
        }
        public override void Interact(PlayerBaseController player)
        {
            player.Obtain(_entity);
            BackToPool();
        }
        public void BackToPool()
        {
            this.gameObject.SetActive(false); //placeholder, TODO: real pool
        }
    }
}
