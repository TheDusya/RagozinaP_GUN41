using Assets.Scripts.Inventory;
using UnityEngine;
using Zenject;

namespace Assets.Scripts.Player
{
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(InventoryBase))]
    [RequireComponent(typeof(PlayerOilController))]
    [RequireComponent(typeof(PlayerBaseController))]
    [RequireComponent(typeof(PlayerMovementController))]
    [RequireComponent(typeof(PlayerSignalBus))]
    [RequireComponent(typeof(ViewController))]
    internal class PlayerFeaturesController : MonoBehaviour
    {
        private void OnEnable()
        {
            var animator = GetComponent<Animator>();
            var playerSignalBus = GetComponent<PlayerSignalBus>();
            new PlayerAnimationController(animator, playerSignalBus);
        }
    }
}
